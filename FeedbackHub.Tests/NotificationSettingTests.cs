using FeedbackHub.Domain.Dto;
using FeedbackHub.Domain.Entities;
using FeedbackHub.Domain.Enums;

namespace FeedbackHub.Tests
{
    public class NotificationSettingTests
    {
        [Fact]
        public void Everything_is_on_until_the_user_chooses()
        {
            var settings = UserNotificationDto.EverythingOn(new List<int> { 1, 2 });

            Assert.True(settings.NotifyOnCommentMade);
            Assert.True(settings.NotifyOnStatusChange);
            Assert.Contains(NotificationTriggerStateLevel.AllChanges, settings.TriggerStates);
            Assert.Equal(new[] { 1, 2 }, settings.FeedbackTypeIds);
        }

        [Fact]
        public void Saving_the_defaults_again_does_not_add_the_same_status_twice()
        {
            var subscription = new UserFeedbackEmailSubscription(1, 1, true, true);
            subscription.AddTriggerStates(UserNotificationDto.EverythingOn(new List<int>()).TriggerStates);

            Assert.Equal(Enum.GetValues<NotificationTriggerStateLevel>(), subscription.TriggerStates.Select(a => a.TriggerState).Order());
        }
    }
}
