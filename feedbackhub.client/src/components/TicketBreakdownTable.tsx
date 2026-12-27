import React from 'react';
import { Link } from 'react-router-dom';
import GenericTable from './GenericTable';
import { TicketBreakdownDto } from '../types/client/TicketBreakdown';
import { TICKET_STATUS_ORDER, TicketStatus, TicketStatusLabels } from '../types/feedback/TicketStatus';
import { formatDate, timeAgo } from '../utils/DateHelper';

export const countOf = (row: TicketBreakdownDto, ...statuses: TicketStatus[]) =>
  row.Statuses.filter(s => statuses.includes(s.Status)).reduce((sum, s) => sum + s.Count, 0);

interface TicketBreakdownTableProps {
  title?: string;
  rows: TicketBreakdownDto[];
  isLoading: boolean;
  /** Heading of the first column. */
  nameHeader: string;
  /** Address of the page about a row, if there is one. */
  rowLink?: (row: TicketBreakdownDto) => string;
  /** Address of the ticket list for a row, ending so that more filters can be added. */
  listLink: (row: TicketBreakdownDto) => string;
  exportName: string;
  paginated?: boolean;
}

/** One row per client or application, with a linked count for every status. Click a heading to sort. */
const TicketBreakdownTable: React.FC<TicketBreakdownTableProps> = ({ title, rows, isLoading, nameHeader, rowLink, listLink, exportName, paginated }) => {
  const number = (id: string, header: string, value: (row: TicketBreakdownDto) => number, query: string, alert = false, dot?: TicketStatus) => ({
    id,
    header: dot ? () => <><i className={`fh-dot fh-dot-${dot}`} />&nbsp; {header}</> : header,
    exportHeader: header,
    enableSorting: true,
    accessorFn: value,
    exportValue: value,
    cell: ({ row: { original } }: any) => {
      const count = value(original);
      if (!count) return <span className="fh-zero">0</span>;
      return <Link className={`fh-number ${alert ? 'attention' : ''}`} to={`${listLink(original)}&${query}`} aria-label={`${count} ${header}, ${original.Name}`}>{count}</Link>;
    },
  });

  const columns = [
    {
      id: 'Name',
      header: nameHeader,
      accessorKey: 'Name',
      enableSorting: true,
      cell: ({ row: { original } }: any) => (
        <>
          {rowLink ? <Link to={rowLink(original)} className="fh-ticket-title">{original.Name}</Link> : <strong className="fw-semibold d-block">{original.Name}</strong>}
          <span className="fh-sub">{original.Code}</span>
        </>
      ),
    },
    ...TICKET_STATUS_ORDER.map(status => number(TicketStatus[status], TicketStatusLabels[status], row => countOf(row, status), `status=${status}`, false, status)),
    number('Overdue', 'Overdue', row => row.OverdueCount, 'overdue=1', true),
    number('Unassigned', 'Unassigned', row => row.UnassignedCount, 'status=1&assignee=none', true),
    {
      id: 'OldestActive',
      header: 'Oldest active',
      enableSorting: true,
      // Without a date, sort as the newest.
      accessorFn: (row: TicketBreakdownDto) => row.OldestActiveDate ? Date.now() - new Date(row.OldestActiveDate).getTime() : 0,
      exportValue: (row: TicketBreakdownDto) => row.OldestActiveDate ? formatDate(row.OldestActiveDate) : '',
      cell: ({ row: { original } }: any) => original.OldestActiveDate
        ? <span className="text-nowrap" title={formatDate(original.OldestActiveDate)}>{timeAgo(original.OldestActiveDate)}</span>
        : <span className="fh-zero">None</span>,
    },
  ];

  return <GenericTable renderFilters={title ? () => <h2 className="h6 mb-0">{title}</h2> : undefined} columns={columns as any} data={rows} isLoading={isLoading} enablePagination={paginated} exportProps={{ enableExporting: true, fileName: exportName }} />;
};

export default TicketBreakdownTable;
