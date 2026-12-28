import React, { useEffect, useState } from 'react';
import { useLocation, useNavigate, useParams } from 'react-router-dom';
import AdminLayout from '../../Admin/AdminLayout';
import ConsumerLayout from '../../Consumer/ConsumerLayout';
import { useAuth } from '../../../contexts/AuthContext';
import { useToast } from '../../../contexts/ToastContext';
import { AppSwitcherProvider } from '../../../contexts/AppSwitcherContext';
import { ADMIN_ROLE } from '../../../utils/Constants';
import { EnumToDropdownOptions } from '../../../utils/EnumHelper';
import { formatDate, formatToCustomDateTime } from '../../../utils/DateHelper';
import { useStatusLabels } from '../../../utils/useStatusLabels';
import { handleApiResponse } from '../../../utils/ResponseHandler';
import { mergeTicketEdits } from '../../../utils/mergeTicketEdits';
import { useUnsavedWarning } from '../../../utils/useUnsavedWarning';
import { getAssigneeOptionsAsync, getFeedbackByIdAsync, updateFeedbackAsync, updateStatusAsync } from '../../../services/FeedbackService';
import { getAllFeedbackTypesAsync } from '../../../services/FeedbackTypeService';
import { markNotificationsReadAsync } from '../../../services/NotificationService';
import { FeedbackUpdateDto } from '../../../types/feedback/FeedbackUpdateDto';
import { FeedbackDto } from '../../../types/feedback/FeedbackBasicDetailDto';
import { FeedbackTypeDto } from '../../../types/feedbacktype/FeedbackTypeDto';
import { GenericDropdownDto } from '../../../types/GenericDropdownDto';
import { SatisfactionDto } from '../../../types/feedback/SatisfactionDto';
import { adminNeedsReason, isFinished, TICKET_STATUS_ORDER, TicketStatus } from '../../../types/feedback/TicketStatus';
import { TicketPriority } from '../../../types/feedback/TicketPriority';
import RichTextEditor from '../../../components/RichTextEditor';
import InlineLoader from '../../../components/InlineLoader';
import { DueDateLabel, PriorityBadge, StatusBadge } from '../../../components/TicketBadges';
import ConfirmResolvedDialog from '../../../components/ConfirmResolvedDialog';
import ReasonDialog from '../../../components/ReasonDialog';
import ReasonField from '../../../components/ReasonField';
import Stars from '../../../components/Stars';
import TicketProgress from '../../../components/TicketProgress';
import TicketActivity, { COMMENT_BOX_ID } from './TicketActivity';
import AttachmentSection from './AttachmentSection';
import LinkedFeedbacksSection from './LinkedFeedbacksSection';

type Tab = 'activity' | 'attachments' | 'links';
const TABS: { key: Tab; label: string }[] = [{ key: 'activity', label: 'Activity' }, { key: 'attachments', label: 'Attachments' }, { key: 'links', label: 'Links' }];

const toForm = (ticket: FeedbackDto): FeedbackUpdateDto => ({
  Id: ticket.Id,
  Title: ticket.Title,
  FeedbackTypeId: ticket.FeedbackTypeId,
  Status: ticket.Status,
  Priority: ticket.Priority,
  Description: ticket.Description,
  AssignedToId: ticket.AssignedToId ?? null,
  DueDate: ticket.DueDate ?? null,
  Version: ticket.Version,
});

