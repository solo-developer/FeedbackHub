import { FeedbackCountDto } from './FeedbackCount';

export interface FeedbackSummaryDto {
  FromDate: string;
  ToDate: string;
  Statuses: FeedbackCountDto[];
  Types: { FeedbackTypeId: number; Type: string; Count: number }[];
  Trend: FeedbackTrendDto[];
  // Sent to admins only.
  UnassignedCount?: number;
  OverdueCount?: number;
}

export interface FeedbackTrendDto {
  Date: string;
  Raised: number;
  Resolved: number;
}
