import React, { useEffect, useState } from 'react';
import Modal from './Modal';
import { SatisfactionDto, SCORE_LABELS } from '../types/feedback/SatisfactionDto';
import { MAX_REASON_LENGTH } from '../types/feedback/TicketStatus';

interface ConfirmResolvedDialogProps {
  show: boolean;
  onCancel: () => void;
  /** Without a rating when the client did not choose a score. */
  onConfirm: (satisfaction?: SatisfactionDto) => void;
}

/** Lets a client confirm that a ticket is resolved, and say how it went if they want to. */
const ConfirmResolvedDialog: React.FC<ConfirmResolvedDialogProps> = ({ show, onCancel, onConfirm }) => {
  const [score, setScore] = useState(0);
  const [comment, setComment] = useState('');
  useEffect(() => {
    if (!show) return;
    setScore(0);
    setComment('');
  }, [show]);

  return (
    <Modal
      show={show}
      onClose={onCancel}
      title="Confirm that this is fixed"
      footer={(
        <>
          <button type="button" className="btn btn-outline-secondary" onClick={onCancel}>Cancel</button>
          <button type="button" className="btn btn-primary" onClick={() => onConfirm(score ? { Score: score, Comment: comment.trim() || undefined } : undefined)}>
            {score ? 'Confirm and Send Rating' : 'Confirm'}
          </button>
        </>
      )}
    >
      <p>The ticket will be closed.</p>
      <fieldset>
        <legend className="form-label">How satisfied are you with how it was handled? (optional)</legend>
        <div className="d-flex flex-wrap align-items-center gap-3">
          <div className="fh-stars pick">
            {SCORE_LABELS.map((label, index) => (
              <label key={label} title={label}>
                <input type="radio" name="score" className="visually-hidden" aria-label={`${index + 1} of ${SCORE_LABELS.length}, ${label}`} checked={score === index + 1} onChange={() => setScore(index + 1)} />
                <span aria-hidden="true">{index < score ? '★' : '☆'}</span>
              </label>
            ))}
          </div>
          {score > 0 && (
            <>
              <strong>{SCORE_LABELS[score - 1]}</strong>
              <button type="button" className="btn btn-sm btn-link p-0" onClick={() => setScore(0)}>Clear</button>
            </>
          )}
        </div>
      </fieldset>
      {score > 0 && (
        <div className="mt-3">
          <label className="form-label" htmlFor="satisfaction-comment">What went well, or what could be better? (optional)</label>
          <textarea className="form-control" id="satisfaction-comment" rows={3} maxLength={MAX_REASON_LENGTH} value={comment} onChange={e => setComment(e.target.value)} />
          <span className="fh-sub">The team will see your rating and comment.</span>
        </div>
      )}
    </Modal>
  );
};

export default ConfirmResolvedDialog;
