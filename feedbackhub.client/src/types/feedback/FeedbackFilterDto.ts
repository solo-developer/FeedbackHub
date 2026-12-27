import { TicketPriority } from "./TicketPriority";
import { TicketStatus } from "./TicketStatus";

export interface FeedbackFilterDto {
    FromDate?: string;
    ToDate?: string;
    Skip: Number;
    Take: number;
    Status?: TicketStatus;
    FeedbackTypeId?: Number;
    Priority?: TicketPriority;
    Search?: string;
}

export interface AdminFeedbackFilterDto extends FeedbackFilterDto {
    UserId?: Number;
    ClientId?: Number;
    ApplicationId?: Number;
    AssignedToId?: number;
    AssignedToMe?: boolean;
    Unassigned?: boolean;
    Overdue?: boolean;
}