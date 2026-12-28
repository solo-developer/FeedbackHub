import React, { useEffect, useState } from 'react';
import Modal from './Modal';
import ReasonField from './ReasonField';
import { REASON_PROMPTS, TicketStatus } from '../types/feedback/TicketStatus';

interface ReasonDialogProps {
  /** The status that needs a reason. The dialog is closed without one. */
  status?: TicketStatus;
  onCancel: () => void;
  onConfirm: (reason: string) => void;
  hint?: string;
}

/** Asks for the reason of a change of status before it is made. */
const ReasonDialog: React.FC<ReasonDialogProps> = ({ status, onCancel, onConfirm, hint }) => {
  const [reason, setReason] = useState('');
  useEffect(() => { if (status) setReason(''); }, [status]);

  const prompt = status && REASON_PROMPTS[status];
  return (
    <Modal
      show={!!status}
      onClose={onCancel}
      title={prompt?.title ?? ''}
      footer={(
        <>
          <button type="button" className="btn btn-outline-secondary" onClick={onCancel}>Cancel</button>
          <button type="button" className="btn btn-primary" disabled={!reason.trim()} onClick={() => onConfirm(reason.trim())}>{prompt?.confirm}</button>
        </>
      )}
    >
      {status && <ReasonField status={status} value={reason} onChange={setReason} hint={hint} autoFocus />}
    </Modal>
  );
};

export default ReasonDialog;
