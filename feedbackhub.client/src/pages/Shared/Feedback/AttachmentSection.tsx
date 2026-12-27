import React, { useEffect, useState } from 'react';
import ConfirmDialog from '../../../components/ConfirmDialog';
import FilePicker from '../../../components/FilePicker';
import FileThumbnail, { useFileAddress } from '../../../components/FileThumbnail';
import Modal from '../../../components/Modal';
import { useToast } from '../../../contexts/ToastContext';
import { deleteAttachmentAsync, getAttachmentFileAsync, saveFile } from '../../../services/AttachmentService';
import { getAttachmentsAsync, saveFeedbackAttachments } from '../../../services/FeedbackService';
import { FeedbackAttachmentDto } from '../../../types/feedback/FeedbackAttachmentDto';
import { isImage } from '../../../utils/attachmentRules';
import { formatToCustomDateTime } from '../../../utils/DateHelper';
import { buildFormData } from '../../../utils/FormDataHelper';
import { handleApiResponse } from '../../../utils/ResponseHandler';

interface AttachmentSectionProps {
  feedbackId: number;
  /** Called after a file is added or removed. */
  onChanged: () => void;
}

const FullImage: React.FC<{ image: Blob; name: string }> = ({ image, name }) => {
  const address = useFileAddress(image);
  return address ? <img className="fh-preview" src={address} alt={name} /> : null;
};

const AttachmentRow: React.FC<{ attachment: FeedbackAttachmentDto; onRemove: () => void }> = ({ attachment, onRemove }) => {
  const { showToast } = useToast();
  const { AttachmentIdentifier: identifier, DisplayName: name } = attachment;
  const [image, setImage] = useState<Blob>();
  const [isPreviewing, setIsPreviewing] = useState(false);

  useEffect(() => {
    if (!isImage(name)) return;
    let isCurrent = true;
    getAttachmentFileAsync(identifier).then(response => { if (isCurrent && response.Success) setImage(response.Data); });
    return () => { isCurrent = false; };
  }, [identifier, name]);

  const download = async () => {
    if (image) return saveFile(image, name);
    const response = await getAttachmentFileAsync(identifier);
    if (response.Success) saveFile(response.Data, name);
    else showToast(response.Message, response.ResponseType);
  };

  return (
    <li>
      {image
        ? <button type="button" className="fh-thumb-button" aria-label={`Preview ${name}`} onClick={() => setIsPreviewing(true)}><FileThumbnail name={name} image={image} /></button>
        : <FileThumbnail name={name} />}
      <span className="name">{name}<span className="fh-sub">{attachment.EnteredBy}, {formatToCustomDateTime(attachment.EnteredDate.toString())}</span></span>
      <button type="button" className="btn btn-sm btn-outline-primary" onClick={download}>Download</button>
      {attachment.CanRemove && <button type="button" className="btn btn-sm btn-outline-danger" onClick={onRemove}>Remove</button>}
      {image && (
        <Modal show={isPreviewing} onClose={() => setIsPreviewing(false)} title={name} footer={<button type="button" className="btn btn-primary" onClick={download}>Download</button>}>
          <FullImage image={image} name={name} />
        </Modal>
      )}
    </li>
  );
};

const AttachmentSection: React.FC<AttachmentSectionProps> = ({ feedbackId, onChanged }) => {
  const { showToast } = useToast();
  const [attachments, setAttachments] = useState<FeedbackAttachmentDto[]>();
  const [selected, setSelected] = useState<File[]>([]);
  const [isUploading, setIsUploading] = useState(false);
  const [removing, setRemoving] = useState<FeedbackAttachmentDto>();

  const load = async () => {
    const response = await getAttachmentsAsync(feedbackId);
    handleApiResponse(response, showToast, undefined, () => setAttachments(response.Data));
  };

  useEffect(() => { load(); }, [feedbackId]);

  const reload = () => {
    load();
    onChanged();
  };

  const upload = async () => {
    setIsUploading(true);
    const response = await saveFeedbackAttachments(buildFormData({ FeedbackId: feedbackId, Attachments: selected }));
    setIsUploading(false);
    handleApiResponse(response, showToast, selected.length === 1 ? 'File attached' : `${selected.length} files attached`, () => {
      setSelected([]); // Otherwise uploading again would attach them twice.
      reload();
    });
  };

  const remove = async (attachment: FeedbackAttachmentDto) => {
    setRemoving(undefined);
    const response = await deleteAttachmentAsync(attachment.AttachmentIdentifier);
    handleApiResponse(response, showToast, 'File removed', reload);
  };

  return (
    <>
      <FilePicker files={selected} onChange={setSelected} disabled={isUploading} />
      {selected.length > 0 && (
        <div className="text-end mt-2">
          <button type="button" className="btn btn-primary btn-sm" disabled={isUploading} onClick={upload}>
            {isUploading ? 'Uploading...' : `Upload ${selected.length === 1 ? '1 file' : `${selected.length} files`}`}
          </button>
        </div>
      )}

      <h2 className="h6 mt-4">Attached files</h2>
      {attachments?.length === 0 && <p className="fh-sub m-0">Nothing is attached yet.</p>}
      <ul className="fh-files">
        {attachments?.map(attachment => <AttachmentRow key={attachment.Id} attachment={attachment} onRemove={() => setRemoving(attachment)} />)}
      </ul>

      <ConfirmDialog
        show={!!removing}
        onHide={() => setRemoving(undefined)}
        onConfirm={() => removing && remove(removing)}
        title="Remove this file?"
        message={`"${removing?.DisplayName}" will be deleted and cannot be brought back. The ticket's activity will show that it was removed.`}
        confirmText="Remove"
        variant="danger"
      />
    </>
  );
};

export default AttachmentSection;
