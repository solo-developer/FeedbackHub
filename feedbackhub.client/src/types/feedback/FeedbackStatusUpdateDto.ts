import { SatisfactionDto } from "./SatisfactionDto";
import { TicketStatus } from "./TicketStatus";

export interface FeedbackStatusUpdateDto{
    FeedbackId : number;
    NewStatus : TicketStatus;
    /** The status being changed from. Refused if someone else changed it first. */
    OldStatus : TicketStatus;
    StatusReason? : string;
    /** A client may give it when confirming a resolved ticket. */
    Satisfaction? : SatisfactionDto;
}