using FeedbackHub.Domain.Dto;
using FeedbackHub.Domain.Exceptions;
using FeedbackHub.Domain.Helpers;

namespace FeedbackHub.Tests
{
    public class EmailPasswordTests
    {
        private static EmailSettingDto Setting(string? password, string host = "smtp.example.com", int port = 587, string username = "ann") =>
            new() { Host = host, Port = port, Username = username, Password = password };

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void Leaving_the_password_empty_keeps_the_saved_one(string? entered) =>
            Assert.Equal("old", EmailPasswordRules.PasswordToSave(Setting(entered), Setting("old")));

        [Fact]
        public void A_new_password_replaces_the_saved_one() =>
            Assert.Equal("new", EmailPasswordRules.PasswordToSave(Setting("new", host: "other.example.com"), Setting("old")));

        [Fact]
        public void The_first_password_must_be_entered() =>
            Assert.Throws<InvalidValueException>(() => EmailPasswordRules.PasswordToSave(Setting(""), Setting("")));

        [Theory]
        [InlineData("other.example.com", 587, "ann")]
        [InlineData("smtp.example.com", 2525, "ann")]
        [InlineData("smtp.example.com", 587, "bob")]
        public void The_saved_password_is_not_sent_elsewhere(string host, int port, string username) =>
            Assert.Throws<InvalidValueException>(() => EmailPasswordRules.PasswordToSave(Setting("", host, port, username), Setting("old")));
    }
}
