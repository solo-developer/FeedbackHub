import React, { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { filterLabels, FilterOption } from '../../types/feedback/DateFilterRange';
import { FeedbackSummaryDto } from '../../types/feedback/FeedbackSummary';
import { TICKET_STATUS_ORDER, TicketStatus } from '../../types/feedback/TicketStatus';
import { useStatusLabels } from '../../utils/useStatusLabels';
import { getSummaryAsync } from '../../services/FeedbackService';
import TrendChart from '../../components/TrendChart';
import InlineLoader from '../../components/InlineLoader';

interface DashboardSummaryProps {
  title?: string;
  /** Limits the figures to one client. */
  clientId?: number;
  /** Shown beside the title. */
  action?: React.ReactNode;
  /** Shown first, even when the figures cannot be loaded. */
  attention?: React.ReactNode;
  /** Shown between the status cards and the charts. */
  children?: React.ReactNode;
  /** Address of the ticket list for a status. */
  statusLink: (status: TicketStatus) => string;
  /** Address of the ticket list for a feedback type, if there is one list for all statuses. */
  typeLink?: (typeId: number) => string;
  /** Changing this reloads the figures. */
  reloadKey?: unknown;
  /** Waits to load until this is true. */
  ready?: boolean;
}

const tickets = (count: number) => `${count} ${count === 1 ? 'ticket' : 'tickets'}`;

/** Dashboard shared by admins and clients; the server decides which tickets are counted. */
const DashboardSummary: React.FC<DashboardSummaryProps> = ({ title = 'Dashboard', clientId, action, attention, children, statusLink, typeLink, reloadKey, ready = true }) => {
  const [range, setRange] = useState<FilterOption>('last30');
  const [summary, setSummary] = useState<FeedbackSummaryDto>();
  const [hasFailed, setHasFailed] = useState(false);
  const [attempt, setAttempt] = useState(0);
  const statusLabels = useStatusLabels();

  useEffect(() => {
    if (!ready) return;
    let isCurrent = true;
    setHasFailed(false);
    getSummaryAsync(range, clientId).then(response => {
      if (!isCurrent) return;
      if (response.Success) setSummary(response.Data);
      else setHasFailed(true);
    });
    return () => { isCurrent = false; };
  }, [range, clientId, reloadKey, ready, attempt]);

  const ofClient = clientId ? `&client=${clientId}` : '';
  const withDates = (address: string) => `${address}${address.includes('?') ? '&' : '?'}from=${summary?.FromDate}&to=${summary?.ToDate}`;
  const count = (status: TicketStatus) => summary?.Statuses.find(s => s.Status === status)?.Count ?? 0;
  const mostOfAType = Math.max(1, ...(summary?.Types.map(t => t.Count) ?? []));

  return (
    <>
      <div className="fh-page-head"><h1>{title}</h1>{action}</div>
      {attention}

      {hasFailed ? (
        <div className="card"><div className="fh-empty">
          <p>The dashboard couldn't be loaded.</p>
          <button type="button" className="btn btn-primary" onClick={() => setAttempt(attempt + 1)}>Try again</button>
        </div></div>
      ) : !summary ? <InlineLoader /> : (
        <div className="d-grid gap-3">
          {summary.UnassignedCount != null && summary.OverdueCount != null && (
            <div className="fh-attention">
              <Link to={`/admin/feedbacks?overdue=1${ofClient}`} className={summary.OverdueCount ? '' : 'clear'}>{summary.OverdueCount ? `${tickets(summary.OverdueCount)} overdue` : 'Nothing overdue'}</Link>
              {!!summary.DueSoonCount && <Link to={`/admin/feedbacks?dueSoon=1${ofClient}`}>{tickets(summary.DueSoonCount)} due today or tomorrow</Link>}
              <Link to={`/admin/feedbacks?status=1&assignee=none${ofClient}`} className={summary.UnassignedCount ? '' : 'clear'}>{summary.UnassignedCount ? `${tickets(summary.UnassignedCount)} open without an assignee` : 'Every open ticket has an assignee'}</Link>
            </div>
          )}

          <div className="fh-tiles">
            {TICKET_STATUS_ORDER.map(status => (
              <Link key={status} to={statusLink(status)} className="fh-tile">
                <span><i className={`fh-dot fh-dot-${status}`} />{statusLabels[status]}</span>
                <strong>{count(status)}</strong>
              </Link>
            ))}
          </div>

          {children}

          <div className="fh-period">
            <h2>Activity</h2>
            <select className="form-select w-auto" aria-label="Period" value={range} onChange={e => setRange(e.target.value as FilterOption)}>
              {Object.entries(filterLabels).map(([key, label]) => <option key={key} value={key}>{label}</option>)}
            </select>
          </div>
          <div className="fh-charts">
            <section className="card"><div className="card-body"><TrendChart trend={summary.Trend} /></div></section>
            <section className="card">
              <div className="card-body">
                <h2 className="mb-3">Raised by type</h2>
                {summary.Types.length === 0 && <p className="fh-sub">No tickets were raised in this period.</p>}
                {summary.Types.map(type => {
                  const row = <><span>{type.Type}</span><strong>{type.Count}</strong><i><b style={{ width: `${(type.Count / mostOfAType) * 100}%` }} /></i></>;
                  return typeLink
                    ? <Link key={type.FeedbackTypeId} to={withDates(typeLink(type.FeedbackTypeId))} className="fh-meter">{row}</Link>
                    : <div key={type.FeedbackTypeId} className="fh-meter">{row}</div>;
                })}
              </div>
            </section>
          </div>
        </div>
      )}
    </>
  );
};

export default DashboardSummary;
