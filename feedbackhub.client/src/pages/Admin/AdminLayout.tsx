import React from 'react';
import {
  faBuilding, faChartColumn, faClock, faCubes, faEnvelope, faGauge, faInbox, faMagnifyingGlass, faPauseCircle, faPlus, faStopwatch, faTableColumns, faTags, faUserCheck, faUserPlus, faUsers, faUserShield,
} from '@fortawesome/free-solid-svg-icons';
import AppShell, { NavSection } from '../../components/AppShell';

const sections: NavSection[] = [
  {
    items: [
      { to: '/admin/dashboard', label: 'Dashboard', icon: faGauge },
      { to: '/admin/new-ticket', label: 'New Ticket', icon: faPlus },
      { to: '/admin/client-overview', label: 'Client Overview', icon: faChartColumn },
      { to: '/admin/performance', label: 'Performance', icon: faStopwatch },
      { to: '/admin/my-tickets', label: 'My Tickets', icon: faUserCheck },
      { to: '/admin/feedbacks', label: 'All Feedback', icon: faInbox },
      { to: '/admin/search', label: 'Search', icon: faMagnifyingGlass },
      { to: '/admin/board', label: 'Board', icon: faTableColumns },
      { to: '/admin/backlog', label: 'Backlog', icon: faPauseCircle },
    ],
  },
  {
    label: 'People',
    items: [
      { to: '/admin/registration-requests', label: 'Registration Requests', icon: faUserPlus },
      { to: '/admin/client-users', label: 'Client Users', icon: faUsers },
      { to: '/admin/admin-users', label: 'Admin Users', icon: faUserShield },
    ],
  },
  {
    label: 'Setup',
    items: [
      { to: '/admin/clients', label: 'Client Organizations', icon: faBuilding },
      { to: '/admin/applications', label: 'Applications', icon: faCubes },
      { to: '/admin/feedback-type', label: 'Feedback Types', icon: faTags },
      { to: '/admin/response-targets', label: 'Response Targets', icon: faClock },
      { to: '/admin/email-configuration', label: 'Email Configuration', icon: faEnvelope },
    ],
  },
];

const AdminLayout: React.FC<{ children: React.ReactNode }> = ({ children }) => (
  <AppShell home="/admin/dashboard" sections={sections}>{children}</AppShell>
);

export default AdminLayout;
