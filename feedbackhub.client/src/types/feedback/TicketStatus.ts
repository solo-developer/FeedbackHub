export enum TicketStatus {
    Open = 1,
    Closed = 2,
    Declined = 3,    
    Resolved = 4,
    OnHold=5,
    InProgress=6
  }
  
  
/** The order a ticket usually moves through. */
export const TICKET_STATUS_ORDER = [TicketStatus.Open, TicketStatus.InProgress, TicketStatus.Resolved, TicketStatus.Closed, TicketStatus.OnHold, TicketStatus.Declined];

export const TicketStatusLabels: Record<TicketStatus, string> = {
  [TicketStatus.Open]: 'Open',
  [TicketStatus.Closed]: 'Closed',
  [TicketStatus.Declined]: 'Declined',
  [TicketStatus.Resolved]: 'Resolved',
  [TicketStatus.OnHold]: 'On Hold',
  [TicketStatus.InProgress]: 'In Progress',
};