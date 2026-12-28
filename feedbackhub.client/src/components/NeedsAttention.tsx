import React, { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { StatusBadge } from './TicketBadges';
import { getNeedsAttentionAsync } from '../services/FeedbackService';
import { PaginatedDataResponseDto } from '../types/PaginatedDataResponseDto';
import { TicketToAnswerDto } from '../types/feedback/FeedbackBasicDetailDto';
import { TicketStatus } from '../types/feedback/TicketStatus';
import { timeAgo } from '../utils/DateHelper';

/** The client's own tickets, in all their applications, that cannot go on without them. */
const NeedsAttention: React.FC = () => {
  const [tickets, setTickets] = useState<PaginatedDataResponseDto<TicketToAnswerDto>>();
  const [hasFailed, setHasFailed] = useState(false);

  useEffect(() => {
    let isCurrent = true;
    getNeedsAttentionAsync().then(response => {
      if (!isCurrent) return;
      if (response.Success) setTickets(response.Data);
      else setHasFailed(true);
    });
    return () => { isCurrent = false; };
  }, []);

  if (hasFailed) return <div className="alert alert-warning">The tickets that need your attention couldn't be loaded. Reload the page to try again.</div>;
  if (!tickets) return null;
  if (tickets.TotalCount === 0) return <p className="fh-all-clear">Nothing is waiting for you.</p>;

  const hidden = tickets.TotalCount - tickets.Data.length;
  return (
    <section className="card fh-needs mb-3">
      <div className="card-body">
        <h2>Needs your attention</h2>
        <ul>
          {tickets.Data.map(ticket => (
            <li key={ticket.Id}>
              <div>
                <Link to={`/feedback/${ticket.Id}`} className="fh-ticket-title">{ticket.Title}</Link>
                <span className="fh-sub">#{ticket.TicketId} · {ticket.Application}{ticket.Since && ` · ${timeAgo(ticket.Since)}`}</span>
                {ticket.Status === TicketStatus.WaitingForClient && ticket.Reason && <p>{ticket.Reason}</p>}
              </div>
              <StatusBadge status={ticket.Status} />
              <Link to={`/feedback/${ticket.Id}`} className="btn btn-sm btn-outline-primary">{ticket.Status === TicketStatus.Resolved ? 'Check and confirm' : 'Reply'}<span className="visually-hidden"> on ticket #{ticket.TicketId}</span></Link>
            </li>
          ))}
        </ul>
        {hidden > 0 && <p className="fh-sub mb-0">And {hidden} more. They will show up here once you have answered these.</p>}
      </div>
    </section>
  );
};

export default NeedsAttention;
