import React, { useEffect, useState } from 'react';
import { Link, useLocation } from 'react-router-dom';
import GenericTable, { TableColumn } from '../../components/GenericTable';
import Stars from '../../components/Stars';
import { useToast } from '../../contexts/ToastContext';
import { getPerformanceAsync } from '../../services/ReportService';
import { PerformanceDto, PerformanceReportDto } from '../../types/report/Performance';
import { formatHours, timeAgo, formatToCustomDateTime } from '../../utils/DateHelper';
import { useTicketOptions } from '../../utils/useTicketOptions';
import { useUrlFilters } from '../../utils/useUrlFilters';

const onTimeRate = (row: PerformanceDto) => row.WithDueDateCount ? Math.round((row.OnTimeCount / row.WithDueDateCount) * 100) : undefined;
const round = (value?: number) => value === undefined ? undefined : Math.round(value * 10) / 10;
const average = (score: number) => score.toLocaleString(undefined, { maximumFractionDigits: 1 });
const none = <span className="fh-zero">–</span>;

/** How quickly tickets are answered and finished, for each client or for each application of one client. */
const PerformancePage: React.FC = () => {
  const { showToast } = useToast();
  const { pathname } = useLocation();
  const filters = useUrlFilters();
  const { clients } = useTicketOptions(['clients']);
  const [report, setReport] = useState<PerformanceReportDto>();
  const [isLoading, setIsLoading] = useState(true);

  const clientId = filters.number('client');
  const from = filters.text('from');
  const to = filters.text('to');

  useEffect(() => {
    let isCurrent = true;
    setIsLoading(true);
    getPerformanceAsync({ FromDate: from || undefined, ToDate: to || undefined, ClientId: clientId }).then(response => {
      if (!isCurrent) return;
      setIsLoading(false);
      if (response.Success) setReport(response.Data);
      else showToast(response.Message, response.ResponseType);
    });
    return () => { isCurrent = false; };
  }, [clientId, from, to]);

  const total = report?.Total;
  const tiles = [
    { label: 'First reply', value: total?.FirstReplyHours !== undefined && formatHours(total.FirstReplyHours), basis: `${total?.RaisedCount ?? 0} raised` },
    { label: 'Time to resolve', value: total?.ResolveHours !== undefined && formatHours(total.ResolveHours), basis: `${total?.FinishedCount ?? 0} finished` },
    { label: 'Finished by the due date', value: !!total?.WithDueDateCount && `${onTimeRate(total)}%`, basis: `${total?.OnTimeCount ?? 0} of ${total?.WithDueDateCount ?? 0}` },
    { label: 'Satisfaction', value: total?.SatisfactionScore !== undefined && `${average(total.SatisfactionScore)} of 5`, basis: `${total?.RatedCount ?? 0} rated` },
  ];
  const dates = `from=${report?.FromDate}&to=${report?.ToDate}`;
  const raisedLink = (row: PerformanceDto) => `/admin/feedbacks?client=${clientId ? `${clientId}&application=${row.Id}` : row.Id}&${dates}`;
  const clientLink = (row: PerformanceDto) => {
    const params = new URLSearchParams({ client: String(row.Id) });
    if (from) params.set('from', from);
    if (to) params.set('to', to);
    return `${pathname}?${params}`;
  };

  const columns: TableColumn<PerformanceDto>[] = [
    {
      id: 'Name',
      header: clientId ? 'Application' : 'Client',
      accessorKey: 'Name',
      enableSorting: true,
      cell: ({ row: { original } }) => (
        <>
          {clientId ? <strong className="fw-semibold d-block">{original.Name}</strong> : <Link to={clientLink(original)} className="fh-ticket-title">{original.Name}</Link>}
          <span className="fh-sub">{original.Code}</span>
        </>
      ),
    },
    {
      id: 'Raised', header: 'Raised', accessorFn: row => row.RaisedCount, exportValue: row => row.RaisedCount, enableSorting: true,
      cell: ({ row: { original } }) => original.RaisedCount ? <Link className="fh-number" to={raisedLink(original)}>{original.RaisedCount}</Link> : <span className="fh-zero">0</span>,
    },
    {
      id: 'FirstReply', header: 'First reply', exportHeader: 'First reply (hours)', accessorFn: row => row.FirstReplyHours, exportValue: row => round(row.FirstReplyHours), enableSorting: true,
      cell: ({ row: { original } }) => original.FirstReplyHours === undefined ? none : <span className="text-nowrap">{formatHours(original.FirstReplyHours)}</span>,
    },
    {
      id: 'Unanswered', header: 'No reply yet', accessorFn: row => row.UnansweredCount, exportValue: row => row.UnansweredCount, enableSorting: true,
      cell: ({ row: { original } }) => original.UnansweredCount ? <span className="fh-number attention">{original.UnansweredCount}</span> : <span className="fh-zero">0</span>,
    },
    {
      id: 'Finished', header: 'Finished', accessorFn: row => row.FinishedCount, exportValue: row => row.FinishedCount, enableSorting: true,
      cell: ({ row: { original } }) => <span className={original.FinishedCount ? 'fh-number' : 'fh-zero'}>{original.FinishedCount}</span>,
    },
    {
      id: 'Resolve', header: 'Time to resolve', exportHeader: 'Time to resolve (hours)', accessorFn: row => row.ResolveHours, exportValue: row => round(row.ResolveHours), enableSorting: true,
      cell: ({ row: { original } }) => original.ResolveHours === undefined ? none : <span className="text-nowrap">{formatHours(original.ResolveHours)}</span>,
    },
    {
      id: 'OnTime', header: 'By due date', exportHeader: 'By due date (%)', accessorFn: onTimeRate, exportValue: onTimeRate, enableSorting: true,
      cell: ({ row: { original } }) => original.WithDueDateCount
        ? <span className="text-nowrap"><strong className="fh-number">{onTimeRate(original)}%</strong> <span className="fh-sub">{original.OnTimeCount} of {original.WithDueDateCount}</span></span>
        : none,
    },
    {
      id: 'Satisfaction', header: 'Satisfaction', exportHeader: 'Satisfaction (1 to 5)', accessorFn: row => row.SatisfactionScore, exportValue: row => round(row.SatisfactionScore), enableSorting: true,
      cell: ({ row: { original } }) => original.SatisfactionScore === undefined ? none
        : <span className="text-nowrap"><strong className="fh-number">{average(original.SatisfactionScore)}</strong> <span className="fh-sub">from {original.RatedCount}</span></span>,
    },
  ];

  const clientName = clients.find(client => client.value === clientId)?.label;

  return (
    <>
      {clientId && <Link className="fh-back" to={`${pathname}?${new URLSearchParams({ ...(from && { from }), ...(to && { to }) })}`}>&larr; All clients</Link>}
      <div className="fh-page-head">
        <h1>{clientId && clientName ? `Performance for ${clientName}` : 'Performance'}</h1>
        <div className="d-flex flex-wrap align-items-end gap-2">
          <div>
            <label className="form-label" htmlFor="client">Client</label>
            <select id="client" className="form-select" value={clientId ?? ''} onChange={e => filters.update({ client: e.target.value })}>
              <option value="">All clients</option>
              {clients.map(client => <option key={client.value} value={client.value}>{client.label}</option>)}
            </select>
          </div>
          <div>
            <label className="form-label" htmlFor="from">From</label>
            <input id="from" type="date" className="form-control" value={from || report?.FromDate || ''} max={to || report?.ToDate} onChange={e => filters.update({ from: e.target.value })} />
          </div>
          <div>
            <label className="form-label" htmlFor="to">To</label>
            <input id="to" type="date" className="form-control" value={to || report?.ToDate || ''} min={from || report?.FromDate} onChange={e => filters.update({ to: e.target.value })} />
          </div>
        </div>
      </div>

      <div className={`d-grid gap-3 ${isLoading ? 'fh-loading' : ''}`} aria-busy={isLoading}>
        <div className="fh-tiles">
          {tiles.map(tile => (
            <div key={tile.label} className="fh-tile">
              <span>{tile.label}</span>
              <strong>{tile.value || '–'}</strong>
              <span className="fh-sub">{tile.basis}</span>
            </div>
          ))}
        </div>

        <section className="card">
          <div className="card-body">
            <GenericTable
              columns={columns}
              data={report?.Rows ?? []}
              isLoading={isLoading}
              getRowId={row => row.Id}
              enablePagination
              exportProps={{ enableExporting: true, fileName: `Performance ${report?.FromDate} to ${report?.ToDate}.xlsx` }}
            />
          </div>
        </section>

        {!!report?.LatestRatings.length && (
          <section className="card">
            <div className="card-body">
              <h2 className="h6">Latest ratings</h2>
              <ul className="fh-ratings">
                {report.LatestRatings.map(rating => (
                  <li key={rating.Id}>
                    <Stars score={rating.Score} />
                    <div>
                      <Link to={`/feedback/${rating.Id}`} className="fh-ticket-title">{rating.Title}</Link>
                      <span className="fh-sub">#{rating.TicketId}, {rating.Client}, {rating.Application}, <span title={formatToCustomDateTime(rating.RatedAt)}>{timeAgo(rating.RatedAt)}</span></span>
                      {rating.Comment && <div className="fh-comment">{rating.Comment}</div>}
                    </div>
                  </li>
                ))}
              </ul>
            </div>
          </section>
        )}

        <details className="fh-sub">
          <summary>How these figures are counted</summary>
          <ul className="mt-2 mb-0">
            <li>Times are medians: half of the tickets were quicker, half were slower. Nights and weekends count.</li>
            <li><strong>First reply</strong> is for tickets raised in the period. It ends when the team first writes to the client, in a comment or with a change of status. Internal notes don't count, and neither do tickets the team entered for a client.</li>
            <li><strong>Time to resolve</strong> is for tickets finished in the period, without the time spent waiting for the client. A reopened ticket counts until it was finished for the last time. Declined tickets are left out.</li>
            <li><strong>By due date</strong> also counts tickets that became overdue in the period and are still open, as late.</li>
            <li><strong>Satisfaction</strong> is the average of the ratings clients gave in the period, when they confirmed that a ticket was resolved.</li>
          </ul>
        </details>
      </div>
    </>
  );
};

export default PerformancePage;
