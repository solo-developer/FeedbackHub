import { TicketPriority } from "./TicketPriority";

export interface SaveFeedbackDto{
    FeedbackTypeId: number;
    Priority: TicketPriority;
    Title: string;
    Description: string;
    Attachments: File[];
}