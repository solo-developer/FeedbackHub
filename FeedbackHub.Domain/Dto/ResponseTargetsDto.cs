using FeedbackHub.Domain.Enums;

namespace FeedbackHub.Domain.Dto
{
    /// <summary>Within how many calendar days tickets should be resolved, by priority. Empty means no target.</summary>
    public class ResponseTargetsDto
    {
        public const int MaxDays = 365;

        public int? Low { get; set; }
        public int? Medium { get; set; }
        public int? High { get; set; }
        public int? Critical { get; set; }

        public int? DaysFor(TicketPriority priority) => priority switch
        {
            TicketPriority.Low => Low,
            TicketPriority.Medium => Medium,
            TicketPriority.High => High,
            TicketPriority.Critical => Critical,
            _ => null
        };

        /// <summary>Never before today, so that raising the priority of an old ticket does not make it overdue at once.</summary>
        public DateOnly? DueDateFor(TicketPriority priority, DateOnly from, DateOnly today)
        {
            if (DaysFor(priority) is not int days) return null;
            var dueDate = from.AddDays(days);
            return dueDate < today ? today : dueDate;
        }
    }
}
