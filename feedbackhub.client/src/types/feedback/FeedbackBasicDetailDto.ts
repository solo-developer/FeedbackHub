import { SatisfactionDto } from "./SatisfactionDto";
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
    LastUpdated: string;
    /** There is an unread notification about this ticket. */
    HasNews: boolean;
    // Sent to admins only.
    AssignedToId?: number;
    AssignedTo?: string;
    /** Clients see it as the target date. */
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
    /** Why the ticket has its current status, or what the client is asked. */
    StatusReason?: string;
    /** What the client thought of it, if they said so when they confirmed the ticket. */
    Satisfaction?: SatisfactionDto;
    Progress: TicketStep[];
  }

  /** One step on a ticket's way from raised to closed. */
  export interface TicketStep {
    Status: TicketStatus;
    ReachedAt?: string;
    IsCurrent: boolean;
    IsDone: boolean;
  }

  /** A ticket that cannot go on until the client replies or confirms. */
  export interface TicketToAnswerDto {
    Id: number;
    TicketId: number;
    Title: string;
    Application: string;
    Status: TicketStatus;
    Since?: string;
    /** What the team asks. */
    Reason?: string;
  }
  