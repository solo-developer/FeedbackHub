import { TicketStatus } from './TicketStatus';

export interface FeedbackBulkUpdateDto {
  Ids: number[];
  Status?: TicketStatus;
  StatusReason?: string;
  ChangeAssignee: boolean;
  AssignedToId?: number;
  ChangeDueDate: boolean;
  DueDate?: string;
}

export interface FeedbackBulkUpdateResultDto {
  UpdatedCount: number;
  Failures: { FeedbackId: number; TicketId?: number; Reason: string }[];
}
