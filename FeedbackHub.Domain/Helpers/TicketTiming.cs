using FeedbackHub.Domain.Enums;

namespace FeedbackHub.Domain.Helpers
{
    /// <summary>
    /// Works out how long tickets took from their history. All times are in UTC. Changes of status come oldest first,
    /// with the names of the statuses.
    /// </summary>
    public static class TicketTiming
    {
        /// <summary>When the ticket was finished for good. Null when it is not finished, for instance because it was reopened.</summary>
        public static DateTime? FinishedAt(IEnumerable<(DateTime ChangedAt, string? OldStatus, string? NewStatus)> changes)
        {
            DateTime? finishedAt = null;
            foreach (var (changedAt, oldStatus, newStatus) in changes)
            {
                if (!IsResolved(newStatus)) finishedAt = null;
                // Confirming a resolved ticket does not finish it again.
                else if (!IsResolved(oldStatus)) finishedAt = changedAt;
            }
            return finishedAt;
        }

        /// <summary>From raised to finished, without the time spent waiting for the client. Due dates leave that out too.</summary>
        public static TimeSpan TimeToFinish(DateTime raisedAt, DateTime finishedAt, IEnumerable<(DateTime ChangedAt, string? OldStatus, string? NewStatus)> changes)
        {
            var waited = TimeSpan.Zero;
            DateTime? waitingSince = null;
            foreach (var (changedAt, _, newStatus) in changes.Where(a => a.ChangedAt <= finishedAt))
            {
                if (newStatus == nameof(TicketStatus.WaitingForClient)) waitingSince ??= changedAt;
                else if (waitingSince != null)
                {
                    waited += changedAt - waitingSince.Value;
                    waitingSince = null;
                }
            }
            var time = finishedAt - raisedAt - waited;
            return time < TimeSpan.Zero ? TimeSpan.Zero : time;
        }

        /// <summary>The middle value, which a few extreme tickets do not change much. Null when there are none.</summary>
        public static double? Median(IEnumerable<double> values)
        {
            var sorted = values.Order().ToList();
            if (sorted.Count == 0) return null;
            var middle = sorted.Count / 2;
            return sorted.Count % 2 == 1 ? sorted[middle] : (sorted[middle - 1] + sorted[middle]) / 2;
        }

        private static bool IsResolved(string? status) => status is nameof(TicketStatus.Resolved) or nameof(TicketStatus.Closed);
    }
}
