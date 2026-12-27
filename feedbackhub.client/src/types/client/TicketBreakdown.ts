import { FeedbackCountDto } from '../feedback/FeedbackCount';

/** Ticket figures of one client, or of one application of a client. */
export interface TicketBreakdownDto {
  Id: number;
  Name: string;
  Code: string;
  Statuses: FeedbackCountDto[];
  OverdueCount: number;
  UnassignedCount: number;
  OldestActiveDate?: string;
}
