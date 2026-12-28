import React, { useEffect, useState } from 'react';
import { useToast } from '../../../contexts/ToastContext';
import Avatar from '../../../components/Avatar';
import ConfirmDialog from '../../../components/ConfirmDialog';
import Stars from '../../../components/Stars';
import { StatusBadge } from '../../../components/TicketBadges';
import { addFeedbackCommentAsync, getCommentsAsync, getRevisionsByFeedbackIdAsync } from '../../../services/FeedbackService';
import { FeedbackCommentDto } from '../../../types/feedback/FeedbackCommentDto';
import { FeedbackChangedFieldDto, FeedbackRevisionDto } from '../../../types/feedback/FeedbackRevisionDto';
import { FeedbackTypeDto } from '../../../types/feedbacktype/FeedbackTypeDto';
import { TicketStatus } from '../../../types/feedback/TicketStatus';
import { formatDate, formatToCustomDateTime, timeAgo } from '../../../utils/DateHelper';

interface TicketActivityProps {
  feedbackId: number;
  canAddInternalNote: boolean;
  feedbackTypes: FeedbackTypeDto[];
  /** Changing this reloads the timeline. */
  reloadKey: string;
  /** Called after a comment was added. */
  onCommented?: () => void;
}

export const COMMENT_BOX_ID = 'new-comment';

type Entry = { at: string; by: string; comment?: FeedbackCommentDto; revision?: FeedbackRevisionDto };

const Change: React.FC<{ field: FeedbackChangedFieldDto; feedbackTypes: FeedbackTypeDto[] }> = ({ field, feedbackTypes }) => {
  const { FieldName: name, OldValue: oldValue, NewValue: newValue } = field;

  if (name === 'LinkedTicket') return <>{newValue ? `Linked ${newValue}` : `Unlinked ${oldValue}`}</>;
  if (name === 'Attachment') return <>{newValue ? `Attached ${newValue}` : `Removed the file ${oldValue}`}</>;
  if (name === 'Description') return <>Updated the description</>;
  if (name === 'Satisfaction') return <>Rated it <Stars score={Number(newValue)} /></>;
  if (name === 'Status') {
    const badge = (value?: string) => {
      const status = TicketStatus[value as keyof typeof TicketStatus];
      return status ? <StatusBadge status={status} /> : value;
    };
    return <>Status {badge(oldValue)} to {badge(newValue)}</>;
  }

  const show = (value?: string) => {
    if (!value) return 'none';
    if (name === 'FeedbackTypeId') return feedbackTypes.find(type => type.Id === Number(value))?.Type ?? value;
    return name === 'DueDate' ? formatDate(value) : value;
  };
  const label = name === 'FeedbackTypeId' ? 'Type' : name === 'Priority' ? 'Priority' : field.DisplayName;
  return <>{label} <del>{show(oldValue)}</del> to <strong>{show(newValue)}</strong></>;
};

/** Comments and changes to the ticket in one timeline, newest first. */
const TicketActivity: React.FC<TicketActivityProps> = ({ feedbackId, canAddInternalNote, feedbackTypes, reloadKey, onCommented }) => {
  const { showToast } = useToast();
  const [entries, setEntries] = useState<Entry[]>();
  const [show, setShow] = useState<'all' | 'comments'>('all');
  const [newComment, setNewComment] = useState('');
  const [isInternal, setIsInternal] = useState(false);
  const [isConfirming, setIsConfirming] = useState(false);

  const load = async () => {
    const [comments, revisions] = await Promise.all([getCommentsAsync(feedbackId), getRevisionsByFeedbackIdAsync(feedbackId)]);
    if (!comments.Success) return showToast(comments.Message, comments.ResponseType);
    if (!revisions.Success) return showToast(revisions.Message, revisions.ResponseType);

    setEntries([
      ...comments.Data.map((comment: FeedbackCommentDto) => ({ at: comment.EnteredDate.toString(), by: comment.EnteredBy, comment })),
      ...revisions.Data.map((revision: FeedbackRevisionDto) => ({ at: revision.ChangedAt, by: revision.ChangedBy, revision })),
    ].sort((a, b) => new Date(b.at).getTime() - new Date(a.at).getTime()));
  };

  useEffect(() => { load(); }, [feedbackId, reloadKey]);

  const askToAdd = () => {
    if (newComment.trim()) setIsConfirming(true);
    else showToast('Please enter comment.', 'info', { autoClose: 3000 });
  };

  const addComment = async () => {
    setIsConfirming(false);
    const response = await addFeedbackCommentAsync({ FeedbackId: feedbackId, Comment: newComment, IsInternal: isInternal });
    if (!response.Success) return showToast(response.Message, response.ResponseType, { autoClose: 3000 });
    setNewComment('');
    setIsInternal(false);
    load();
    onCommented?.();
  };

  const visible = entries?.filter(entry => show === 'all' || entry.comment) ?? [];

  return (
    <>
      <textarea className="form-control" id={COMMENT_BOX_ID} rows={3} aria-label="Comment" placeholder={isInternal ? 'Write a note for your team' : 'Write a comment'} value={newComment} onChange={e => setNewComment(e.target.value)} />
      <div className="d-flex flex-wrap align-items-center gap-3 mt-2">
        {canAddInternalNote && (
          <div className="form-check m-0">
            <input className="form-check-input" type="checkbox" id="internal-note" checked={isInternal} onChange={e => setIsInternal(e.target.checked)} />
            <label className="form-check-label" htmlFor="internal-note">Internal note (hidden from the client)</label>
          </div>
        )}
        <button type="button" className="btn btn-primary btn-sm ms-auto" onClick={askToAdd}>{isInternal ? 'Add Internal Note' : 'Add Comment'}</button>
      </div>

      <div className="d-flex justify-content-between align-items-center mt-4">
        <h2 className="h6 m-0">Activity</h2>
        <select className="form-select form-select-sm w-auto" aria-label="Show" value={show} onChange={e => setShow(e.target.value as 'all' | 'comments')}>
          <option value="all">Everything</option>
          <option value="comments">Comments only</option>
        </select>
      </div>

      {entries && visible.length === 0 && <p className="fh-sub mt-3 mb-0">Nothing has happened on this ticket yet.</p>}
      <ul className="fh-timeline">
        {visible.map(({ at, by, comment, revision }) => (
          <li key={revision ? `r${revision.Id}` : `c${at}${by}`}>
            <Avatar name={by} />
            <div className="body">
              <strong>{by}</strong> <span className="fh-sub" title={formatToCustomDateTime(at)}>{timeAgo(at)}</span>
              {comment?.IsInternal && <span className="fh-badge fh-status-6 ms-2">Internal note</span>}
              {comment && <div className={`fh-comment ${comment.IsInternal ? 'internal' : ''}`}>{comment.Comment}</div>}
              {revision?.ChangedFields.map((field, index) => <div key={index} className="fh-change"><Change field={field} feedbackTypes={feedbackTypes} /></div>)}
              {revision?.Reason && <div className="fh-comment">{revision.Reason}</div>}
            </div>
          </li>
        ))}
      </ul>

      <ConfirmDialog
        show={isConfirming}
        onHide={() => setIsConfirming(false)}
        onConfirm={addComment}
        title={isInternal ? 'Add this internal note?' : 'Add this comment?'}
        message={isInternal ? 'Only admins will see it. It cannot be edited or removed later.' : 'It cannot be edited or removed later.'}
        confirmText={isInternal ? 'Add Note' : 'Add Comment'}
      />
    </>
  );
};

export default TicketActivity;
