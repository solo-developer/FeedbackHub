export enum TicketStatus {
  Open = 1,
  Closed = 2,
  Declined = 3,
  Resolved = 4,
  OnHold = 5,
  InProgress = 6,
  WaitingForClient = 7,
}

/** The order a ticket usually moves through. */
export const TICKET_STATUS_ORDER = [TicketStatus.Open, TicketStatus.InProgress, TicketStatus.WaitingForClient, TicketStatus.Resolved, TicketStatus.Closed, TicketStatus.OnHold, TicketStatus.Declined];

export const TicketStatusLabels: Record<TicketStatus, string> = {
  [TicketStatus.Open]: 'Open',
  [TicketStatus.Closed]: 'Closed',
  [TicketStatus.Declined]: 'Declined',
  [TicketStatus.Resolved]: 'Resolved',
  [TicketStatus.OnHold]: 'On Hold',
  [TicketStatus.InProgress]: 'In Progress',
  [TicketStatus.WaitingForClient]: 'Waiting for Client',
};

/** As clients see them. */
export const ClientStatusLabels: Record<TicketStatus, string> = { ...TicketStatusLabels, [TicketStatus.WaitingForClient]: 'Waiting for You' };

/** What each status means for the client. */
export const TicketStatusHelp: Record<TicketStatus, string> = {
  [TicketStatus.Open]: 'The team has received this ticket and will look at it. You can still edit it.',
  [TicketStatus.InProgress]: 'The team is working on this ticket.',
  [TicketStatus.WaitingForClient]: 'The team needs an answer before work can go on.',
  [TicketStatus.OnHold]: 'Work on this ticket is paused for now.',
  [TicketStatus.Resolved]: 'The team has finished this ticket. Please confirm that it is done, or reopen it.',
  [TicketStatus.Closed]: 'This ticket is finished.',
  [TicketStatus.Declined]: 'The team decided not to work on this ticket.',
};

export const isFinished = (status: TicketStatus) => [TicketStatus.Resolved, TicketStatus.Closed, TicketStatus.Declined].includes(status);

export const MAX_REASON_LENGTH = 2000;

/** What to ask for when a ticket gets a status that must be explained. Open is for clients who reopen a ticket. */
export const REASON_PROMPTS: Partial<Record<TicketStatus, { title: string; label: string; confirm: string }>> = {
  [TicketStatus.WaitingForClient]: { title: 'Ask the client', label: 'What do you need from the client?', confirm: 'Ask' },
  [TicketStatus.OnHold]: { title: 'Put on hold', label: 'Why is this put on hold?', confirm: 'Put on hold' },
  [TicketStatus.Declined]: { title: 'Decline', label: 'Why is this declined?', confirm: 'Decline' },
  [TicketStatus.Open]: { title: 'Reopen this ticket', label: 'What is still wrong?', confirm: 'Reopen' },
};

/** Whether an admin must explain this change of status. The server checks the same in TicketRules.cs. */
export const adminNeedsReason = (from: TicketStatus | undefined, to: TicketStatus) =>
  from !== to && [TicketStatus.WaitingForClient, TicketStatus.OnHold, TicketStatus.Declined].includes(to);
