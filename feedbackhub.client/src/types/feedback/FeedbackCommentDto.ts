export interface FeedbackCommentDto{
    EnteredBy : string;
    EnteredDate : Date;
    Comment : string;
    IsInternal? : boolean;
}