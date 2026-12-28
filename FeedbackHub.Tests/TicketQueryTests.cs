using FeedbackHub.Domain.Dto;
using FeedbackHub.Domain.Entities;
using FeedbackHub.Domain.Enums;
using FeedbackHub.Domain.Exceptions;
using FeedbackHub.Domain.Helpers;

namespace FeedbackHub.Tests
{
    public class TicketQueryTests
    {
        private static readonly DateOnly Today = new(2026, 12, 28);
        private static readonly TicketViewer Admin = TestData.AdminViewer(7, true);
        private static readonly TicketViewer ClientUser = new() { UserId = 1, ClientId = 10 };

        // In progress, high priority bug #42, raised on 20 December by user 1, assigned to admin 7, due yesterday.
        private static readonly Feedback Ticket = CreateTicket(assigned: true);
        private static readonly Feedback UnassignedTicket = CreateTicket(assigned: false);

        private static Feedback CreateTicket(bool assigned)
        {
            var ticket = TestData.Ticket(status: TicketStatus.InProgress, dueDate: assigned ? Today.AddDays(-1) : null);
            var client = new Client("Smith, Jones \"SJ\" & Co", "SJC", new());
            TestData.Set(ticket.User.RegistrationRequest, nameof(RegistrationRequest.Client), client);
            TestData.Set(ticket.User, nameof(UserDetail.FullName), "Asha Rai");
            TestData.Set(ticket, nameof(Feedback.TicketId), 42);
            TestData.Set(ticket, nameof(Feedback.Title), "Login page or report - blank (iOS)");
            TestData.Set(ticket, nameof(Feedback.Priority), TicketPriority.High);
            TestData.Set(ticket, nameof(Feedback.CreatedDate), new DateTime(2026, 12, 20, 23, 59, 59));
            TestData.Set(ticket, nameof(Feedback.ModifiedDate), new DateTime(2026, 12, 28, 9, 0, 0));
            ticket.Application = new Application("Payroll Web", "PAY", Array.Empty<byte>());
            var type = TestData.New<FeedbackType>();
            TestData.Set(type, nameof(FeedbackType.Type), "Bug Report");
            ticket.FeedbackType = type;
            if (assigned)
            {
                TestData.Set(ticket, nameof(Feedback.AssignedToId), (int?)7);
                TestData.Set(ticket, nameof(Feedback.AssignedTo), TestData.Admin(7, "Niroj Dahal"));
            }
            return ticket;
        }

        private static Feedback DiscussedTicket()
        {
            var ticket = new Feedback(1, 1, 100, TicketPriority.Medium, "Title", "<p>The <b>in</b>voice total is&nbsp;wrong</p><p>Page 2</p>") { TicketId = 42 };
            ticket.AddComment("Happens on Safari", 1);
            ticket.AddComment("Caused by Contoso", 7, isInternal: true);
            return ticket;
        }

        [Theory]
        [InlineData("invoice", true)] // bold letters do not split a word
        [InlineData("\"is wrong page 2\"", true)]
        [InlineData("\"<p>\"", false)] // formatting is not text
        [InlineData("SAFARI", true)]
        [InlineData("invoice safari", true)] // words may be in different places
        [InlineData("-safari", false)]
        [InlineData("chrome", false)]
        public void Words_are_also_looked_for_in_the_description_and_comments(string query, bool expected)
        {
            Assert.Equal(expected, Matches(query, DiscussedTicket()));
            Assert.Equal(expected, Matches(query, DiscussedTicket(), ClientUser));
        }

        [Fact]
        public void Only_admins_find_text_in_internal_notes()
        {
            Assert.True(Matches("contoso", DiscussedTicket()));
            Assert.False(Matches("contoso", DiscussedTicket(), ClientUser));
            Assert.True(Matches("-contoso", DiscussedTicket(), ClientUser));
        }

        [Fact]
        public void Clients_search_on_the_last_update_they_can_see()
        {
            var ticket = CreateTicket(assigned: true); // last changed on 28 December
            TestData.Set(ticket, nameof(Feedback.ClientUpdatedDate), new DateTime(2026, 12, 21, 9, 0, 0));

            Assert.True(Matches("updated:2026-12-28", ticket));
            Assert.False(Matches("updated:2026-12-28", ticket, ClientUser));
            Assert.True(Matches("updated:2026-12-21", ticket, ClientUser));
        }

        private static bool Matches(string? query, Feedback? ticket = null, TicketViewer? viewer = null) =>
            TicketQuery.Parse(query, viewer ?? Admin, Today).Compile()(ticket ?? Ticket);

        [Theory]
        [InlineData(null, true)]
        [InlineData("  ", true)]
        [InlineData("status:in-progress", true)]
        [InlineData("STATUS:InProgress", true)]
        [InlineData("status:\"in progress\"", true)]
        [InlineData("status:open", false)]
        [InlineData("status:open,in-progress", true)]
        [InlineData("-status:open,closed", true)]
        [InlineData("-status:in-progress", false)]
        [InlineData("priority:high,critical", true)]
        [InlineData("type:\"bug report\"", true)]
        [InlineData("type:bug", false)]
        [InlineData("client:\"Smith, Jones \"\"SJ\"\" & Co\"", true)]
        [InlineData("client:other,sjc", true)]
        [InlineData("application:pay", true)]
        [InlineData("application:\"Payroll Web\"", true)]
        [InlineData("raised-by:\"asha rai\"", true)]
        [InlineData("raised-by:me", false)]
        [InlineData("assignee:me", true)]
        [InlineData("assignee:\"Niroj Dahal\"", true)]
        [InlineData("assignee:none", false)]
        [InlineData("is:overdue", true)]
        [InlineData("is:due-soon", false)]
        [InlineData("is:\"due soon\"", false)]
        public void Filters_match_their_field(string? query, bool expected) => Assert.Equal(expected, Matches(query));

