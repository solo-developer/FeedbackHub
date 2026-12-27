import React from 'react';
import { useAppSwitcher } from '../../../contexts/AppSwitcherContext';
import TicketSearchPage from '../../Shared/Feedback/TicketSearch';

const ClientTicketSearchPage: React.FC = () => {
  const { selectedApp } = useAppSwitcher();
  return <TicketSearchPage applicationId={selectedApp?.Id} />;
};

export default ClientTicketSearchPage;
