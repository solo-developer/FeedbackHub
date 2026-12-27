import React from 'react';
import { BoardFeedbackDetailDto } from '../types/feedback/BoardFeedbackDto';
import { timeAgo } from '../utils/DateHelper';
import Avatar from './Avatar';
import { DueDateLabel, PriorityBadge } from './TicketBadges';

const FeedbackCard: React.FC<{ feedback: BoardFeedbackDetailDto }> = ({ feedback }) => (
  <div className="fh-card" onClick={() => window.open(`/feedback/${feedback.Id}`, '_blank', 'noopener,noreferrer')}>
    <div className="d-flex justify-content-between gap-2 fh-sub">
      <span className="d-inline-flex align-items-center gap-2"><span className="fh-dot" style={{ color: feedback.FeedbackType.Color }} />{feedback.FeedbackType.Type}</span>
      <span>#{feedback.TicketId}</span>
    </div>
    <p>{feedback.Title}</p>
    <div className="fh-card-foot">
      <PriorityBadge priority={feedback.Priority} />
      <DueDateLabel dueDate={feedback.DueDate} isOverdue={feedback.IsOverdue} isDueSoon={feedback.IsDueSoon} />
    </div>
    <div className="d-flex justify-content-between align-items-center gap-2 mt-1 fh-sub">
      <span>{feedback.RaisedBy}, {timeAgo(feedback.RaisedDate.toString())}</span>
      {feedback.AssignedTo && <Avatar name={feedback.AssignedTo} small />}
    </div>
  </div>
);

export default FeedbackCard;
