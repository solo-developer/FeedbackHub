using FeedbackHub.Domain.Entities;
using System.Linq.Expressions;
using System.Text.RegularExpressions;

namespace FeedbackHub.Domain.Helpers
{
    /// <summary>Finds tickets with a title like that of a ticket being written, so the same thing is not reported twice.</summary>
    public static class SimilarTickets
    {
        private const int MinWordLength = 3;
        private const int MaxWords = 10;

        // Marks are part of letters in scripts such as Devanagari.
        private static readonly Regex Word = new(@"[\p{L}\p{M}\p{N}]+", RegexOptions.Compiled);
        private static readonly HashSet<string> CommonWords = new(
            ("the and for with from into that this these those not are was were has have had can cannot could does did don doesn didn isn won " +
             "when what why how who where which while after before our your their its you they she him her his all any some but too very " +
             "get gets got will would should please need needs want there then than also just only about out off per via").Split(' '));

        /// <summary>The words that tell what a title is about, without endings such as the "s" of a plural.</summary>
        public static List<string> SignificantWords(string? title) =>
            Word.Matches((title ?? "").ToLowerInvariant()).Select(a => a.Value)
                .Where(a => a.Length >= MinWordLength && !CommonWords.Contains(a))
                .Select(WithoutEnding).Distinct().Take(MaxWords).ToList();

        /// <summary>Narrows the tickets down in the database, for <see cref="Rank"/> to pick from.</summary>
        public static Expression<Func<Feedback, bool>> HasAnyOf(IEnumerable<string> words)
        {
            Expression<Func<Feedback, bool>> filter = a => false;
            foreach (var word in words) filter = filter.Or(a => a.Title.Contains(word));
            return filter;
        }

        /// <summary>
        /// The ids of the best matches first. At least a third of the words must match, so one shared word is not enough for a long title.
        /// Equal matches keep their order.
        /// </summary>
        public static List<int> Rank(IReadOnlyCollection<string> words, IEnumerable<(int Id, string Title)> candidates, int take)
        {
            if (words.Count == 0) return new List<int>();
            return candidates
                .Select(a => (a.Id, Matches: CountMatches(words, a.Title)))
                .Where(a => a.Matches * 3 >= words.Count && a.Matches > 0)
                .OrderByDescending(a => a.Matches)
                .Take(take).Select(a => a.Id).ToList();
        }

        private static int CountMatches(IEnumerable<string> words, string title)
        {
            var titleWords = Word.Matches(title.ToLowerInvariant()).Select(a => a.Value).ToList();
            return words.Count(a => titleWords.Any(b => b.StartsWith(a, StringComparison.Ordinal)));
        }

        private static string WithoutEnding(string word)
        {
            foreach (var ending in new[] { "ing", "ed", "s" })
                if (word.EndsWith(ending, StringComparison.Ordinal) && !word.EndsWith("ss", StringComparison.Ordinal) && word.Length - ending.Length >= 4)
                    return word[..^ending.Length];
            return word;
        }
    }
}
