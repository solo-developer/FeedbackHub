import React, { useEffect, useId, useRef, useState } from 'react';

interface FilterSelectProps {
  label: string;
  value: string;
  onChange: (value: string) => void;
  options: { value: string | number; label: string }[];
}

export const FilterSelect: React.FC<FilterSelectProps> = ({ label, value, onChange, options }) => {
  const id = useId();
  return (
    <div>
      <label className="form-label" htmlFor={id}>{label}</label>
      <select id={id} className="form-select" value={value} onChange={e => onChange(e.target.value)}>
        <option value="">All</option>
        {options.map(option => <option key={option.value} value={option.value}>{option.label}</option>)}
      </select>
    </div>
  );
};

export const FilterDate: React.FC<{ label: string; value: string; onChange: (value: string) => void }> = ({ label, value, onChange }) => {
  const id = useId();
  return (
    <div>
      <label className="form-label" htmlFor={id}>{label}</label>
      <input id={id} type="date" className="form-control" value={value} onChange={e => onChange(e.target.value)} />
    </div>
  );
};

/** Lays the filters out in a row. On a phone, all but the search box open on request. */
export const FilterBar: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const [isOpen, setIsOpen] = useState(false);
  return (
    <div className={`fh-filters ${isOpen ? 'open' : ''}`}>
      <button type="button" className="btn btn-outline-secondary fh-filter-toggle" aria-expanded={isOpen} onClick={() => setIsOpen(!isOpen)}>{isOpen ? 'Hide filters' : 'Show filters'}</button>
      {children}
    </div>
  );
};

/** Search box that applies shortly after typing stops. */
export const FilterSearch: React.FC<{ value: string; onChange: (value: string) => void }> = ({ value, onChange }) => {
  const id = useId();
  const [text, setText] = useState(value);
  const apply = useRef(onChange);
  apply.current = onChange;

  useEffect(() => setText(value), [value]);
  useEffect(() => {
    if (text.trim() === value) return;
    const timer = setTimeout(() => apply.current(text.trim()), 350);
    return () => clearTimeout(timer);
  }, [text]);

  return (
    <div className="wide">
      <label className="form-label" htmlFor={id}>Search</label>
      <input id={id} type="search" className="form-control" placeholder="Ticket number or title" value={text} onChange={e => setText(e.target.value)} />
    </div>
  );
};
