import React from 'react';
import NeedsAttention from '../../components/NeedsAttention';
import DashboardSummary from '../Shared/DashboardSummary';
import { useAppSwitcher } from '../../contexts/AppSwitcherContext';
import { TicketStatus } from '../../types/feedback/TicketStatus';

const LandingPage: React.FC = () => {
  const { selectedApp } = useAppSwitcher();
  return <DashboardSummary attention={<NeedsAttention />} ready={!!selectedApp} reloadKey={selectedApp?.Id} statusLink={status => `/consumer/feedbacks/${TicketStatus[status]}`} />;
};

export default LandingPage;
