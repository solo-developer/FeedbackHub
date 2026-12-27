import React, { useEffect, useId, useLayoutEffect, useRef, useState } from 'react';
import { applySuggestion, QueryField, suggest, Suggestion } from '../utils/ticketQuery';

interface TicketSearchBoxProps {
  value: string;
  fields: QueryField[];
  /** Explains why the search could not be run. */
  error?: string;
  onSearch: (query: string) => void;
}

/** Search box that suggests filters and their values while typing. The search runs on Enter. */
const TicketSearchBox: React.FC<TicketSearchBoxProps> = ({ value, fields, error, onSearch }) => {
  const id = useId();
  const input = useRef<HTMLInputElement>(null);
  const nextCaret = useRef<number | null>(null);
  const [text, setText] = useState(value);
  const [caret, setCaret] = useState(value.length);
  const [isOpen, setIsOpen] = useState(false);
  const [active, setActive] = useState(-1);

  const suggestions = suggest(text, caret, fields);
  const items = isOpen ? suggestions.items : [];

  useEffect(() => setText(value), [value]);
  useLayoutEffect(() => {
    if (nextCaret.current === null) return;
    input.current?.setSelectionRange(nextCaret.current, nextCaret.current);
    nextCaret.current = null;
  });
  useEffect(() => {
    if (active >= 0) document.getElementById(`${id}-${active}`)?.scrollIntoView({ block: 'nearest' });
  }, [active, id]);

  const open = () => { setIsOpen(true); setActive(-1); };

  const pick = (item: Suggestion) => {
    const next = applySuggestion(text, suggestions, item);
    setText(next.text);
    setCaret(next.caret);
    nextCaret.current = next.caret;
    setActive(-1);
    setIsOpen(item.isField); // A filter still needs its value.
  };

  const search = (e: React.FormEvent) => {
    e.preventDefault();
    setIsOpen(false);
    onSearch(text.trim());
  };

  const handleKeyDown = (e: React.KeyboardEvent) => {
    if (e.key === 'ArrowDown' || e.key === 'ArrowUp') {
      e.preventDefault();
      if (!isOpen) return open();
      const step = e.key === 'ArrowDown' ? 1 : -1;
      // One position before the first item means "none", so Enter searches.
      setActive(current => ((current + 1 + step + items.length + 1) % (items.length + 1)) - 1);
    } else if (e.key === 'Enter' && items[active]) {
      e.preventDefault();
      pick(items[active]);
    } else if (e.key === 'Escape' && isOpen) {
      e.preventDefault();
      setIsOpen(false);
    }
  };

  return (
    <form className="fh-query" role="search" onSubmit={search}>
      <div>
        <input
          ref={input}
          type="text"
          className={`form-control ${error ? 'is-invalid' : ''}`}
          role="combobox"
          aria-label="Search tickets"
          aria-autocomplete="list"
          aria-expanded={items.length > 0}
          aria-controls={`${id}-list`}
          aria-activedescendant={items[active] ? `${id}-${active}` : undefined}
          aria-invalid={!!error}
          aria-describedby={error ? `${id}-error` : undefined}
          autoComplete="off"
          spellCheck={false}
          maxLength={500}
          placeholder="Filter, title or ticket number"
          value={text}
          onChange={e => { setText(e.target.value); setCaret(e.target.selectionStart ?? e.target.value.length); open(); }}
          onSelect={e => setCaret(e.currentTarget.selectionStart ?? 0)}
          onClick={open}
          onBlur={() => setIsOpen(false)}
          onKeyDown={handleKeyDown}
        />
        <ul className="fh-suggestions" id={`${id}-list`} role="listbox" aria-label="Suggestions" hidden={items.length === 0}>
          {items.map((item, index) => (
            <li
              key={item.insert}
              id={`${id}-${index}`}
              role="option"
              aria-selected={index === active}
              onMouseDown={e => e.preventDefault() /* Keeps the caret in the box. */}
              onClick={() => pick(item)}
            >
              {item.label}{item.insert !== item.label && <code>{item.insert}</code>}
            </li>
          ))}
        </ul>
      </div>
      <button type="submit" className="btn btn-primary">Search</button>
      {error && <p className="fh-query-error" id={`${id}-error`} role="alert">{error}</p>}
    </form>
  );
};

export default TicketSearchBox;
