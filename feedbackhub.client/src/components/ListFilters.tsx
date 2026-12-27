import React, { useEffect, useId, useRef, useState } from 'react';
import { formatDate } from '../utils/DateHelper';
import { UrlFilters } from '../utils/useUrlFilters';

export interface FilterField {
  /** Name used in the page address. */
  key: string;
  label: string;
  type: 'select' | 'date' | 'toggle';
  options?: { value: string | number; label: string }[];
}

/** Search box that applies shortly after typing stops. */
const SearchBox: React.FC<{ value: string; onChange: (value: string) => void }> = ({ value, onChange }) => {
  const [text, setText] = useState(value);
  const apply = useRef(onChange);
  apply.current = onChange;

  useEffect(() => setText(value), [value]);
  useEffect(() => {
    if (text.trim() === value) return;
    const timer = setTimeout(() => apply.current(text.trim()), 350);
    return () => clearTimeout(timer);
  }, [text]);

  return <input type="search" className="form-control" aria-label="Search" placeholder="Ticket number or title" value={text} onChange={e => setText(e.target.value)} />;
};

const describe = (field: FilterField, value: string) => {
  if (field.type === 'toggle') return field.label;
  if (field.type === 'date') return `${field.label} ${formatDate(value)}`;
  return `${field.label}: ${field.options?.find(o => String(o.value) === value)?.label ?? '...'}`;
};

/** Search with the other filters behind a button. Filters in use stay visible as removable tags. */
const ListFilters: React.FC<{ filters: UrlFilters; fields: FilterField[] }> = ({ filters, fields }) => {
  const [isOpen, setIsOpen] = useState(false);
  const id = useId();
  const active = fields.filter(field => filters.text(field.key));

  const control = (field: FilterField) => {
    const fieldId = `${id}-${field.key}`;
    const value = filters.text(field.key);
    if (field.type === 'toggle') return (
      <div className="form-check mb-2" key={field.key}>
        <input className="form-check-input" type="checkbox" id={fieldId} checked={value === '1'} onChange={e => filters.update({ [field.key]: e.target.checked ? '1' : undefined })} />
        <label className="form-check-label" htmlFor={fieldId}>{field.label}</label>
      </div>
    );
    return (
      <div key={field.key}>
        <label className="form-label" htmlFor={fieldId}>{field.label}</label>
        {field.type === 'date'
          ? <input id={fieldId} type="date" className="form-control" value={value} onChange={e => filters.update({ [field.key]: e.target.value })} />
          : (
            <select id={fieldId} className="form-select" value={value} onChange={e => filters.update({ [field.key]: e.target.value })}>
              <option value="">All</option>
              {field.options?.map(option => <option key={option.value} value={option.value}>{option.label}</option>)}
            </select>
          )}
      </div>
    );
  };

  return (
    <>
      <SearchBox value={filters.text('q')} onChange={q => filters.update({ q })} />
      <button type="button" className="btn btn-outline-secondary" aria-expanded={isOpen} aria-controls={`${id}-panel`} onClick={() => setIsOpen(!isOpen)}>
        Filters{active.length > 0 && <span className="fh-count">{active.length}</span>}
      </button>
      {isOpen && <div className="fh-filter-panel" id={`${id}-panel`}>{fields.map(control)}</div>}
      {active.length > 0 && (
        <div className="fh-tags">
          {active.map(field => (
            <button type="button" key={field.key} aria-label={`Remove filter ${describe(field, filters.text(field.key))}`} onClick={() => filters.update({ [field.key]: undefined })}>
              {describe(field, filters.text(field.key))}<span aria-hidden="true">&times;</span>
            </button>
          ))}
          <button type="button" className="clear" onClick={filters.clear}>Clear all</button>
        </div>
      )}
    </>
  );
};

export default ListFilters;
