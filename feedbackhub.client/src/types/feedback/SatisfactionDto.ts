/** How satisfied a client is with the way a ticket was handled. */
export interface SatisfactionDto {
  /** From 1 to 5. */
  Score: number;
  Comment?: string;
}

/** What each score means, from 1 to 5. */
export const SCORE_LABELS = ['Very poor', 'Poor', 'Okay', 'Good', 'Excellent'];
