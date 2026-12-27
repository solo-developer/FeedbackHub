import React, { useEffect, useState } from 'react';
import { Link, NavLink, useLocation, useNavigate } from 'react-router-dom';
import { NavDropdown } from 'react-bootstrap';
import { FontAwesomeIcon } from '@fortawesome/react-fontawesome';
import { faBars } from '@fortawesome/free-solid-svg-icons';
import { IconDefinition } from '@fortawesome/free-solid-svg-icons';
import { handleLogout } from '../services/AuthService';
import { useUser } from '../contexts/UserContext';
import { BrandMark } from './Brand';
import Avatar from './Avatar';
import NotificationBell from './NotificationBell';

export interface NavSection {
  label?: string;
  items: { to: string; label: string; icon?: IconDefinition; dotClass?: string }[];
}

interface AppShellProps {
  home: string;
  sections: NavSection[];
  /** Shown on the left of the top bar. */
  topbar?: React.ReactNode;
  profilePath?: string;
  children: React.ReactNode;
}

/** Sidebar, top bar and content area shared by the admin and client layouts. */
const AppShell: React.FC<AppShellProps> = ({ home, sections, topbar, profilePath, children }) => {
  const { user } = useUser();
  const navigate = useNavigate();
  const { pathname } = useLocation();
  const [menuOpen, setMenuOpen] = useState(false);

  useEffect(() => setMenuOpen(false), [pathname]);
  useEffect(() => {
    if (!menuOpen) return;
    const closeOnEscape = (e: KeyboardEvent) => { if (e.key === 'Escape') setMenuOpen(false); };
    document.addEventListener('keydown', closeOnEscape);
    return () => document.removeEventListener('keydown', closeOnEscape);
  }, [menuOpen]);

  return (
    <div className="fh-shell">
      <aside className={`fh-sidebar ${menuOpen ? 'open' : ''}`} id="sidebar">
        <Link to={home} className="fh-brand"><BrandMark /> FeedbackHub</Link>
        <nav aria-label="Main">
          {sections.map((section, index) => (
            <React.Fragment key={index}>
              {section.label && <div className="fh-nav-label">{section.label}</div>}
              <ul className="fh-nav">
                {section.items.map(item => (
                  <li key={item.to}>
                    <NavLink to={item.to}>
                      {item.icon ? <FontAwesomeIcon icon={item.icon} /> : <span className={`fh-dot ${item.dotClass}`} />}
                      {item.label}
                    </NavLink>
                  </li>
                ))}
              </ul>
            </React.Fragment>
          ))}
        </nav>
      </aside>
      {menuOpen && <button type="button" className="fh-backdrop" aria-label="Close menu" onClick={() => setMenuOpen(false)} />}

      <div className="fh-main">
        <header className="fh-topbar">
          <button type="button" className="btn btn-outline-secondary fh-menu-button" aria-label="Open menu" aria-controls="sidebar" aria-expanded={menuOpen} onClick={() => setMenuOpen(true)}>
            <FontAwesomeIcon icon={faBars} />
          </button>
          {topbar}
          <NotificationBell />
          <NavDropdown
            align="end"
            id="profileDropdown"
            title={<><Avatar name={user?.Fullname} image={user?.AvatarBase64} /><span className="fh-hide-sm">{user?.Fullname}</span></>}
          >
            {profilePath && <NavDropdown.Item as={Link} to={profilePath}>Profile</NavDropdown.Item>}
            <NavDropdown.Item as={Link} to="/profile/change-password">Change password</NavDropdown.Item>
            <NavDropdown.Divider />
            <NavDropdown.Item as="button" type="button" onClick={() => handleLogout(navigate)}>Log out</NavDropdown.Item>
          </NavDropdown>
        </header>
        <main className="fh-content">{children}</main>
      </div>
    </div>
  );
};

export default AppShell;
