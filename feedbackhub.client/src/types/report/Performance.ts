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
}

export interface PerformanceReportDto {
  FromDate: string;
  ToDate: string;
  Total: PerformanceDto;
  /** Clients, or the applications of the chosen client. */
  Rows: PerformanceDto[];
}
