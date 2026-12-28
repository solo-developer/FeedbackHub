using FeedbackHub.Domain.Dto.Feedback;
using FeedbackHub.Domain.Enums;

namespace FeedbackHub.Domain.Helpers
{
    public static class TicketProgress
    {
        private static readonly TicketStatus[] Usual = { TicketStatus.Open, TicketStatus.InProgress, TicketStatus.Resolved, TicketStatus.Closed };
        private static readonly TicketStatus[] WhenDeclined = { TicketStatus.Open, TicketStatus.InProgress, TicketStatus.Declined };

        /// <summary>The steps a ticket went through, and those that usually follow. Steps that were skipped are left out.</summary>
        /// <param name="createdDate">In server time, as tickets are stored.</param>
        /// <param name="statusChanges">Oldest first, in UTC, with the name of the new status.</param>
        public static List<TicketStepDto> Build(TicketStatus status, DateTime createdDate, IEnumerable<(DateTime ChangedAt, string? NewStatus)> statusChanges)
        {
            var reached = new Dictionary<TicketStatus, DateTime>();
            foreach (var (changedAt, name) in statusChanges)
            {
                if (!Enum.TryParse<TicketStatus>(name, out var newStatus)) continue;
                // Going back means the later steps have yet to happen again.
                var step = StepOf(newStatus);
                foreach (var later in reached.Keys.Where(a => Position(a) > Position(step)).ToList()) reached.Remove(later);
                if (step == newStatus) reached.TryAdd(step, DateTime.SpecifyKind(changedAt, DateTimeKind.Utc));
            }
            reached[TicketStatus.Open] = DateTime.SpecifyKind(createdDate, DateTimeKind.Local).ToUniversalTime();

            var current = StepOf(status);
            return (status == TicketStatus.Declined ? WhenDeclined : Usual)
                .Where(a => reached.ContainsKey(a) || Position(a) >= Position(current))
                .Select(a => new TicketStepDto
                {
                    Status = a,
                    ReachedAt = reached.TryGetValue(a, out var at) ? at : null,
                    IsCurrent = a == current,
                    IsDone = Position(a) < Position(current)
                }).ToList();
        }

        private static TicketStatus StepOf(TicketStatus status) =>
            status is TicketStatus.OnHold or TicketStatus.WaitingForClient ? TicketStatus.InProgress : status;

        private static int Position(TicketStatus step) => step switch
        {
            TicketStatus.Open => 0,
            TicketStatus.InProgress => 1,
            TicketStatus.Resolved => 2,
            _ => 3
        };
    }
}
