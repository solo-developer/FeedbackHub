using FeedbackHub.Domain.Dto;

namespace FeedbackHub.Domain.Helpers
{
    public static class TicketRecipients
    {
        /// <summary>
        /// Who on the team hears about a client's activity: the assignee, else the admins given that client and
        /// application, else the admins who can view all tickets. An assignee who left or lost access is skipped.
        /// </summary>
        public static List<int> ForClientActivity(int clientId, int applicationId, int? assigneeId, IReadOnlyCollection<TicketViewer> activeAdmins)
        {
            if (activeAdmins.Any(a => a.UserId == assigneeId && a.CanSee(clientId, applicationId)))
                return new List<int> { assigneeId!.Value };

            var given = activeAdmins.Where(a => a.HasAccessTo(clientId, applicationId)).Select(a => a.UserId).ToList();
            return given.Count > 0 ? given : activeAdmins.Where(a => a.CanViewAllTickets).Select(a => a.UserId).ToList();
        }

        /// <summary>The assignee, unless they did it themselves, left, or lost access.</summary>
        public static List<int> ForAssignee(int clientId, int applicationId, int? assigneeId, int actingUserId, IReadOnlyCollection<TicketViewer> activeAdmins) =>
            activeAdmins.Where(a => a.UserId == assigneeId && a.UserId != actingUserId && a.CanSee(clientId, applicationId)).Select(a => a.UserId).ToList();
    }
}
