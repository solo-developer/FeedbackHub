import React from 'react';
import { TicketStep } from '../types/feedback/FeedbackBasicDetailDto';
import { ClientStatusLabels, TicketStatus, TicketStatusHelp } from '../types/feedback/TicketStatus';
import { formatDate } from '../utils/DateHelper';

/** Shows a client how far their ticket is, and what its status means. */
const TicketProgress: React.FC<{ status: TicketStatus; steps: TicketStep[] }> = ({ status, steps }) => (
  <section className="card mb-3" aria-label="Progress">
    <div className="card-body">
      <ol className="fh-progress">
        {steps.map(step => (
          <li key={step.Status} className={step.IsCurrent ? 'current' : step.IsDone ? 'done' : ''} aria-current={step.IsCurrent ? 'step' : undefined}>
            <strong>{step.Status === TicketStatus.Open ? 'Raised' : ClientStatusLabels[step.Status]}{step.IsDone && <span className="visually-hidden"> (done)</span>}</strong>
            {/* On hold and waiting are pauses of the work, not steps of their own. */}
            {step.IsCurrent && step.Status !== status && <span className="paused">{ClientStatusLabels[status]}</span>}
            {step.ReachedAt && <span className="fh-sub">{formatDate(step.ReachedAt)}</span>}
          </li>
        ))}
      </ol>
      <p className="fh-sub mt-3 mb-0">{TicketStatusHelp[status]}</p>
    </div>
  </section>
);

export default TicketProgress;
