using FeedbackHub.Domain.Dto;
using FeedbackHub.Domain.Entities;
using FeedbackHub.Domain.Enums;
using System.Runtime.CompilerServices;

namespace FeedbackHub.Tests
{
    internal static class TestData
    {
        /// <summary>A ticket raised by a user of the given client. Set through reflection because the entities keep their setters private.</summary>
        public static Feedback Ticket(int clientId = 10, int applicationId = 100, TicketStatus status = TicketStatus.Open, DateOnly? dueDate = null)
        {
            var request = New<RegistrationRequest>();
            Set(request, nameof(RegistrationRequest.ClientId), clientId);
            var user = New<UserDetail>();
            Set(user, nameof(UserDetail.RegistrationRequest), request);

            var ticket = new Feedback(1, feedbackTypeId: 1, applicationId, TicketPriority.Medium, "Title", "Description") { User = user };
            Set(ticket, nameof(Feedback.Status), status);
            Set(ticket, nameof(Feedback.DueDate), dueDate);
            return ticket;
        }

        public static UserDetail Admin(int id, string name)
        {
            var user = UserDetail.AssociateAspUserWithUserDetail(id, name);
            user.Id = id;
            return user;
        }

        public static TicketViewer AdminViewer(int id, bool canViewAll, params ClientApplication[] accesses) =>
            new() { UserId = id, IsAdmin = true, CanViewAllTickets = canViewAll, Accesses = accesses.ToList() };

        private static T New<T>() where T : class => (T)RuntimeHelpers.GetUninitializedObject(typeof(T));

        private static void Set<T>(T target, string property, object? value) where T : class =>
            typeof(T).GetProperty(property)!.SetValue(target, value);
    }
}
