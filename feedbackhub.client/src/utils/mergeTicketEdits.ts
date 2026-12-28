import { FeedbackUpdateDto } from '../types/feedback/FeedbackUpdateDto';

type Field = Exclude<keyof FeedbackUpdateDto, 'Id' | 'Version' | 'StatusReason'>;

const LABELS: Record<Field, string> = {
  Title: 'title', Description: 'description', FeedbackTypeId: 'type', Status: 'status', Priority: 'priority', AssignedToId: 'assignee', DueDate: 'due date',
};

/**
 * Puts unsaved edits on top of a newer version of the ticket.
 * @param loaded the ticket as it was loaded, @param latest as it is now, @param saved and @param form the page before and after the user's edits.
 */
export const mergeTicketEdits = (loaded: FeedbackUpdateDto, latest: FeedbackUpdateDto, saved: FeedbackUpdateDto, form: FeedbackUpdateDto) => {
  const fields = Object.keys(LABELS) as Field[];
  const theirs = fields.filter(field => loaded[field] !== latest[field]);
  const mine = fields.filter(field => saved[field] !== form[field]);

  const take = (from: FeedbackUpdateDto, names: Field[]) => Object.fromEntries(names.map(name => [name, from[name]]));
  // The editor tidies the description it is given, so an untouched one keeps its tidied form.
  const nextSaved: FeedbackUpdateDto = { ...latest, ...(theirs.includes('Description') ? {} : take(saved, ['Description'])) };
  const nextForm: FeedbackUpdateDto = { ...nextSaved, ...take(form, mine) };

  const names = (list: Field[]) => list.map(field => LABELS[field]).join(', ');
  return { saved: nextSaved, form: nextForm, changedByOthers: names(theirs), changedByBoth: names(theirs.filter(field => mine.includes(field))), isDescriptionNew: theirs.includes('Description') };
};
