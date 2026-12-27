import React from 'react';
import PagePanel from '../../../components/PagePanel';
import TicketForm from '../../../components/TicketForm';
import { saveNewFeedbackAsync } from '../../../services/FeedbackService';
import { buildFormData } from '../../../utils/FormDataHelper';

const AddFeedbackPage: React.FC = () => (
  <PagePanel title="New Feedback">
    <TicketForm onSave={ticket => saveNewFeedbackAsync(buildFormData({ ...ticket }))} />
  </PagePanel>
);

export default AddFeedbackPage;
