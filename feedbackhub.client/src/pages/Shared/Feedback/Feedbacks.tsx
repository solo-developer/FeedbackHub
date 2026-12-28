import React, { useEffect, useRef, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useToast } from '../../../contexts/ToastContext';
import { useAppSwitcher } from '../../../contexts/AppSwitcherContext';
import { getAllFeedbackTypesAsync } from '../../../services/FeedbackTypeService';
import { getAsync } from '../../../services/FeedbackService';
import PagePanel from '../../../components/PagePanel';
import GenericTable from '../../../components/GenericTable';
import ListFilters, { FilterField } from '../../../components/ListFilters';
import { clientTicketColumns } from '../../../components/ticketColumns';
import { FeedbackFilterDto } from '../../../types/feedback/FeedbackFilterDto';
import { FeedbackTypeDto } from '../../../types/feedbacktype/FeedbackTypeDto';
import { FeedbackBasicDetailDto } from '../../../types/feedback/FeedbackBasicDetailDto';
import { ClientStatusLabels, TICKET_STATUS_ORDER } from '../../../types/feedback/TicketStatus';
import { TicketPriority } from '../../../types/feedback/TicketPriority';
import { EnumToDropdownOptions } from '../../../utils/EnumHelper';
import { useUrlFilters } from '../../../utils/useUrlFilters';

const STATUS_OPTIONS = TICKET_STATUS_ORDER.map(status => ({ value: status, label: ClientStatusLabels[status] }));

/** All tickets of the client in the selected application. */
const FeedbacksPage: React.FC = () => {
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
    Status: filters.number('status'),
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
        filters.leaveEmptyPage(response.Data);
      } else {
        showToast(response.Message, response.ResponseType);
      }
    };
    load();
  }, [selectedApp, filters.key]);

  const getDataForExport = async () => {
    const response = await getAsync(request, true);
    if (response.Success) return response.Data.Data;
    showToast(response.Message, response.ResponseType);
    return [];
  };

  const fields: FilterField[] = [
    { key: 'status', label: 'Status', type: 'select', options: STATUS_OPTIONS },
    { key: 'type', label: 'Type', type: 'select', options: feedbackTypes.map(t => ({ value: t.Id, label: t.Type })) },
    { key: 'priority', label: 'Priority', type: 'select', options: EnumToDropdownOptions(TicketPriority) },
    { key: 'from', label: 'Raised from', type: 'date' },
    { key: 'to', label: 'Raised to', type: 'date' },
  ];

  return (
    <PagePanel title="All Tickets">
      <GenericTable
        renderFilters={() => <ListFilters filters={filters} fields={fields} />}
        columns={clientTicketColumns as any}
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
        exportProps={{ enableExporting: true, fileName: 'Tickets.xlsx', getServerExportData: getDataForExport }}
      />
    </PagePanel>
  );
};

export default FeedbacksPage;
