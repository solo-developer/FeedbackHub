import React from 'react';
import DashboardSummary from '../Shared/DashboardSummary';

const LandingPage: React.FC = () => (
  <DashboardSummary statusLink={status => `/admin/feedbacks?status=${status}`} typeLink={type => `/admin/feedbacks?type=${type}`} />
);

export default LandingPage;
