import React, { useId } from 'react';
import { MAX_REASON_LENGTH, REASON_PROMPTS, TicketStatus } from '../types/feedback/TicketStatus';

interface ReasonFieldProps {
  /** The status that is explained. */
  status: TicketStatus;
  value: string;
  onChange: (value: string) => void;
  hint?: string;
  autoFocus?: boolean;
}

/** Asks why a ticket gets a status, in words that fit the status. */
const ReasonField: React.FC<ReasonFieldProps> = ({ status, value, onChange, hint = 'The client will see this.', autoFocus }) => {
  const id = useId();
  return (
    <div>
      <label className="form-label" htmlFor={id}>{REASON_PROMPTS[status]?.label}</label>
      <textarea className="form-control" id={id} rows={3} required maxLength={MAX_REASON_LENGTH} autoFocus={autoFocus} aria-describedby={`${id}-hint`} value={value} onChange={e => onChange(e.target.value)} />
      <span className="fh-sub" id={`${id}-hint`}>{hint}</span>
    </div>
  );
};

export default ReasonField;
