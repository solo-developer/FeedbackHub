/**
 * Converts an ISO date string to 'yyyy-MM-dd hh:mm AM/PM' format.
 * @param input - ISO date string (e.g., '2025-05-03T00:41:41.5841312')
 * @returns formatted string
 */
export function formatToCustomDateTime(input: string): string {
    const date = new Date(input);
    if (isNaN(date.getTime())) {
      return ''; // handle invalid date
    }
  
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
  
    let hours = date.getHours();
    const minutes = String(date.getMinutes()).padStart(2, '0');
    const ampm = hours >= 12 ? 'PM' : 'AM';
    hours = hours % 12 || 12;
    const hourStr = String(hours).padStart(2, '0');
  
    return `${year}-${month}-${day} ${hourStr}:${minutes} ${ampm}`;
  }
  
const dateFormat = new Intl.DateTimeFormat(undefined, { year: 'numeric', month: 'short', day: 'numeric' });

/** Formats a date, or the date part of a timestamp, such as "Dec 24, 2026". A date on its own is read as local, not UTC. */
export function formatDate(input: string): string {
  const date = new Date(/^\d{4}-\d{2}-\d{2}$/.test(input) ? `${input}T00:00` : input);
  return isNaN(date.getTime()) ? '' : dateFormat.format(date);
}

/** Formats a length of time, such as "25 min", "5.5 hours" or "3.2 days". */
export function formatHours(hours: number): string {
  if (hours < 1) return `${Math.max(1, Math.round(hours * 60))} min`;
  const [value, unit] = hours < 48 ? [hours, 'hour'] : [hours / 24, 'day'];
  const rounded = Math.round(value * 10) / 10;
  return `${rounded.toLocaleString()} ${unit}${rounded === 1 ? '' : 's'}`;
}

/** Formats how long ago a timestamp was, such as "3 days ago". */
export function timeAgo(input: string): string {
  const seconds = (new Date(input).getTime() - Date.now()) / 1000;
  const units: [Intl.RelativeTimeFormatUnit, number][] = [['year', 31536000], ['month', 2592000], ['day', 86400], ['hour', 3600], ['minute', 60]];
  const [unit, size] = units.find(([, unitSize]) => Math.abs(seconds) >= unitSize) ?? ['minute', 60];
  const count = Math.trunc(seconds / size);
  return count === 0 ? 'just now' : new Intl.RelativeTimeFormat(undefined, { numeric: 'auto' }).format(count, unit);
}
