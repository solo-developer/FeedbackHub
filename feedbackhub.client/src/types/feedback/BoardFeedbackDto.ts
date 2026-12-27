import { FeedbackTypeDto } from "../feedbacktype/FeedbackTypeDto";
import { TicketPriority } from "./TicketPriority";
import { TicketStatus } from "./TicketStatus";

export interface BoardFeedbackDto {
  Client: string;
  Application: string;
  Feedbacks: BoardFeedbackDetailDto[];
}

export interface BoardFeedbackDetailDto{
  Id :number;
  TicketId :number;
  Title :string;
  Status : TicketStatus;
  RaisedBy :string;
  RaisedDate : Date;
  Priority : TicketPriority;
  AssignedTo? : string;
  DueDate? : string;
  IsOverdue? : boolean;
  IsDueSoon? : boolean;
  FeedbackType : FeedbackTypeDto
}