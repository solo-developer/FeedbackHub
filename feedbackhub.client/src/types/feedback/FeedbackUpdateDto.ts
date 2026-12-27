import { TicketPriority } from "./TicketPriority";
import { TicketStatus } from "./TicketStatus";

export interface FeedbackUpdateDto {
    Id: Number;
    FeedbackTypeId :number;    
    Title: string;
    Status: TicketStatus;
    Priority: TicketPriority;
    Description : string;
    // Admins only; the server ignores these for clients.
    AssignedToId?: number | null;
    DueDate?: string | null;
  }
  