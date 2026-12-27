import React, { useEffect, useRef, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { AdminFeedbackFilterDto } from '../../types/feedback/FeedbackFilterDto';
import { FeedbackBasicDetailDto } from '../../types/feedback/FeedbackBasicDetailDto';
import PagePanel from '../../components/PagePanel';
import GenericTable from '../../components/GenericTable';
import BulkTicketActions from '../../components/BulkTicketActions';
import ListFilters, { FilterField } from '../../components/ListFilters';
import { adminTicketColumns } from '../../components/ticketColumns';
import { getForAdminAsync } from '../../services/FeedbackService';
import { useToast } from '../../contexts/ToastContext';
import { TICKET_STATUS_ORDER, TicketStatusLabels } from '../../types/feedback/TicketStatus';
import { TicketPriority } from '../../types/feedback/TicketPriority';
import { EnumToDropdownOptions } from '../../utils/EnumHelper';
import { useTicketOptions } from '../../utils/useTicketOptions';
import { useUrlFilters } from '../../utils/useUrlFilters';

const STATUS_OPTIONS = TICKET_STATUS_ORDER.map(status => ({ value: status, label: TicketStatusLabels[status] }));
const PRIORITY_OPTIONS = EnumToDropdownOptions(TicketPriority);

const AdminFeedbackListPage: React.FC<{ assignedToMe?: boolean }> = ({ assignedToMe = false }) => {
  const navigate = useNavigate();
  const { showToast } = useToast();
  const filters = useUrlFilters();

  const options = useTicketOptions(['types', 'clients', 'applications', 'users', 'assignees']);
  const [data, setData] = useState<FeedbackBasicDetailDto[]>([]);
  const [totalCount, setTotalCount] = useState(0);
  const [isLoading, setIsLoading] = useState(true);
  const [updateCount, setUpdateCount] = useState(0);
  const latestRequest = useRef(0);

  const request: AdminFeedbackFilterDto = {
    Take: filters.pageSize,
    Skip: (filters.page - 1) * filters.pageSize,
    AssignedToMe: assignedToMe,
    FeedbackTypeId: filters.number('type'),
    Status: filters.number('status'),
    Priority: filters.number('priority'),
    ClientId: filters.number('client'),
    ApplicationId: filters.number('application'),
    UserId: filters.number('raisedBy'),
    AssignedToId: filters.number('assignee'),
    Unassigned: filters.text('assignee') === 'none',
    Overdue: filters.text('overdue') === '1',
    DueSoon: filters.text('dueSoon') === '1',
    FromDate: filters.text('from') || undefined,
    ToDate: filters.text('to') || undefined,
    Search: filters.text('q') || undefined,
  };

  useEffect(() => {
    const load = async () => {
      const id = ++latestRequest.current;
      setIsLoading(true);
      const response = await getForAdminAsync(request);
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
  }, [filters.key, updateCount]);

  const getDataForExport = async () => {
    const response = await getForAdminAsync(request, true);
    if (response.Success) return response.Data.Data;
    showToast(response.Message, response.ResponseType);
    return [];
  };

  const fields: FilterField[] = [
    { key: 'status', label: 'Status', type: 'select', options: STATUS_OPTIONS },
    { key: 'priority', label: 'Priority', type: 'select', options: PRIORITY_OPTIONS },
    ...(assignedToMe ? [] : [{ key: 'assignee', label: 'Assignee', type: 'select' as const, options: [{ value: 'none', label: 'Unassigned' }, ...options.assignees] }]),
    { key: 'type', label: 'Type', type: 'select', options: options.types },
    { key: 'client', label: 'Client', type: 'select', options: options.clients },
    { key: 'application', label: 'Application', type: 'select', options: options.applications },
    { key: 'raisedBy', label: 'Raised by', type: 'select', options: options.users },
    { key: 'from', label: 'Raised from', type: 'date' },
    { key: 'to', label: 'Raised to', type: 'date' },
    { key: 'overdue', label: 'Overdue only', type: 'toggle' },
    { key: 'dueSoon', label: 'Due today or tomorrow only', type: 'toggle' },
  ];

  return (
    <PagePanel title={assignedToMe ? 'My Tickets' : 'All Feedback'}>
      <GenericTable
        renderFilters={() => <ListFilters filters={filters} fields={fields} />}
        columns={adminTicketColumns as any}
        data={data}
        isLoading={isLoading}
        getRowId={(row: any) => row.Id}
        renderSelectionActions={(ids, clear) => (
          <BulkTicketActions ids={ids as number[]} assignees={options.assignees} onClear={clear} onUpdated={() => setUpdateCount(count => count + 1)} />
        )}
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
        exportProps={{ enableExporting: true, fileName: 'Feedbacks.xlsx', getServerExportData: getDataForExport }}
      />
    </PagePanel>
  );
};

export default AdminFeedbackListPage;
