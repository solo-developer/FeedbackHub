/** Typing help for the ticket search. The search itself is read by the server, in TicketQuery.cs. */
export interface QueryField {
  key: string;
  label: string;
  values: { value: string; label: string }[];
}

export interface Suggestion {
  insert: string;
  label: string;
  isField: boolean;
}

/** The part of the text that a suggestion replaces, and what is suggested for it. */
export interface Suggestions {
  from: number;
  to: number;
  items: Suggestion[];
}

const quote = (value: string) => (/[\s,()"]/.test(value) ? `"${value.replace(/"/g, '""')}"` : value);
const plain = (value: string) => value.replace(/"/g, '').trim().toLowerCase();

/** Position after the last separator that is not inside quotes, or 0. */
const afterLast = (text: string, separator: RegExp) => {
  let position = 0;
  let inQuotes = false;
  for (let index = 0; index < text.length; index++) {
    if (text[index] === '"') inQuotes = !inQuotes;
    else if (!inQuotes && separator.test(text[index])) position = index + 1;
  }
  return position;
};

const endOfWord = (text: string, start: number, caret: number) => {
  let inQuotes = text.slice(start, caret).split('"').length % 2 === 0;
  if (inQuotes && !text.includes('"', caret)) return caret; // Still being typed.
  let end = caret;
  while (end < text.length && (inQuotes || !/[\s(),]/.test(text[end]))) {
    if (text[end] === '"') inQuotes = !inQuotes;
    end++;
  }
  return end;
};

export const suggest = (text: string, caret: number, fields: QueryField[]): Suggestions => {
  let from = afterLast(text.slice(0, caret), /[\s()]/);
  if (text[from] === '-' && from < caret) from++;
  const to = endOfWord(text, from, caret);
  const word = text.slice(from, caret);

  const colon = word.indexOf(':');
  if (colon === -1) {
    const typed = word.toLowerCase();
    const rest = text.slice(caret, to).indexOf(':');
    return {
      from,
      to: rest === -1 ? to : caret + rest + 1,
      items: fields.filter(field => field.key.startsWith(typed) || field.label.toLowerCase().startsWith(typed))
        .map(field => ({ insert: `${field.key}:`, label: field.label, isField: true })),
    };
  }

  const field = fields.find(f => f.key === word.slice(0, colon).toLowerCase());
  const values = word.slice(colon + 1);
  const lastValue = afterLast(values, /,/);
  const typed = plain(values.slice(lastValue));
  const chosen = `,${values.slice(0, lastValue).toLowerCase()}`;
  return {
    from: from + colon + 1 + lastValue,
    to,
    items: (field?.values ?? [])
      .filter(({ value, label }) => value.toLowerCase().includes(typed) || label.toLowerCase().includes(typed))
      .map(({ value, label }) => ({ insert: quote(value), label, isField: false }))
      .filter(({ insert }) => !chosen.includes(`,${insert.toLowerCase()},`)),
  };
};

/** Puts a suggestion in the text and returns the text with the new caret position. */
export const applySuggestion = (text: string, { from, to }: Suggestions, { insert, isField }: Suggestion) => {
  const rest = text.slice(to);
  const space = isField || /^[\s,)]/.test(rest) ? '' : ' ';
  return { text: text.slice(0, from) + insert + space + rest, caret: from + insert.length + space.length };
};
