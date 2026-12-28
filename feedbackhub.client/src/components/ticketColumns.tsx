import { Link } from 'react-router-dom';
import Avatar from './Avatar';
import { DueDateLabel, PriorityBadge, StatusBadge } from './TicketBadges';
import { FeedbackBasicDetailDto } from '../types/feedback/FeedbackBasicDetailDto';
import { ClientStatusLabels, isFinished, TicketStatus, TicketStatusLabels } from '../types/feedback/TicketStatus';
import { TicketPriority, TicketPriorityLabels } from '../types/feedback/TicketPriority';
import { formatDate, formatToCustomDateTime, timeAgo } from '../utils/DateHelper';

/** Ticket list columns for admins. */
export const adminTicketColumns = [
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
  { id: 'DueDate', header: 'Due', cell: ({ row }: any) => <DueDateLabel dueDate={row.original.DueDate} isOverdue={row.original.IsOverdue} isDueSoon={row.original.IsDueSoon} />, exportValue: (row: any) => row.DueDate ?? '' },
  {
    id: 'Raised',
    header: 'Raised',
    exportable: false,
    cell: ({ row }: any) => <>{formatDate(row.original.CreatedDate)}<br /><span className="fh-sub">{row.original.CreatedBy}</span></>,
  },
];

type TicketRow = { row: { original: FeedbackBasicDetailDto } };

/** No longer means anything once a ticket is finished. */
const targetDate = (ticket: FeedbackBasicDetailDto) => (ticket.DueDate && !isFinished(ticket.Status) ? formatDate(ticket.DueDate) : '');

/** Ticket list columns for clients. */
export const clientTicketColumns = [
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
        <Link to={`/feedback/${ticket.Id}`} className={`fh-ticket-title ${ticket.HasNews ? 'news' : ''}`}>{ticket.Title}{ticket.HasNews && <span className="visually-hidden"> (has news)</span>}</Link>
        <span className="fh-sub">#{ticket.TicketId} · {ticket.FeedbackType}</span>
      </>
    ),
  },
  { id: 'Status', header: 'Status', cell: ({ row }: any) => <StatusBadge status={row.original.Status} />, exportValue: (row: any) => ClientStatusLabels[row.Status as TicketStatus] },
  { id: 'Priority', header: 'Priority', cell: ({ row }: any) => <PriorityBadge priority={row.original.Priority} />, exportValue: (row: any) => TicketPriorityLabels[row.Priority as TicketPriority] },
  { id: 'DueDate', header: 'Target Date', cell: ({ row }: TicketRow) => targetDate(row.original), exportValue: targetDate },
  {
    id: 'LastUpdated',
    header: 'Last Updated',
    cell: ({ row }: TicketRow) => <span title={formatToCustomDateTime(row.original.LastUpdated)}>{timeAgo(row.original.LastUpdated)}</span>,
    exportValue: (row: FeedbackBasicDetailDto) => formatToCustomDateTime(row.LastUpdated),
  },
  {
    id: 'Raised',
    header: 'Raised',
    exportable: false,
    cell: ({ row }: any) => <>{formatDate(row.original.CreatedDate)}<br /><span className="fh-sub">{row.original.CreatedBy}</span></>,
  },
];
