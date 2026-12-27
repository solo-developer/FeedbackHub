import { TicketPriority } from "./TicketPriority";
import { TicketStatus } from "./TicketStatus";

export interface FeedbackBasicDetailDto {
    Id : number;
    TicketId: number;
    Title: string;
    CreatedBy: string;
    CreatedDate: Date; 
    FeedbackType: string; 
    Client : string;  
    Application: string;
    Priority: TicketPriority;
    Status: TicketStatus; 
    // Sent to admins only.
    AssignedToId?: number;
    AssignedTo?: string;
    DueDate?: string;
    IsOverdue?: boolean;
    IsDueSoon?: boolean;
  }

  export interface FeedbackDto extends FeedbackBasicDetailDto{
    Description : string;
    FeedbackTypeId : number;
    Version : number;
    /** The admin who entered the ticket for the client user, if any. */
    EnteredBy?: string;
    /** The due date follows from the priority. */
    HasAutomaticDueDate?: boolean;
  }
  