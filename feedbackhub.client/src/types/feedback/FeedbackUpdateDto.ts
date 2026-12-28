import { TicketPriority } from "./TicketPriority";
import { TicketStatus } from "./TicketStatus";

export interface FeedbackUpdateDto {
    Id: Number;
    FeedbackTypeId :number;    
    Title: string;
    Status: TicketStatus;
    /** Why the status changes. Shown to the client. */
    StatusReason?: string;
    Priority: TicketPriority;
    Description : string;
    /** The version being edited. The server refuses to save over a newer one. */
    Version: number;
    // Admins only; the server ignores these for clients.
    AssignedToId?: number | null;
    DueDate?: string | null;
  }
  