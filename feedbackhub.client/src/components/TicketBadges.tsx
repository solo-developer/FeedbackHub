import React from 'react';
import { TicketStatus } from '../types/feedback/TicketStatus';
import { TicketPriority, TicketPriorityLabels } from '../types/feedback/TicketPriority';
import { formatDate } from '../utils/DateHelper';
import { useStatusLabels } from '../utils/useStatusLabels';

/** Today and tomorrow by name, other days as a date. */
const describeDay = (date: string) => {
  const day = (offset: number) => {
    const now = new Date();
    return new Date(now.getFullYear(), now.getMonth(), now.getDate() + offset).toLocaleDateString('en-CA'); // yyyy-mm-dd
  };
  return date === day(0) ? 'today' : date === day(1) ? 'tomorrow' : formatDate(date);
};

export const StatusBadge: React.FC<{ status: TicketStatus }> = ({ status }) => (
  <span className={`fh-badge fh-status-${status}`}><span className="fh-dot" />{useStatusLabels()[status]}</span>
);

export const PriorityBadge: React.FC<{ priority: TicketPriority }> = ({ priority }) => (
  <span className={`fh-priority fh-priority-${priority}`}>
    <span className="fh-bars" aria-hidden="true">{[1, 2, 3, 4].map(step => <i key={step} className={step <= priority ? 'on' : ''} />)}</span>
    {TicketPriorityLabels[priority]}
  </span>
);

export const DueDateLabel: React.FC<{ dueDate?: string | null; isOverdue?: boolean; isDueSoon?: boolean }> = ({ dueDate, isOverdue, isDueSoon }) => {
  if (!dueDate) return null;
  if (isOverdue) return <span className="fh-overdue">Overdue, {formatDate(dueDate)}</span>;
  return <span className={isDueSoon ? 'fh-due-soon' : ''}>Due {isDueSoon ? describeDay(dueDate) : formatDate(dueDate)}</span>;
};
