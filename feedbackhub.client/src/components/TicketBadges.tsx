import React from 'react';
import { TicketStatus, TicketStatusLabels } from '../types/feedback/TicketStatus';
import { TicketPriority, TicketPriorityLabels } from '../types/feedback/TicketPriority';
import { formatDate } from '../utils/DateHelper';

export const StatusBadge: React.FC<{ status: TicketStatus }> = ({ status }) => (
  <span className={`fh-badge fh-status-${status}`}><span className="fh-dot" />{TicketStatusLabels[status]}</span>
);

export const PriorityBadge: React.FC<{ priority: TicketPriority }> = ({ priority }) => (
  <span className={`fh-priority fh-priority-${priority}`}>
    <span className="fh-bars" aria-hidden="true">{[1, 2, 3, 4].map(step => <i key={step} className={step <= priority ? 'on' : ''} />)}</span>
    {TicketPriorityLabels[priority]}
  </span>
);

export const DueDateLabel: React.FC<{ dueDate?: string | null; isOverdue?: boolean }> = ({ dueDate, isOverdue }) => dueDate
  ? <span className={isOverdue ? 'fh-overdue' : ''}>{isOverdue ? 'Overdue, ' : 'Due '}{formatDate(dueDate)}</span>
  : null;
