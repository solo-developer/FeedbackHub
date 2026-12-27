import React, { useEffect, useRef, useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { AdminFeedbackFilterDto } from '../../types/feedback/FeedbackFilterDto';
import { FeedbackBasicDetailDto } from '../../types/feedback/FeedbackBasicDetailDto';
import PagePanel from '../../components/PagePanel';
import GenericTable from '../../components/GenericTable';
import Avatar from '../../components/Avatar';
import ListFilters, { FilterField } from '../../components/ListFilters';
import { DueDateLabel, PriorityBadge, StatusBadge } from '../../components/TicketBadges';
import { getAssigneeOptionsAsync, getForAdminAsync } from '../../services/FeedbackService';
import { fetchApplications } from '../../services/ApplicationService';
import { getAllFeedbackTypesAsync } from '../../services/FeedbackTypeService';
import { fetchClients } from '../../services/ClientService';
import { getUserOptions } from '../../services/UserService';
import { useToast } from '../../contexts/ToastContext';
import { ServiceResponseType } from '../../types/ServiceResponseType';
import { TICKET_STATUS_ORDER, TicketStatus, TicketStatusLabels } from '../../types/feedback/TicketStatus';
import { TicketPriority, TicketPriorityLabels } from '../../types/feedback/TicketPriority';
import { EnumToDropdownOptions } from '../../utils/EnumHelper';
import { formatDate, formatToCustomDateTime } from '../../utils/DateHelper';
import { useUrlFilters } from '../../utils/useUrlFilters';

type Option = { value: number; label: string };

const STATUS_OPTIONS = TICKET_STATUS_ORDER.map(status => ({ value: status, label: TicketStatusLabels[status] }));
const PRIORITY_OPTIONS = EnumToDropdownOptions(TicketPriority);

const AdminFeedbackListPage: React.FC<{ assignedToMe?: boolean }> = ({ assignedToMe = false }) => {
  const navigate = useNavigate();
  const { showToast } = useToast();
  const filters = useUrlFilters();

  const [options, setOptions] = useState<Record<'types' | 'clients' | 'applications' | 'users' | 'assignees', Option[]>>({ types: [], clients: [], applications: [], users: [], assignees: [] });
  const [data, setData] = useState<FeedbackBasicDetailDto[]>([]);
  const [totalCount, setTotalCount] = useState(0);
  const [isLoading, setIsLoading] = useState(true);
  const latestRequest = useRef(0);

  useEffect(() => {
    const load = async <T,>(name: keyof typeof options, request: Promise<ServiceResponseType<T[]>>, toOption: (item: T) => Option) => {
      const response = await request;
      if (response.Success) setOptions(current => ({ ...current, [name]: response.Data.map(toOption) }));
      else showToast(response.Message, response.ResponseType);
    };

    load('types', getAllFeedbackTypesAsync(), t => ({ value: t.Id, label: t.Type }));
    load('clients', fetchClients(), c => ({ value: c.Id, label: c.Name }));
    load('applications', fetchApplications(), a => ({ value: a.Id, label: a.Name }));
    load('users', getUserOptions(true), u => ({ value: u.Value, label: u.Label }));
    if (!assignedToMe) load('assignees', getAssigneeOptionsAsync(), u => ({ value: u.Value, label: u.Label }));
  }, []);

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
      } else {
        showToast(response.Message, response.ResponseType);
      }
    };
    load();
  }, [filters.key]);

  const getDataForExport = async () => {
    const response = await getForAdminAsync(request, true);
    if (response.Success) return response.Data.Data;
    showToast(response.Message, response.ResponseType);
    return [];
  };

  const columns = React.useMemo(() => [
    { id: 'TicketId', header: 'Ticket Id', exportOnly: true, exportValue: (row: FeedbackBasicDetailDto) => `#${row.TicketId}` },
    { id: 'CreatedBy', header: 'Raised By', exportOnly: true },
    { id: 'CreatedDate', header: 'Raised Date', exportOnly: true, exportValue: (row: FeedbackBasicDetailDto) => formatToCustomDateTime(row.CreatedDate.toString()) },
    { id: 'FeedbackType', header: 'Type', exportOnly: true },
    { id: 'Client', header: 'Client', exportOnly: true },
    { id: 'Application', header: 'Application', exportOnly: true },
    { id: 'Title', header: 'Title', exportOnly: true },
    {
      id: 'Ticket',
      header: 'Ticket',
      exportable: false,
      cell: ({ row: { original: ticket } }: any) => (
        <>
          <Link to={`/feedback/${ticket.Id}`} className="fh-ticket-title">{ticket.Title}</Link>
          <span className="fh-sub">#{ticket.TicketId} · {ticket.FeedbackType} · {ticket.Client}, {ticket.Application}</span>
        </>
      ),
    },
    { id: 'Status', header: 'Status', cell: ({ row }: any) => <StatusBadge status={row.original.Status} />, exportValue: (row: any) => TicketStatusLabels[row.Status as TicketStatus] },
    { id: 'Priority', header: 'Priority', cell: ({ row }: any) => <PriorityBadge priority={row.original.Priority} />, exportValue: (row: any) => TicketPriorityLabels[row.Priority as TicketPriority] },
    {
      id: 'AssignedTo',
      header: 'Assignee',
      cell: ({ row }: any) => row.original.AssignedTo
        ? <span className="d-inline-flex align-items-center gap-2"><Avatar name={row.original.AssignedTo} small />{row.original.AssignedTo}</span>
        : <span className="text-secondary">Unassigned</span>,
      exportValue: (row: any) => row.AssignedTo ?? 'Unassigned',
    },
    { id: 'DueDate', header: 'Due', cell: ({ row }: any) => <DueDateLabel dueDate={row.original.DueDate} isOverdue={row.original.IsOverdue} />, exportValue: (row: any) => row.DueDate ?? '' },
    {
      id: 'Raised',
      header: 'Raised',
      exportable: false,
      cell: ({ row }: any) => <>{formatDate(row.original.CreatedDate)}<br /><span className="fh-sub">{row.original.CreatedBy}</span></>,
    },
  ], []);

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
  ];

  return (
    <PagePanel title={assignedToMe ? 'My Tickets' : 'All Feedback'}>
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
        exportProps={{ enableExporting: true, fileName: 'Feedbacks.xlsx', getServerExportData: getDataForExport }}
      />
    </PagePanel>
  );
};

export default AdminFeedbackListPage;
