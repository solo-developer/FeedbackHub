import React, { useEffect, useMemo, useRef, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import PagePanel from '../../../components/PagePanel';
import GenericTable from '../../../components/GenericTable';
import BulkTicketActions from '../../../components/BulkTicketActions';
import TicketSearchBox from '../../../components/TicketSearchBox';
import { adminTicketColumns, clientTicketColumns } from '../../../components/ticketColumns';
import { useToast } from '../../../contexts/ToastContext';
import { searchTicketsAsync } from '../../../services/FeedbackService';
import { FeedbackBasicDetailDto } from '../../../types/feedback/FeedbackBasicDetailDto';
import { TicketPriorityLabels } from '../../../types/feedback/TicketPriority';
import { ClientStatusLabels, TICKET_STATUS_ORDER, TicketStatus, TicketStatusLabels } from '../../../types/feedback/TicketStatus';
import { QueryField } from '../../../utils/ticketQuery';
import { useTicketOptions } from '../../../utils/useTicketOptions';
import { useUrlFilters } from '../../../utils/useUrlFilters';

const toValue = (label: string) => ({ value: label.toLowerCase().replace(' ', '-'), label });
const named = (options: { label: string }[]) => [...new Set(options.map(option => option.label))].map(label => ({ value: label, label }));

const ME = { value: 'me', label: 'Me' };
/** The server knows statuses by name, such as "in-progress", whatever they are called on screen. */
const statusValues = (labels: Record<TicketStatus, string>) =>
  TICKET_STATUS_ORDER.map(status => ({ value: TicketStatus[status].replace(/(?!^)[A-Z]/g, '-$&').toLowerCase(), label: labels[status] }));
const PRIORITIES = Object.values(TicketPriorityLabels).map(toValue);
const PAST_DATES = [
  { value: 'today', label: 'Today' },
  { value: '>=today-7d', label: 'Last 7 days' },
  { value: '>=today-30d', label: 'Last 30 days' },
  { value: '<today-30d', label: 'More than 30 days ago' },
];
const DUE_DATES = [
  { value: 'today', label: 'Today' },
  { value: 'today..today+7d', label: 'Next 7 days' },
  { value: '<today', label: 'Before today' },
  { value: 'none', label: 'No due date' },
];

const ADMIN_EXAMPLES = [
  { label: 'My active tickets', query: 'assignee:me status:open,in-progress' },
  { label: 'Overdue and important', query: 'is:overdue priority:high,critical' },
  { label: 'Open, and unassigned or critical', query: 'status:open (assignee:none OR priority:critical)' },
];
const CLIENT_EXAMPLES = [
  { label: 'Raised by me, not closed', query: 'raised-by:me -status:closed' },
  { label: 'Waiting for my reply', query: 'status:waiting-for-client raised-by:me' },
  { label: 'Waiting for my confirmation', query: 'status:resolved raised-by:me' },
  { label: 'Important in the last 30 days', query: 'priority:high,critical raised:>=today-30d' },
];

interface TicketSearchPageProps {
  isAdmin?: boolean;
  /** Clients search within one application. The search waits until it is known. */
  applicationId?: number;
}

const TicketSearchPage: React.FC<TicketSearchPageProps> = ({ isAdmin = false, applicationId }) => {
  const navigate = useNavigate();
  const { showToast } = useToast();
  const filters = useUrlFilters();
  const options = useTicketOptions(isAdmin ? ['types', 'clients', 'applications', 'users', 'assignees'] : ['types']);

  const [data, setData] = useState<FeedbackBasicDetailDto[]>([]);
  const [totalCount, setTotalCount] = useState(0);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string>();
  const [searchCount, setSearchCount] = useState(0); // Lets the same search be run again.
  const latestRequest = useRef(0);

  const query = filters.text('q');
  const request = { Query: query, Take: filters.pageSize, Skip: (filters.page - 1) * filters.pageSize };

  const fields = useMemo<QueryField[]>(() => [
    { key: 'status', label: 'Status', values: statusValues(isAdmin ? TicketStatusLabels : ClientStatusLabels) },
    { key: 'priority', label: 'Priority', values: PRIORITIES },
    { key: 'type', label: 'Type', values: named(options.types) },
    ...(isAdmin ? [
      { key: 'assignee', label: 'Assignee', values: [ME, { value: 'none', label: 'Unassigned' }, ...named(options.assignees)] },
      { key: 'client', label: 'Client', values: named(options.clients) },
      { key: 'application', label: 'Application', values: named(options.applications) },
      { key: 'due', label: 'Due date', values: DUE_DATES },
      { key: 'is', label: 'Overdue or due soon', values: [{ value: 'overdue', label: 'Overdue' }, { value: 'due-soon', label: 'Due today or tomorrow' }] },
    ] : []),
    { key: 'raised-by', label: 'Raised by', values: isAdmin ? named(options.users) : [ME] },
    { key: 'raised', label: 'Raised date', values: PAST_DATES },
    { key: 'updated', label: 'Last updated', values: PAST_DATES },
  ], [options, isAdmin]);

  useEffect(() => {
    if (!isAdmin && !applicationId) return;
    const load = async () => {
      const id = ++latestRequest.current;
      setIsLoading(true);
      const response = await searchTicketsAsync(request);
      if (id !== latestRequest.current) return; // A newer search has been made since.
      setIsLoading(false);
      setError(response.Success ? undefined : response.Message);
      setData(response.Success ? response.Data.Data : []);
      setTotalCount(response.Success ? response.Data.TotalCount : 0);
      if (response.Success) filters.leaveEmptyPage(response.Data);
    };
    load();
  }, [filters.key, searchCount, isAdmin, applicationId]);

  const getDataForExport = async () => {
    const response = await searchTicketsAsync({ ...request, IsForExport: true });
    if (response.Success) return response.Data.Data;
    showToast(response.Message, response.ResponseType);
    return [];
  };

  const search = (q: string) => {
    filters.update({ q });
    setSearchCount(count => count + 1);
  };

  return (
    <PagePanel title="Search">
      <GenericTable
        renderFilters={() => (
          <>
            <TicketSearchBox value={query} fields={fields} error={error} onSearch={search} />
            <div className="fh-query-help fh-sub">
              <span>Words are looked for in titles, descriptions and comments. Use a comma for any of several values (<code>priority:high,critical</code>), <code>-</code> to exclude (<code>-status:closed</code>), and <code>OR</code> with brackets to combine.</span>
              <div className="fh-tags">
                {(isAdmin ? ADMIN_EXAMPLES : CLIENT_EXAMPLES).map(example => (
                  <button type="button" key={example.query} title={example.query} onClick={() => search(example.query)}>{example.label}</button>
                ))}
              </div>
            </div>
          </>
        )}
        columns={(isAdmin ? adminTicketColumns : clientTicketColumns) as any}
        data={data}
        isLoading={isLoading}
        getRowId={(row: any) => row.Id}
        renderSelectionActions={isAdmin ? (ids, clear) => (
          <BulkTicketActions ids={ids as number[]} assignees={options.assignees} onClear={clear} onUpdated={() => setSearchCount(count => count + 1)} />
        ) : undefined}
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
        exportProps={{ enableExporting: true, fileName: 'Ticket search.xlsx', getServerExportData: getDataForExport }}
      />
    </PagePanel>
  );
};

export default TicketSearchPage;
