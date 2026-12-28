import React from 'react';
import { SCORE_LABELS } from '../types/feedback/SatisfactionDto';

/** Shows a score from 1 to 5. */
const Stars: React.FC<{ score: number }> = ({ score }) => (
  <span className="fh-stars" role="img" aria-label={`${score} of ${SCORE_LABELS.length}, ${SCORE_LABELS[score - 1]}`} title={SCORE_LABELS[score - 1]}>
    {SCORE_LABELS.map((label, index) => <span key={label}>{index < score ? '★' : '☆'}</span>)}
  </span>
);

export default Stars;
