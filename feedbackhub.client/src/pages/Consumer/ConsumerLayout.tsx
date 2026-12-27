import React from 'react';
import { Link } from 'react-router-dom';
import { NavDropdown } from 'react-bootstrap';
import { faBell, faGauge, faMagnifyingGlass, faPlus } from '@fortawesome/free-solid-svg-icons';
import AppShell, { NavSection } from '../../components/AppShell';
import { useAppSwitcher } from '../../contexts/AppSwitcherContext';
import { useToast } from '../../contexts/ToastContext';
import { useUser } from '../../contexts/UserContext';
import { ApplicationDto } from '../../types/application/ApplicationDto';
import { TICKET_STATUS_ORDER, TicketStatus, TicketStatusLabels } from '../../types/feedback/TicketStatus';

const sections: NavSection[] = [
  {
    items: [
      { to: '/consumer/dashboard', label: 'Dashboard', icon: faGauge },
      { to: '/consumer/feedback/new', label: 'New Feedback', icon: faPlus },
      { to: '/consumer/search', label: 'Search', icon: faMagnifyingGlass },
    ],
  },
  {
    label: 'Feedback',
    items: TICKET_STATUS_ORDER.map(status => ({ to: `/consumer/feedbacks/${TicketStatus[status]}`, label: TicketStatusLabels[status], dotClass: `fh-dot-${status}` })),
  },
  {
    label: 'Settings',
    items: [{ to: '/consumer/notification-settings', label: 'Notifications', icon: faBell }],
  },
];

const ConsumerLayout: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const { selectedApp, setSelectedApp, apps } = useAppSwitcher();
  const { showToast } = useToast();
  const { user } = useUser();

  const switchApp = (app: ApplicationDto) => {
    if (app.Id === selectedApp?.Id) return;
    setSelectedApp(app);
    showToast(`Switched to ${app.Name}`, 'success', { autoClose: 2000 });
  };

  const topbar = (
    <>
      <strong className="fh-hide-sm">{user?.Client}</strong>
      {selectedApp && (
        <NavDropdown title={selectedApp.Name} id="appSwitcherDropdown">
          {apps.map(app => (
            <NavDropdown.Item key={app.Id} as="button" type="button" active={app.Id === selectedApp.Id} onClick={() => switchApp(app)}>{app.Name}</NavDropdown.Item>
          ))}
        </NavDropdown>
      )}
      <Link to="/consumer/feedback/new" className="btn btn-primary btn-sm ms-auto fh-hide-sm">New Feedback</Link>
    </>
  );

  return <AppShell home="/consumer/dashboard" sections={sections} topbar={topbar} profilePath="/consumer/profile">{children}</AppShell>;
};

export default ConsumerLayout;
