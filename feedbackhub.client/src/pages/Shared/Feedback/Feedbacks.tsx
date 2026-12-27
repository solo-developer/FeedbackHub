import React, { useEffect, useRef, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { useToast } from '../../../contexts/ToastContext';
import { useAppSwitcher } from '../../../contexts/AppSwitcherContext';
import { getAllFeedbackTypesAsync } from '../../../services/FeedbackTypeService';
import { getAsync } from '../../../services/FeedbackService';
import PagePanel from '../../../components/PagePanel';
import GenericTable from '../../../components/GenericTable';
import ListFilters, { FilterField } from '../../../components/ListFilters';
import { PriorityBadge, StatusBadge } from '../../../components/TicketBadges';
import { FeedbackFilterDto } from '../../../types/feedback/FeedbackFilterDto';
import { FeedbackTypeDto } from '../../../types/feedbacktype/FeedbackTypeDto';
import { FeedbackBasicDetailDto } from '../../../types/feedback/FeedbackBasicDetailDto';
import { TicketStatus, TicketStatusLabels } from '../../../types/feedback/TicketStatus';
import { TicketPriority, TicketPriorityLabels } from '../../../types/feedback/TicketPriority';
import { EnumToDropdownOptions } from '../../../utils/EnumHelper';
import { formatDate, formatToCustomDateTime } from '../../../utils/DateHelper';
import { useUrlFilters } from '../../../utils/useUrlFilters';

const FeedbacksPage: React.FC = () => {
  const { ticketstatus } = useParams<{ ticketstatus: keyof typeof TicketStatus }>();
  const status = TicketStatus[ticketstatus as keyof typeof TicketStatus];

  const navigate = useNavigate();
  const { showToast } = useToast();
  const { selectedApp } = useAppSwitcher();
  const filters = useUrlFilters();

  const [feedbackTypes, setFeedbackTypes] = useState<FeedbackTypeDto[]>([]);
  const [data, setData] = useState<FeedbackBasicDetailDto[]>([]);
  const [totalCount, setTotalCount] = useState(0);
  const [isLoading, setIsLoading] = useState(true);
  const latestRequest = useRef(0);

  useEffect(() => {
    getAllFeedbackTypesAsync().then(response => {
      if (response.Success) setFeedbackTypes(response.Data);
      else showToast(response.Message, response.ResponseType);
    });
  }, []);

  const request: FeedbackFilterDto = {
    Take: filters.pageSize,
    Skip: (filters.page - 1) * filters.pageSize,
    Status: status,
    FeedbackTypeId: filters.number('type'),
    Priority: filters.number('priority'),
    FromDate: filters.text('from') || undefined,
    ToDate: filters.text('to') || undefined,
    Search: filters.text('q') || undefined,
  };

  useEffect(() => {
    if (!selectedApp) return; // Lists are per application, so wait until it is known.
    const load = async () => {
      const id = ++latestRequest.current;
      setIsLoading(true);
      const response = await getAsync(request);
      if (id !== latestRequest.current) return; // A newer filter has been applied since.
      setIsLoading(false);
      if (response.Success) {
        setData(response.Data.Data);
        setTotalCount(response.Data.TotalCount);
      } else {
        showToast(response.Message, response.ResponseType);
      }
    };
    load();
  }, [status, selectedApp, filters.key]);

  const getDataForExport = async () => {
    const response = await getAsync(request, true);
    if (response.Success) return response.Data.Data;
    showToast(response.Message, response.ResponseType);
    return [];
  };

  const columns = React.useMemo(() => [
    { id: 'TicketId', header: 'Ticket Id', exportOnly: true, exportValue: (row: FeedbackBasicDetailDto) => `#${row.TicketId}` },
    { id: 'CreatedBy', header: 'Raised By', exportOnly: true },
    { id: 'CreatedDate', header: 'Raised Date', exportOnly: true, exportValue: (row: FeedbackBasicDetailDto) => formatToCustomDateTime(row.CreatedDate.toString()) },
    { id: 'FeedbackType', header: 'Type', exportOnly: true },
    { id: 'Application', header: 'Application', exportOnly: true },
    { id: 'Title', header: 'Title', exportOnly: true },
    {
      id: 'Ticket',
      header: 'Ticket',
      exportable: false,
      cell: ({ row: { original: ticket } }: any) => (
        <>
          <Link to={`/feedback/${ticket.Id}`} className="fh-ticket-title">{ticket.Title}</Link>
          <span className="fh-sub">#{ticket.TicketId} · {ticket.FeedbackType}</span>
        </>
      ),
    },
    { id: 'Status', header: 'Status', cell: ({ row }: any) => <StatusBadge status={row.original.Status} />, exportValue: (row: any) => TicketStatusLabels[row.Status as TicketStatus] },
    { id: 'Priority', header: 'Priority', cell: ({ row }: any) => <PriorityBadge priority={row.original.Priority} />, exportValue: (row: any) => TicketPriorityLabels[row.Priority as TicketPriority] },
    {
      id: 'Raised',
      header: 'Raised',
      exportable: false,
      cell: ({ row }: any) => <>{formatDate(row.original.CreatedDate)}<br /><span className="fh-sub">{row.original.CreatedBy}</span></>,
    },
  ], []);

  const fields: FilterField[] = [
    { key: 'type', label: 'Type', type: 'select', options: feedbackTypes.map(t => ({ value: t.Id, label: t.Type })) },
    { key: 'priority', label: 'Priority', type: 'select', options: EnumToDropdownOptions(TicketPriority) },
    { key: 'from', label: 'Raised from', type: 'date' },
    { key: 'to', label: 'Raised to', type: 'date' },
  ];

  return (
    <PagePanel title={`${TicketStatusLabels[status]} Feedback`}>
      <GenericTable
        renderFilters={() => <ListFilters filters={filters} fields={fields} />}
        columns={columns as any}
        data={data}
        isLoading={isLoading}
        onRowClick={(row: any) => navigate(`/feedback/${row.Id}`)}
        enablePagination
        paginationType="server"
        pageSize={filters.pageSize}
        serverPaginationProps={{
          currentPage: filters.page,
          totalCount,
          onPageChange: page => filters.update({ page }),
          onPageSizeChange: size => filters.update({ size }),
        }}
        exportProps={{ enableExporting: true, fileName: `${ticketstatus} Feedbacks.xlsx`, getServerExportData: getDataForExport }}
      />
    </PagePanel>
  );
};

export default FeedbacksPage;
