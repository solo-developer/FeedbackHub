import React, { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { StatusBadge } from './TicketBadges';
import { FeedbackBasicDetailDto } from '../types/feedback/FeedbackBasicDetailDto';
import { ServiceResponseType } from '../types/ServiceResponseType';

export type FindSimilar = (title: string) => Promise<ServiceResponseType<FeedbackBasicDetailDto[]>>;

/** Existing tickets like the one being written. Only a hint, so when it fails nothing is shown. */
const SimilarTickets: React.FC<{ title: string; find: FindSimilar }> = ({ title, find }) => {
  const [tickets, setTickets] = useState<FeedbackBasicDetailDto[]>([]);
  const text = title.trim();

  useEffect(() => {
    let isCurrent = true;
    const timer = setTimeout(async () => {
      const response = text.length < 3 ? undefined : await find(text);
      if (isCurrent) setTickets(response?.Success ? response.Data : []);
    }, 400);
    return () => { isCurrent = false; clearTimeout(timer); };
  }, [text, find]);

  return (
    <div role="status">
      {tickets.length > 0 && (
        <div className="fh-similar">
          <strong>Has this been reported already?</strong>
          <ul>
            {tickets.map(ticket => (
              <li key={ticket.Id}>
                <Link to={`/feedback/${ticket.Id}`} target="_blank" rel="noopener">#{ticket.TicketId} {ticket.Title}<span className="visually-hidden"> (opens in a new tab)</span></Link>
                <StatusBadge status={ticket.Status} />
              </li>
            ))}
          </ul>
          <span className="fh-sub">If one of these is the same, add a comment there instead.</span>
        </div>
      )}
    </div>
  );
};

export default SimilarTickets;
