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
    DueSoon?: boolean;
}

export interface TicketSearchDto {
    Query: string;
    Skip: number;
    Take: number;
    IsForExport?: boolean;
}
