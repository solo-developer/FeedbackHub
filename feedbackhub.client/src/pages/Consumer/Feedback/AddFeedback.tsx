import React, { useCallback } from 'react';
import PagePanel from '../../../components/PagePanel';
import TicketForm from '../../../components/TicketForm';
import { useAppSwitcher } from '../../../contexts/AppSwitcherContext';
import { getSimilarTicketsAsync, saveNewFeedbackAsync } from '../../../services/FeedbackService';
import { buildFormData } from '../../../utils/FormDataHelper';

const AddFeedbackPage: React.FC = () => {
  const { selectedApp } = useAppSwitcher();
  // Looks again when another application is selected, as the request is about the selected one.
  // eslint-disable-next-line react-hooks/exhaustive-deps
  const findSimilar = useCallback((title: string) => getSimilarTicketsAsync(title), [selectedApp?.Id]);

  return (
    <PagePanel title="New Feedback">
      <TicketForm onSave={ticket => saveNewFeedbackAsync(buildFormData({ ...ticket }))} findSimilar={findSimilar} />
    </PagePanel>
  );
};

export default AddFeedbackPage;
