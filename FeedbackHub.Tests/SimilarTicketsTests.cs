using FeedbackHub.Domain.Entities;
using FeedbackHub.Domain.Exceptions;
using FeedbackHub.Domain.Helpers;

namespace FeedbackHub.Tests
{
    public class SimilarTicketsTests
    {
        [Theory]
        [InlineData("The payslips are not printing for me", "payslip,print")]
        [InlineData("Login FAILED, login fails!", "login,fail")]
        [InlineData("Access to process 404", "access,process,404")]
        [InlineData("It is on", "")]
        [InlineData("   ", "")]
        [InlineData(null, "")]
        [InlineData("तलब पर्ची", "तलब,पर्ची")]
        public void Finds_the_words_that_matter(string? title, string expected) =>
            Assert.Equal(expected, string.Join(",", SimilarTickets.SignificantWords(title)));

        [Fact]
        public void Uses_a_limited_number_of_words() =>
            Assert.Equal(10, SimilarTickets.SignificantWords(string.Join(" ", Enumerable.Range(100, 60))).Count);

        [Fact]
        public void Best_matches_come_first_and_equal_ones_keep_their_order() =>
            Assert.Equal(new[] { 3, 1, 2 }, Rank("Payslip export fails", 5, "Payslip total", "Exporting users", "Export of payslips", "Dark mode"));

        [Fact]
        public void One_shared_word_is_not_enough_for_a_long_title() =>
            Assert.Equal(new[] { 2 }, Rank("Payslip export fails with timeout", 5, "Export users", "Export timeout"));

        [Fact]
        public void Words_match_from_their_start_only() => Assert.Empty(Rank("port", 5, "Export report"));

        [Fact]
        public void Returns_no_more_than_asked_for() => Assert.Equal(new[] { 1, 2 }, Rank("login", 2, "Login", "Login page", "Login slow"));

        [Fact]
        public void Nothing_matches_a_title_without_words()
        {
            Assert.Empty(Rank("it is", 5, "It is"));
            Assert.False(SimilarTickets.HasAnyOf(Array.Empty<string>()).Compile()(TestData.Ticket()));
        }

        private static List<int> Rank(string title, int take, params string[] titles) =>
            SimilarTickets.Rank(SimilarTickets.SignificantWords(title), titles.Select((a, i) => (i + 1, a)), take);
    }

    public class FeedbackTypeTests
    {
        [Fact]
        public void Keeps_a_template_only_when_it_says_something()
        {
            var type = new FeedbackType(" Bug ", "#ff0000", "<p>Steps:</p>");
            Assert.Equal(("Bug", "<p>Steps:</p>"), (type.Type, type.DescriptionTemplate));

            type.Update("Defect", "#00ff00", "<p>&nbsp;</p>");
            Assert.Equal(("Defect", "#00ff00", null), (type.Type, type.Color, type.DescriptionTemplate));
        }

        [Fact]
        public void Needs_a_name_that_fits()
        {
            Assert.Throws<InvalidValueException>(() => new FeedbackType(" ", ""));
            Assert.Throws<InvalidValueException>(() => new FeedbackType(new string('a', 101), ""));
        }
    }
}