const TicketPage: React.FC<{ feedbackId: number; isAdmin: boolean }> = ({ feedbackId, isAdmin }) => {
  const navigate = useNavigate();
  // Changes when a notification of this same ticket is opened, which loads what is new.
  const { key: visit } = useLocation();
  const { showToast } = useToast();

  const [ticket, setTicket] = useState<FeedbackDto>();
  const [isMissing, setIsMissing] = useState(false);
  const [saved, setSaved] = useState<FeedbackUpdateDto>();
  const [form, setForm] = useState<FeedbackUpdateDto>();
  const [isSaving, setIsSaving] = useState(false);
  const [feedbackTypes, setFeedbackTypes] = useState<FeedbackTypeDto[]>([]);
  const [assigneeOptions, setAssigneeOptions] = useState<GenericDropdownDto<number, string>[]>([]);
  const [activeTab, setActiveTab] = useState<Tab>('activity');
  const [activityKey, setActivityKey] = useState(0);
  const [conflict, setConflict] = useState<{ changedByOthers: string; changedByBoth: string }>();
  const [editorKey, setEditorKey] = useState(0);
  const [statusReason, setStatusReason] = useState('');
  const [isReopening, setIsReopening] = useState(false);
  const [isConfirming, setIsConfirming] = useState(false);
  const statusLabels = useStatusLabels();

  const hasChanges = JSON.stringify(form) !== JSON.stringify(saved);
  useUnsavedWarning(hasChanges);

  const loadTicket = async () => {
    const response = await getFeedbackByIdAsync(feedbackId);
    if (response.Success) {
      setTicket(response.Data);
      setSaved(toForm(response.Data));
      setForm(toForm(response.Data));
      setStatusReason('');
      setConflict(undefined);
    } else {
      setIsMissing(true);
      showToast(response.Message, response.ResponseType);
    }
    return response.Success;
  };

  useEffect(() => {
    getAllFeedbackTypesAsync().then(response => handleApiResponse(response, showToast, undefined, () => setFeedbackTypes(response.Data)));
  }, []);

  useEffect(() => {
    if (hasChanges) return; // Saving will point out anything newer.
    loadTicket().then(isFound => {
      if (!isFound) return;
      markNotificationsReadAsync(feedbackId);
      if (isAdmin) getAssigneeOptionsAsync(feedbackId).then(response => handleApiResponse(response, showToast, undefined, () => setAssigneeOptions(response.Data)));
    });
  }, [feedbackId, visit]);

  if (isMissing) return (
    <div className="fh-empty">
      <h1 className="h4 text-body">This ticket isn't available</h1>
      <p>It may have been removed, or you may not have access to it.</p>
      <button type="button" className="btn btn-primary" onClick={() => navigate('/')}>Go to dashboard</button>
    </div>
  );
  if (!ticket || !form) return <InlineLoader />;

  // Clients can change the details only until work starts.
  const canEdit = isAdmin || ticket.Status === TicketStatus.Open;
  // Keep showing the current assignee even if they can no longer be picked.
  const assignees = ticket.AssignedToId && !assigneeOptions.some(o => o.Value === ticket.AssignedToId)
    ? [...assigneeOptions, { Value: ticket.AssignedToId, Label: ticket.AssignedTo ?? '' }]
    : assigneeOptions;

  const change = (values: Partial<FeedbackUpdateDto>) => setForm(current => ({ ...current!, ...values }));

  const reload = () => {
    setActivityKey(key => key + 1);
    loadTicket();
  };

  // Someone else saved first: show their version with the unsaved edits kept on top, to be checked and saved again.
  const takeLatest = async () => {
    const response = await getFeedbackByIdAsync(feedbackId);
    if (!response.Success) return showToast(response.Message, response.ResponseType);
    const merged = mergeTicketEdits(toForm(ticket), toForm(response.Data), saved!, form);
    setTicket(response.Data);
    setSaved(merged.saved);
    setForm(merged.form);
    setConflict(merged);
    if (merged.isDescriptionNew) setEditorKey(key => key + 1);
    setActivityKey(key => key + 1);
    window.scrollTo({ top: 0 });
  };

  const needsReason = isAdmin && adminNeedsReason(ticket.Status, form.Status);

  const save = async () => {
    if (needsReason && !statusReason.trim()) return showToast('Write a reason for the new status first.', 'info');
    setIsSaving(true);
    // Send the stored description if only the editor's tidying differs, so it isn't recorded as an edit.
    const Description = form.Description === saved?.Description ? ticket.Description : form.Description;
    const response = await updateFeedbackAsync({ ...form, Description, StatusReason: needsReason ? statusReason.trim() : undefined });
    setIsSaving(false);
    if (!response.Success && response.Data?.IsConflict) return takeLatest();
    handleApiResponse(response, showToast, 'Feedback updated successfully', reload);
  };

  const changeStatus = async (newStatus: TicketStatus, message: string, reason?: string, satisfaction?: SatisfactionDto) => {
    const response = await updateStatusAsync({ FeedbackId: feedbackId, NewStatus: newStatus, OldStatus: ticket.Status, StatusReason: reason, Satisfaction: satisfaction });
    if (!response.Success && response.Data?.IsConflict) reload();
    handleApiResponse(response, showToast, message, reload);
  };

  const changeDescription = (Description: string, isUserEdit: boolean) => {
    change({ Description });
    // The editor tidies the stored HTML when it loads; that is not a change to save.
    if (!isUserEdit) setSaved(current => ({ ...current!, Description }));
  };

  const goToReply = () => {
    setActiveTab('activity');
    // After the tab is shown, because a hidden box cannot take the focus.
    setTimeout(() => document.getElementById(COMMENT_BOX_ID)?.focus());
  };

  const handleCommented = () => {
    if (isAdmin || ticket.Status !== TicketStatus.WaitingForClient) return;
    showToast('Thanks. The team can go on with your ticket.', 'success', { autoClose: 4000 });
    reload();
  };

  return (
    <>
      <div className="fh-ticket-head">
        <div>
          <span className="fh-sub">Ticket #{ticket.TicketId}</span>
          <h1>{ticket.Title}</h1>
          <div className="d-flex flex-wrap align-items-center gap-3">
            <StatusBadge status={ticket.Status} />
            <PriorityBadge priority={ticket.Priority} />
            {isAdmin
              ? <DueDateLabel dueDate={ticket.DueDate} isOverdue={ticket.IsOverdue} isDueSoon={ticket.IsDueSoon} />
              : ticket.DueDate && !isFinished(ticket.Status) && <span>Target date {formatDate(ticket.DueDate)}</span>}
          </div>
        </div>
        <div className="d-flex align-items-center gap-2">
          {hasChanges && <button type="button" className="btn btn-outline-secondary" onClick={() => { setForm(saved); setStatusReason(''); setConflict(undefined); }}>Discard</button>}
          {canEdit && <button type="button" className="btn btn-primary" onClick={save} disabled={!hasChanges || isSaving}>{isSaving ? 'Saving...' : 'Save Changes'}</button>}
        </div>
      </div>

      {conflict && (
        <div className="alert alert-warning" role="alert">
          <strong>Someone else changed this ticket while you were editing.</strong>{' '}
          {conflict.changedByOthers && <>They changed: {conflict.changedByOthers}. </>}
          {canEdit
            ? <>You are now seeing the latest version, with your unsaved changes kept. Check it, then save again.</>
            : <>Your changes were not saved, because work on the ticket has started. Copy what you need into a comment, then discard them.</>}
          {conflict.changedByBoth && <div>You both changed: {conflict.changedByBoth}. Your version is shown.</div>}
        </div>
      )}

      {!isAdmin && <TicketProgress status={ticket.Status} steps={ticket.Progress} />}

      {!isAdmin && ticket.Status === TicketStatus.WaitingForClient && (
        <div className="alert alert-warning d-flex flex-wrap justify-content-between align-items-center gap-2">
          <div>
            <strong>The team needs your reply</strong>
            {ticket.StatusReason && <div className="fh-reason">{ticket.StatusReason}</div>}
            <div>Answer in a comment. Attaching a file is not enough on its own.</div>
          </div>
          <button type="button" className="btn btn-sm btn-primary" onClick={goToReply}>Reply</button>
        </div>
      )}
      {!isAdmin && ticket.Status === TicketStatus.Resolved && (
        <div className="alert alert-success d-flex flex-wrap justify-content-between align-items-center gap-2">
          <span>This ticket is marked as resolved. Is it fixed for you?</span>
          <span className="d-flex gap-2">
            <button type="button" className="btn btn-sm btn-success" onClick={() => setIsConfirming(true)}>Confirm</button>
            <button type="button" className="btn btn-sm btn-outline-secondary" onClick={() => setIsReopening(true)}>Reopen</button>
          </span>
        </div>
      )}
      <ConfirmResolvedDialog
        show={isConfirming}
        onCancel={() => setIsConfirming(false)}
        onConfirm={satisfaction => {
          setIsConfirming(false);
          changeStatus(TicketStatus.Closed, satisfaction ? 'Thanks for your rating. The ticket is now closed.' : 'Thanks for confirming. The ticket is now closed.', undefined, satisfaction);
        }}
      />
      <ReasonDialog
        status={isReopening ? TicketStatus.Open : undefined}
        hint="The team will see this."
        onCancel={() => setIsReopening(false)}
        onConfirm={reason => { setIsReopening(false); changeStatus(TicketStatus.Open, 'The ticket has been reopened.', reason); }}
      />
      {!canEdit && ticket.Status !== TicketStatus.Resolved && ticket.Status !== TicketStatus.WaitingForClient && (
        <div className="alert alert-info">{ticket.StatusReason && <div className="fh-reason"><strong>Reason:</strong> {ticket.StatusReason}</div>}This ticket can no longer be edited. You can still add comments and attachments.</div>
      )}

      <div className="fh-ticket">
        <div className="d-grid gap-3">
          <section className="card">
            <div className="card-body">
              <div className="mb-3">
                <label className="form-label" htmlFor="title">Title</label>
                <input type="text" className="form-control" id="title" name="Title" value={form.Title} onChange={e => change({ Title: e.target.value })} disabled={!canEdit} required />
              </div>
              <label className="form-label">Description</label>
              <RichTextEditor key={`${canEdit}-${editorKey}`} value={form.Description} onChange={changeDescription} disabled={!canEdit} height={canEdit ? 300 : 220} />
            </div>
          </section>

          <section className="card">
            <div className="card-body">
              <ul className="nav nav-tabs mb-3">
                {TABS.map(tab => (
                  <li className="nav-item" key={tab.key}>
                    <button type="button" className={`nav-link ${activeTab === tab.key ? 'active' : ''}`} aria-pressed={activeTab === tab.key} onClick={() => setActiveTab(tab.key)}>{tab.label}</button>
                  </li>
                ))}
              </ul>
              {/* Kept in place while hidden, so a half-written comment is not lost. */}
              <div hidden={activeTab !== 'activity'}><TicketActivity reloadKey={`${activityKey}-${visit}`} feedbackId={feedbackId} canAddInternalNote={isAdmin} feedbackTypes={feedbackTypes} onCommented={handleCommented} /></div>
              {activeTab === 'attachments' && <AttachmentSection feedbackId={feedbackId} onChanged={() => setActivityKey(key => key + 1)} />}
              {activeTab === 'links' && <LinkedFeedbacksSection feedbackId={feedbackId} onChanged={() => setActivityKey(key => key + 1)} />}
            </div>
          </section>
        </div>

        <aside className="card">
          <div className="card-body d-grid gap-3">
            <div>
              <label className="form-label" htmlFor="status">Status</label>
              <select className="form-select" id="status" name="Status" value={form.Status} disabled={!isAdmin} onChange={e => change({ Status: Number(e.target.value) })}>
                {TICKET_STATUS_ORDER.map(status => <option key={status} value={status}>{statusLabels[status]}</option>)}
              </select>
            </div>
            {needsReason && <ReasonField status={form.Status} value={statusReason} onChange={setStatusReason} />}
            <div>
              <label className="form-label" htmlFor="priority">Priority</label>
              <select className="form-select" id="priority" name="Priority" value={form.Priority} disabled={!canEdit} onChange={e => change({ Priority: Number(e.target.value) })}>
                {EnumToDropdownOptions(TicketPriority).map(p => <option key={p.value} value={p.value}>{p.label}</option>)}
              </select>
            </div>
            <div>
              <label className="form-label" htmlFor="type">Type</label>
              <select className="form-select" id="type" name="FeedbackTypeId" value={form.FeedbackTypeId} disabled={!canEdit} onChange={e => change({ FeedbackTypeId: Number(e.target.value) })}>
                {feedbackTypes.map(t => <option key={t.Id} value={t.Id}>{t.Type}</option>)}
              </select>
            </div>
            {isAdmin && (
              <>
                <div>
                  <label className="form-label" htmlFor="assignee">Assignee</label>
                  <select className="form-select" id="assignee" name="AssignedToId" value={form.AssignedToId ?? ''} onChange={e => change({ AssignedToId: Number(e.target.value) || null })}>
                    <option value="">Unassigned</option>
                    {assignees.map(o => <option key={o.Value} value={o.Value}>{o.Label}</option>)}
                  </select>
                </div>
                <div>
                  <label className="form-label" htmlFor="due-date">Due date</label>
                  <input className="form-control" type="date" id="due-date" name="DueDate" value={form.DueDate ?? ''} onChange={e => change({ DueDate: e.target.value || null })} />
                  {ticket.HasAutomaticDueDate && form.DueDate === saved?.DueDate && <span className="fh-sub">Follows from the priority, until you change it.</span>}
                </div>
              </>
            )}
            <hr className="my-1" />
            <dl className="fh-facts">
              <dt>Client</dt><dd>{ticket.Client}</dd>
              <dt>Application</dt><dd>{ticket.Application}</dd>
              <dt>Raised by</dt><dd>{ticket.CreatedBy}</dd>
              {ticket.EnteredBy && <><dt>Entered by</dt><dd>{ticket.EnteredBy}</dd></>}
              <dt>Raised</dt><dd>{formatToCustomDateTime(ticket.CreatedDate.toString())}</dd>
              {ticket.Satisfaction && <><dt>Client rating</dt><dd><Stars score={ticket.Satisfaction.Score} />{ticket.Satisfaction.Comment && <div className="fh-reason">{ticket.Satisfaction.Comment}</div>}</dd></>}
            </dl>
          </div>
        </aside>
      </div>
    </>
  );
};

const EditFeedbackPage: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const { role, loading } = useAuth();
  if (loading) return <InlineLoader />;

  const isAdmin = role === ADMIN_ROLE;
  const page = <TicketPage key={id} feedbackId={Number(id)} isAdmin={isAdmin} />;
  return isAdmin
    ? <AdminLayout>{page}</AdminLayout>
    : <AppSwitcherProvider><ConsumerLayout>{page}</ConsumerLayout></AppSwitcherProvider>;
};

export default EditFeedbackPage;