        [Theory]
        [InlineData("status:in-progress priority:high", true)]
        [InlineData("status:in-progress AND priority:low", false)]
        [InlineData("status:open OR priority:high", true)]
        [InlineData("status:open priority:high OR assignee:me", true)] // AND binds tighter than OR
        [InlineData("status:open (priority:high OR assignee:me)", false)]
        [InlineData("status:in-progress (priority:low OR (assignee:me login))", true)]
        [InlineData("-(status:open OR priority:high)", false)]
        [InlineData("-(status:open priority:high)", true)]
        public void Conditions_combine(string query, bool expected) => Assert.Equal(expected, Matches(query));

        [Theory]
        [InlineData("login REPORT", true)] // any order, each word
        [InlineData("\"login page\"", true)]
        [InlineData("\"page login\"", false)]
        [InlineData("login - blank", true)] // a dash on its own is text
        [InlineData("login or report", true)] // only a capital OR combines
        [InlineData("-login", false)]
        [InlineData("42", true)]
        [InlineData("#42", true)]
        [InlineData("4", false)]
        public void Other_words_look_in_the_title_and_ticket_number(string query, bool expected) => Assert.Equal(expected, Matches(query));

        [Theory]
        [InlineData("raised:2026-12-20", true)] // the whole day counts
        [InlineData("raised:<=2026-12-20", true)]
        [InlineData("raised:<2026-12-20", false)]
        [InlineData("raised:>2026-12-20", false)]
        [InlineData("raised:>=2026-12-20", true)]
        [InlineData("raised:2026-12-01..2026-12-20", true)]
        [InlineData("raised:2026-12-21..2026-12-31", false)]
        [InlineData("raised:>=today-8d", true)]
        [InlineData("raised:>=today-7d", false)]
        [InlineData("updated:today", true)]
        [InlineData("due:<today", true)]
        [InlineData("due:today..today+7d", false)]
        [InlineData("due:none", false)]
        public void Dates_can_be_a_day_or_a_range(string query, bool expected) => Assert.Equal(expected, Matches(query));

        [Theory]
        [InlineData("assignee:none", true)]
        [InlineData("assignee:me", false)]
        [InlineData("-assignee:\"Niroj Dahal\"", true)]
        [InlineData("due:none", true)]
        [InlineData("due:<today", false)]
        [InlineData("-due:<today", true)]
        [InlineData("is:overdue", false)]
        public void Tickets_without_assignee_or_due_date_are_handled(string query, bool expected) => Assert.Equal(expected, Matches(query, UnassignedTicket));

        [Theory]
        [InlineData("client:sjc")]
        [InlineData("application:pay")]
        [InlineData("assignee:none")]
        [InlineData("-ASSIGNEE:none")]
        [InlineData("status:open OR (due:today)")]
        [InlineData("is:overdue")]
        public void Clients_cannot_search_on_what_they_are_not_shown(string query)
        {
            var error = Assert.Throws<InvalidValueException>(() => Matches(query, viewer: ClientUser));
            Assert.DoesNotContain("assignee, due", error.Message);
        }

        [Fact]
        public void Clients_can_use_the_other_filters() =>
            Assert.True(Matches("raised-by:me status:in-progress priority:high type:\"bug report\" raised:<today updated:today", viewer: ClientUser));

        [Theory]
        [InlineData("staus:open", "staus")]
        [InlineData("status:opne", "opne")]
        [InlineData("status:1", "is not a status")]
        [InlineData("status:", "Add a value")]
        [InlineData("status:,", "Add a value")]
        [InlineData("is:late", "is:overdue")]
        [InlineData("raised:yesterday", "yesterday")]
        [InlineData("raised:2026-13-01", "2026-13-01")]
        [InlineData("raised:>9999-12-31", "9999-12-31")]
        [InlineData("client:\"Smith", "quote")]
        [InlineData("(status:open", "not closed")]
        [InlineData("status:open)", "without")]
        [InlineData("status:open OR", "missing")]
        [InlineData("OR status:open", "missing")]
        [InlineData("()", "missing")]
        public void Mistakes_are_explained(string query, string expected) =>
            Assert.Contains(expected, Assert.Throws<InvalidValueException>(() => Matches(query)).Message);

        [Fact]
        public void Overlong_searches_are_refused() =>
            Assert.Throws<InvalidValueException>(() => Matches(new string('a', TicketQuery.MaxLength + 1)));

        [Fact]
        public void The_longest_allowed_searches_still_work()
        {
            Assert.Throws<InvalidValueException>(() => Matches(new string('(', TicketQuery.MaxLength)));
            Assert.True(Matches(string.Join(" ", Enumerable.Repeat("a", TicketQuery.MaxWords))));
            Assert.True(Matches(string.Join(" ", Enumerable.Repeat("is:overdue", TicketQuery.MaxLength / 11))));
        }

        [Fact]
        public void Many_words_must_be_quoted()
        {
            var words = string.Join(" ", Enumerable.Repeat("a", TicketQuery.MaxWords + 1));
            Assert.Contains("in quotes", Assert.Throws<InvalidValueException>(() => Matches(words)).Message);
            Assert.False(Matches($"\"{words}\""));
        }
    }
}
