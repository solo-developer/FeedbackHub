export interface FeedbackTypeDto
{
    Id: number;
    Type: string;
    Color: string;
    /** What a new ticket of this type starts with, as HTML. */
    DescriptionTemplate?: string;
  }