import React, { useState } from 'react';
import { bulkUpdateAsync } from '../services/FeedbackService';
import { FeedbackBulkUpdateDto } from '../types/feedback/FeedbackBulkUpdateDto';
import { adminNeedsReason, TICKET_STATUS_ORDER, TicketStatus, TicketStatusLabels } from '../types/feedback/TicketStatus';
import ReasonField from './ReasonField';
import { useToast } from '../contexts/ToastContext';

interface BulkTicketActionsProps {
  ids: number[];
  assignees: { value: number; label: string }[];
  onClear: () => void;
  /** Called after tickets were changed. */
  onUpdated: () => void;
}

/** Changes the status, assignee or due date of all selected tickets. */
const BulkTicketActions: React.FC<BulkTicketActionsProps> = ({ ids, assignees, onClear, onUpdated }) => {
  const { showToast } = useToast();
  const [status, setStatus] = useState('');
  const [reason, setReason] = useState('');
  const [assignee, setAssignee] = useState('');
  const [due, setDue] = useState<'' | 'set' | 'none'>('');
  const [dueDate, setDueDate] = useState('');
  const [isSaving, setIsSaving] = useState(false);

  const count = `${ids.length} ticket${ids.length === 1 ? '' : 's'}`;
  const newStatus = status ? Number(status) as TicketStatus : undefined;
  const needsReason = !!newStatus && adminNeedsReason(undefined, newStatus);
  const canApply = (status || assignee || due) && (due !== 'set' || dueDate) && (!needsReason || reason.trim());

  const apply = async () => {
    const changes: FeedbackBulkUpdateDto = {
      Ids: ids,
      Status: newStatus,
      StatusReason: needsReason ? reason.trim() : undefined,
      ChangeAssignee: !!assignee,
      AssignedToId: Number(assignee) || undefined, // "none" unassigns
      ChangeDueDate: !!due,
      DueDate: due === 'set' ? dueDate : undefined,
    };
    setIsSaving(true);
    const response = await bulkUpdateAsync(changes);
    setIsSaving(false);
    if (!response.Success) return showToast(response.Message, response.ResponseType);

    const { UpdatedCount: updated, Failures: failures } = response.Data;
    if (updated > 0) showToast(`Updated ${updated} ticket${updated === 1 ? '' : 's'}`, 'success', { autoClose: 3000 });
    if (failures.length > 0) {
      const reasons = failures.slice(0, 5).map(failure => (failure.TicketId ? `#${failure.TicketId}: ${failure.Reason}` : failure.Reason));
      if (failures.length > 5) reasons.push(`And ${failures.length - 5} more.`);
      showToast(`${failures.length} not updated. ${reasons.join(' ')}`, 'warning', { autoClose: false });
    }
    onClear();
    onUpdated();
  };

  return (
    <div className="fh-bulk" role="region" aria-label="Change selected tickets">
      <strong>{count} selected</strong>
      <select className="form-select" aria-label="Status" value={status} onChange={e => setStatus(e.target.value)}>
        <option value="">Keep status</option>
        {TICKET_STATUS_ORDER.map(value => <option key={value} value={value}>{TicketStatusLabels[value]}</option>)}
      </select>
      <select className="form-select" aria-label="Assignee" value={assignee} onChange={e => setAssignee(e.target.value)}>
        <option value="">Keep assignee</option>
        <option value="none">Unassigned</option>
        {assignees.map(option => <option key={option.value} value={option.value}>{option.label}</option>)}
      </select>
      <select className="form-select" aria-label="Due date" value={due} onChange={e => setDue(e.target.value as typeof due)}>
        <option value="">Keep due date</option>
        <option value="set">Set due date</option>
        <option value="none">Remove due date</option>
      </select>
      {due === 'set' && <input type="date" className="form-control" aria-label="New due date" value={dueDate} onChange={e => setDueDate(e.target.value)} />}
      <button type="button" className="btn btn-primary" disabled={!canApply || isSaving} onClick={apply}>{isSaving ? 'Updating...' : `Update ${count}`}</button>
      <button type="button" className="btn btn-link" onClick={onClear}>Clear selection</button>
      {newStatus && needsReason && <div className="w-100"><ReasonField status={newStatus} value={reason} onChange={setReason} hint={ids.length === 1 ? 'The client will see this.' : 'The client of each ticket will see this.'} /></div>}
    </div>
  );
};

export default BulkTicketActions;
