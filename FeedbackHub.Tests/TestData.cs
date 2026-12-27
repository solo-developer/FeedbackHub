using FeedbackHub.Domain.Entities;
using System.Runtime.CompilerServices;

namespace FeedbackHub.Tests
{
    internal static class TestData
    {
        /// <summary>A ticket raised by a user of the given client. Set through reflection because the entities keep their setters private.</summary>
        public static Feedback Ticket(int clientId, int applicationId, int raisedBy = 1)
        {
            var request = New<RegistrationRequest>();
            Set(request, nameof(RegistrationRequest.ClientId), clientId);
            var user = New<UserDetail>();
            Set(user, nameof(UserDetail.RegistrationRequest), request);

            return new Feedback(raisedBy, feedbackTypeId: 1, applicationId, priority: 2, "Title", "Description") { User = user };
        }

        private static T New<T>() where T : class => (T)RuntimeHelpers.GetUninitializedObject(typeof(T));

        private static void Set<T>(T target, string property, object value) where T : class =>
            typeof(T).GetProperty(property)!.SetValue(target, value);
    }
}
