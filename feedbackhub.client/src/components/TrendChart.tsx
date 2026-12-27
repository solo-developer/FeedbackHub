import React from 'react';
import { Area, AreaChart, CartesianGrid, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts';
import { FeedbackTrendDto } from '../types/feedback/FeedbackSummary';

const SERIES = [
  { key: 'Raised', color: '#2370cd' },
  { key: 'Resolved', color: '#d97706' },
] as const;

const dayFormat = new Intl.DateTimeFormat(undefined, { month: 'short', day: 'numeric' });
const dayLabel = (date: string) => dayFormat.format(new Date(`${date}T00:00`));

/** Adds the days up into weeks once there are too many to read. */
const toPoints = (trend: FeedbackTrendDto[]) => {
  const size = trend.length > 45 ? 7 : 1;
  const points = [];
  for (let end = trend.length; end > 0; end -= size) {
    const days = trend.slice(Math.max(0, end - size), end);
    points.unshift({
      label: size === 1 ? dayLabel(days[0].Date) : `${dayLabel(days[0].Date)} – ${dayLabel(days[days.length - 1].Date)}`,
      Raised: days.reduce((sum, day) => sum + day.Raised, 0),
      Resolved: days.reduce((sum, day) => sum + day.Resolved, 0),
    });
  }
  return points;
};

const ChartTooltip = ({ active, payload, label }: any) => active && payload?.length ? (
  <div className="fh-tooltip">
    <strong>{label}</strong>
    {SERIES.map(series => (
      <div key={series.key} className="fh-legend"><span><i style={{ background: series.color }} />{series.key}: {payload[0].payload[series.key]}</span></div>
    ))}
  </div>
) : null;

const TrendChart: React.FC<{ trend: FeedbackTrendDto[] }> = ({ trend }) => {
  const points = toPoints(trend);

  return (
    <>
      <div className="d-flex flex-wrap justify-content-between gap-2 mb-3">
        <h2>Raised and resolved</h2>
        <div className="fh-legend">{SERIES.map(series => <span key={series.key}><i style={{ background: series.color }} />{series.key}</span>)}</div>
      </div>
      <div aria-hidden="true">
        <ResponsiveContainer width="100%" height={260}>
          <AreaChart data={points} margin={{ top: 8, right: 8, bottom: 0, left: -18 }} accessibilityLayer={false}>
            <CartesianGrid vertical={false} stroke="#e7e4de" />
            <XAxis dataKey="label" tickLine={false} axisLine={{ stroke: '#d3cfc7' }} tick={{ fill: '#5d6875', fontSize: 12 }} tickFormatter={label => label.split(' – ')[0]} minTickGap={32} />
            <YAxis allowDecimals={false} tickLine={false} axisLine={false} tick={{ fill: '#5d6875', fontSize: 12 }} />
            <Tooltip content={<ChartTooltip />} cursor={{ stroke: '#d3cfc7' }} />
            {SERIES.map(series => (
              <Area key={series.key} type="linear" dataKey={series.key} stroke={series.color} strokeWidth={2} fill={series.color} fillOpacity={0.09}
                dot={points.length === 1 ? { r: 4, fillOpacity: 1 } : false} activeDot={{ r: 4, stroke: '#fff', strokeWidth: 2 }} isAnimationActive={false} />
            ))}
          </AreaChart>
        </ResponsiveContainer>
      </div>
      <details className="mt-2 fh-sub">
        <summary>Show as table</summary>
        <table className="table mt-2">
          <thead><tr><th>Period</th><th>Raised</th><th>Resolved</th></tr></thead>
          <tbody>{points.map(point => <tr key={point.label}><td>{point.label}</td><td>{point.Raised}</td><td>{point.Resolved}</td></tr>)}</tbody>
        </table>
      </details>
    </>
  );
};

export default TrendChart;
