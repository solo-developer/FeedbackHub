import React, { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import FilePicker from './FilePicker';
import RichTextEditor from './RichTextEditor';
import { useToast } from '../contexts/ToastContext';
import { getAllFeedbackTypesAsync } from '../services/FeedbackTypeService';
import { SaveFeedbackDto } from '../types/feedback/SaveFeedbackDto';
import { TicketPriority } from '../types/feedback/TicketPriority';
import { FeedbackTypeDto } from '../types/feedbacktype/FeedbackTypeDto';
import { ServiceResponseType } from '../types/ServiceResponseType';
import { addAllowedFiles } from '../utils/attachmentRules';
import { EnumToDropdownOptions } from '../utils/EnumHelper';
import { useUnsavedWarning } from '../utils/useUnsavedWarning';

interface TicketFormProps {
  /** Saves the ticket and returns its id. */
  onSave: (ticket: SaveFeedbackDto) => Promise<ServiceResponseType<number>>;
  /** Extra fields, shown first. */
  children?: React.ReactNode;
}

/** Form for a new ticket. Opens the ticket once it is saved. */
const TicketForm: React.FC<TicketFormProps> = ({ onSave, children }) => {
  const navigate = useNavigate();
  const { showToast } = useToast();
  const [feedbackTypes, setFeedbackTypes] = useState<FeedbackTypeDto[]>([]);
  const [ticket, setTicket] = useState<SaveFeedbackDto>({ FeedbackTypeId: 0, Priority: TicketPriority.Medium, Title: '', Description: '', Attachments: [] });
  const [isSaving, setIsSaving] = useState(false);

  useEffect(() => {
    getAllFeedbackTypesAsync().then(response => {
      if (response.Success) setFeedbackTypes(response.Data);
      else showToast(response.Message, response.ResponseType);
    });
  }, []);

  useUnsavedWarning(!!(ticket.Title.trim() || ticket.Description || ticket.Attachments.length));

  const change = (values: Partial<SaveFeedbackDto>) => setTicket(current => ({ ...current, ...values }));

  /** Files pasted or dropped into the description are attached instead of being put in the text. */
  const attach = (added: File[]) => {
    const { files, problems } = addAllowedFiles(ticket.Attachments, added);
    change({ Attachments: files });
    if (problems.length > 0) showToast(problems.join(' '), 'info');
    else showToast(added.length === 1 ? `Attached ${added[0].name}` : `Attached ${added.length} files`, 'success', { autoClose: 3000 });
  };

  const submit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (isSaving) return;
    if (!ticket.Description) return showToast('Please describe the issue or request.', 'info');

    setIsSaving(true);
    const response = await onSave(ticket);
    if (response.Success) {
      showToast('Ticket submitted successfully', 'success', { autoClose: 3000 });
      navigate(`/feedback/${response.Data}`, { replace: true }); // Going back should not return to an empty form.
    } else {
      setIsSaving(false);
      showToast(response.Message, response.ResponseType);
    }
  };

  return (
    <form onSubmit={submit} className="d-grid gap-3">
      {children}
      <div className="fh-form-row">
        <div>
          <label className="form-label" htmlFor="ticket-type">Type</label>
          <select className="form-select" id="ticket-type" required value={ticket.FeedbackTypeId || ''} onChange={e => change({ FeedbackTypeId: Number(e.target.value) })}>
            <option value="">Select...</option>
            {feedbackTypes.map(type => <option key={type.Id} value={type.Id}>{type.Type}</option>)}
          </select>
        </div>
        <div>
          <label className="form-label" htmlFor="ticket-priority">Priority</label>
          <select className="form-select" id="ticket-priority" value={ticket.Priority} onChange={e => change({ Priority: Number(e.target.value) })}>
            {EnumToDropdownOptions(TicketPriority).map(option => <option key={option.value} value={option.value}>{option.label}</option>)}
          </select>
        </div>
      </div>
      <div>
        <label className="form-label" htmlFor="ticket-title">Title</label>
        <input type="text" className="form-control" id="ticket-title" required maxLength={255} value={ticket.Title} onChange={e => change({ Title: e.target.value })} />
      </div>
      <div>
        <label className="form-label">Description</label>
        <RichTextEditor value={ticket.Description} onChange={Description => change({ Description })} onFiles={attach} />
      </div>
      <div>
        <span className="form-label d-block">Attachments</span>
        <FilePicker files={ticket.Attachments} onChange={Attachments => change({ Attachments })} disabled={isSaving} />
      </div>
      <div className="text-end">
        <button type="submit" className="btn btn-primary" disabled={isSaving}>{isSaving ? 'Submitting...' : 'Submit'}</button>
      </div>
    </form>
  );
};

export default TicketForm;
