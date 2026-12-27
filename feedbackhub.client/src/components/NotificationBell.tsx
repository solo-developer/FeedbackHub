import React, { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { Dropdown } from 'react-bootstrap';
import { FontAwesomeIcon } from '@fortawesome/react-fontawesome';
import { faBell } from '@fortawesome/free-solid-svg-icons';
import { getNotificationsAsync, markNotificationsReadAsync, NOTIFICATIONS_READ } from '../services/NotificationService';
import { NotificationListDto } from '../types/notification/NotificationDto';
import { timeAgo } from '../utils/DateHelper';

const CHECK_EVERY = 60_000;

/** News about tickets. Opening a ticket marks its notifications as read. */
const NotificationBell: React.FC = () => {
  const [list, setList] = useState<NotificationListDto>({ UnreadCount: 0, Items: [] });

  const load = async () => {
    const response = await getNotificationsAsync();
    if (response.Success) setList(response.Data); // Otherwise keep what is shown and try again later.
  };

  useEffect(() => {
    const loadIfVisible = () => { if (!document.hidden) load(); };
    load();
    const timer = setInterval(loadIfVisible, CHECK_EVERY);
    document.addEventListener('visibilitychange', loadIfVisible);
    window.addEventListener(NOTIFICATIONS_READ, load);
    return () => {
      clearInterval(timer);
      document.removeEventListener('visibilitychange', loadIfVisible);
      window.removeEventListener(NOTIFICATIONS_READ, load);
    };
  }, []);

  const { UnreadCount: unread, Items: items } = list;
  return (
    <Dropdown className="nav-item ms-auto" align="end" onToggle={isOpen => { if (isOpen) load(); }}>
      <Dropdown.Toggle as="button" type="button" className="fh-bell" id="notifications" aria-label={unread ? `Notifications, ${unread} unread` : 'Notifications'}>
        <FontAwesomeIcon icon={faBell} />
        {unread > 0 && <span className="fh-bell-count">{unread > 99 ? '99+' : unread}</span>}
      </Dropdown.Toggle>
      <Dropdown.Menu className="fh-notifications">
        <div className="head">
          <strong>Notifications</strong>
          {unread > 0 && <button type="button" className="btn btn-link btn-sm p-0" onClick={() => markNotificationsReadAsync()}>Mark all as read</button>}
        </div>
        {items.length === 0 && <p className="fh-sub m-0 p-3">Nothing yet. News about your tickets will show up here.</p>}
        {items.map(item => (
          <Dropdown.Item key={item.Id} as={Link} to={`/feedback/${item.FeedbackId}`} className={item.IsRead ? '' : 'unread'}>
            <span className="message">{item.Message}{!item.IsRead && <span className="visually-hidden"> (unread)</span>}</span>
            <span className="ticket">#{item.TicketId} {item.Title}</span>
            <span className="fh-sub">{timeAgo(item.CreatedAt)}</span>
          </Dropdown.Item>
        ))}
      </Dropdown.Menu>
    </Dropdown>
  );
};

export default NotificationBell;
