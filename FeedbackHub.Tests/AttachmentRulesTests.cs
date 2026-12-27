using FeedbackHub.Domain.Exceptions;
using FeedbackHub.Domain.Helpers;
using Microsoft.AspNetCore.Http;

namespace FeedbackHub.Tests
{
    public class AttachmentRulesTests
    {
        private const long Megabyte = 1024 * 1024;

        private static IFormFile File(string name, long length = 100) => new FormFile(Stream.Null, 0, length, "Attachments", name);

        [Theory]
        [InlineData("screen.PNG", 100, true)]
        [InlineData("report.pdf", 10 * Megabyte, true)]
        [InlineData("report.pdf", 10 * Megabyte + 1, false)]
        [InlineData("empty.txt", 0, false)]
        [InlineData("page.html", 100, false)]
        [InlineData("image.svg", 100, false)] // may contain scripts
        [InlineData("report.pdf.exe", 100, false)]
        [InlineData("noextension", 100, false)]
        public void Checks_type_and_size(string name, long length, bool allowed)
        {
            var act = () => AttachmentRules.EnsureAllowed(new[] { File(name, length) });
            if (allowed) act();
            else Assert.Throws<InvalidValueException>(act);
        }

        [Fact]
        public void Checks_the_size_of_all_files_together() =>
            Assert.Throws<InvalidValueException>(() => AttachmentRules.EnsureAllowed(Enumerable.Range(0, 3).Select(a => File($"{a}.zip", 9 * Megabyte)).ToList()));

        [Theory]
        [InlineData(1, 1, false, true)]
        [InlineData(1, 2, false, false)]
        [InlineData(1, 2, true, true)]
        public void Only_the_uploader_or_an_admin_can_remove(int uploadedBy, int user, bool isAdmin, bool expected) =>
            Assert.Equal(expected, AttachmentRules.CanRemove(uploadedBy, user, isAdmin));

        [Fact]
        public void Adding_and_removing_files_is_kept_in_the_history()
        {
            var ticket = TestData.Ticket();
            ticket.RecordAttachmentsAdded(new[] { "a.png", "b.png" }, 1);
            ticket.RecordAttachmentRemoved("a.png", 2);

            Assert.Equal(new (string?, string?)[] { (null, "a.png"), (null, "b.png"), ("a.png", null) },
                ticket.Revisions.SelectMany(a => a.ChangedFields).Select(a => (a.OldValue, a.NewValue)));
            Assert.Equal(1, ticket.Version);
        }
    }
}
