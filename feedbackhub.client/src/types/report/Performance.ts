/** How well tickets were handled in a period. Times are medians in hours. */
export interface PerformanceDto {
  Id: number;
  Name: string;
  Code: string;
  RaisedCount: number;
  FirstReplyHours?: number;
  UnansweredCount: number;
  FinishedCount: number;
  ResolveHours?: number;
  /** Tickets that had to be finished by a date, and how many of them were. */
  WithDueDateCount: number;
  OnTimeCount: number;
  RatedCount: number;
  /** The average, from 1 to 5. */
  SatisfactionScore?: number;
}

export interface RatedTicketDto {
  Id: number;
  TicketId: number;
  Title: string;
  Client: string;
  Application: string;
  Score: number;
  Comment?: string;
  RatedAt: string;
}

export interface PerformanceReportDto {
  FromDate: string;
  ToDate: string;
  Total: PerformanceDto;
  /** Clients, or the applications of the chosen client. */
  Rows: PerformanceDto[];
  /** The newest ones given in the period. */
  LatestRatings: RatedTicketDto[];
}
