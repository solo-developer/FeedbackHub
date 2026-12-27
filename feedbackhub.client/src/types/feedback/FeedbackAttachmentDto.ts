export interface FeedbackAttachmentDto{
    Id : number;
    FeedbackId : number;
    DisplayName : string;
    AttachmentIdentifier : string;
    EnteredBy : string;
    EnteredDate : Date;
    CanRemove : boolean;
}