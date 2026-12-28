using FeedbackHub.Domain.Dto;
using FeedbackHub.Domain.Enums;
using FeedbackHub.Domain.Exceptions;
using System.Globalization;
using System.Text.RegularExpressions;
using Filter = System.Linq.Expressions.Expression<System.Func<FeedbackHub.Domain.Entities.Feedback, bool>>;

namespace FeedbackHub.Domain.Helpers
{
    /// <summary>
    /// Reads a search typed by a user, such as <c>status:open (assignee:me OR priority:high,critical) -type:bug "sign in"</c>.
    /// Terms must all match, unless OR is between them. A comma means any of the values, and a leading "-" excludes.
    /// Words that are not a filter are looked for as described at <see cref="TicketRules.HasText"/>.
    /// </summary>
    public static class TicketQuery
    {
        public const int MaxLength = 500;
        /// <summary>Each word means a search through all descriptions and comments.</summary>
        public const int MaxWords = 30;

        private const string Quoted = "\"(?:[^\"]|\"\")*\"";
        // The last alternative only matches a quote that is never closed.
        private static readonly Regex Token = new($"-?\\(|\\)|(?:{Quoted}|[^\\s()\"])+|\"", RegexOptions.Compiled);
        private static readonly Regex FieldTerm = new("^([a-z][a-z-]*):(.*)$", RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.Singleline);
        private static readonly Regex FieldValue = new($"(?:{Quoted}|[^,\"])+", RegexOptions.Compiled);
        private static readonly Regex QuotedText = new("\"((?:[^\"]|\"\")*)\"", RegexOptions.Compiled);
        private static readonly Regex RelativeDate = new(@"^today(?:([+-]\d{1,4})d)?$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        /// <param name="viewer">Decides who "me" is, and which filters exist: clients cannot search on what they are not shown.</param>
        public static Filter Parse(string? query, TicketViewer viewer, DateOnly today)
        {
            if (string.IsNullOrWhiteSpace(query)) return a => true;
            if (query.Length > MaxLength) throw new InvalidValueException($"The search is too long. Use at most {MaxLength} characters.");

            var tokens = Token.Matches(query).Select(a => a.Value).ToList();
            if (tokens.Contains("\"")) throw new InvalidValueException("A quote is opened but not closed.");
            return new Parser(tokens, viewer, today).Parse();
        }

        // Nested, because every public class in this project is registered for dependency injection at startup.
        private sealed class Parser
        {
            private readonly List<string> _tokens;
            private readonly TicketViewer _viewer;
            private readonly DateOnly _today;
            private int _position;
            private int _wordCount;

            public Parser(List<string> tokens, TicketViewer viewer, DateOnly today) => (_tokens, _viewer, _today) = (tokens, viewer, today);

            private string? Next => _position < _tokens.Count ? _tokens[_position] : null;

            private bool Skip(string token)
            {
                if (Next != token) return false;
                _position++;
                return true;
            }

            public Filter Parse()
            {
                var filter = ReadAlternatives();
                if (Next != null) throw new InvalidValueException("There is a \")\" without a \"(\" before it.");
                return filter;
            }

            private Filter ReadAlternatives()
            {
                var filter = ReadTerms();
                while (Skip("OR")) filter = filter.Or(ReadTerms());
                return filter;
            }

            private Filter ReadTerms()
            {
                var filter = ReadTerm();
                while (Next is not (null or ")" or "OR"))
                {
                    Skip("AND");
                    filter = filter.And(ReadTerm());
                }
                return filter;
            }

            private Filter ReadTerm()
            {
                if (Next is null or ")" or "OR" or "AND")
                    throw new InvalidValueException("Something is missing next to an AND, an OR or a bracket.");

                var word = _tokens[_position++];
                if (word is "(" or "-(")
                {
                    var group = ReadAlternatives();
                    if (!Skip(")")) throw new InvalidValueException("A \"(\" is opened but not closed.");
                    return word == "(" ? group : group.Not();
                }

                var isExcluded = word.Length > 1 && word[0] == '-';
                if (isExcluded) word = word[1..];

                var field = FieldTerm.Match(word);
                var filter = field.Success ? ReadField(field.Groups[1].Value.ToLowerInvariant(), field.Groups[2].Value) : ReadText(word);
                return isExcluded ? filter.Not() : filter;
            }

            private Filter ReadText(string word)
            {
                if (++_wordCount > MaxWords)
                    throw new InvalidValueException($"Use at most {MaxWords} words, or put them in quotes to look for that exact text.");
                return TicketRules.HasText(Unquote(word), _viewer);
            }

            private Filter ReadField(string field, string values)
            {
                var filters = FieldValue.Matches(values).Select(a => Unquote(a.Value)).Where(a => a != "").Select(a => HasValue(field, a)).ToList();
                if (filters.Count == 0) throw new InvalidValueException($"Add a value after \"{field}:\".");
                return filters.Aggregate((a, b) => a.Or(b));
            }

            private static string Unquote(string text) => QuotedText.Replace(text, a => a.Groups[1].Value.Replace("\"\"", "\"")).Trim();

            private Filter HasValue(string field, string value)
            {
                var name = value.ToLowerInvariant();
                switch (field)
                {
                    case "status":
                        var status = ReadOption<TicketStatus>(field, value);
                        return a => a.Status == status;
                    case "priority":
                        var priority = ReadOption<TicketPriority>(field, value);
                        return a => a.Priority == priority;
                    case "type":
                        return a => a.FeedbackType.Type.ToLower() == name;
                    case "raised-by":
                        if (name == "me") return a => a.UserId == _viewer.UserId;
                        return a => a.User.FullName.ToLower() == name;
                    case "raised":
                    {
                        var (from, to) = ReadTimes(value);
                        return a => a.CreatedDate >= from && a.CreatedDate <= to;
                    }
                    case "updated":
                    {
                        var (from, to) = ReadTimes(value);
                        // Clients must not find out about activity they are not shown.
                        if (!_viewer.IsAdmin) return a => a.ClientUpdatedDate >= from && a.ClientUpdatedDate <= to;
                        return a => a.ModifiedDate >= from && a.ModifiedDate <= to;
                    }
                    case "client" when _viewer.IsAdmin:
                        return a => a.User.RegistrationRequest.Client.Name.ToLower() == name || a.User.RegistrationRequest.Client.Code.ToLower() == name;
                    case "application" when _viewer.IsAdmin:
                        return a => a.Application.Name.ToLower() == name || a.Application.ShortName.ToLower() == name;
                    case "assignee" when _viewer.IsAdmin:
                        if (name == "none") return a => a.AssignedToId == null;
                        if (name == "me") return a => a.AssignedToId == _viewer.UserId;
                        return a => a.AssignedTo != null && a.AssignedTo.FullName.ToLower() == name;
                    case "due" when _viewer.IsAdmin:
                    {
                        if (name == "none") return a => a.DueDate == null;
                        var (from, to) = ReadDates(value);
                        return a => a.DueDate != null && a.DueDate >= from && a.DueDate <= to;
                    }
                    case "is" when _viewer.IsAdmin:
                        if (name == "overdue") return TicketRules.OverdueOn(_today);
                        if (name.Replace(' ', '-') == "due-soon") return TicketRules.DueSoonOn(_today);
                        throw new InvalidValueException($"\"{value}\" cannot be used with \"is:\". Use is:overdue or is:due-soon.");
                    default:
                        var fields = "status, priority, type, raised-by, raised, updated" + (_viewer.IsAdmin ? ", client, application, assignee, due, is" : "");
                        throw new InvalidValueException($"There is no filter called \"{field}\". Use {fields}, or put the text in quotes to look for it in tickets.");
                }
            }

            private static T ReadOption<T>(string field, string value) where T : struct, Enum
            {
                var name = value.Replace("-", "").Replace(" ", "");
                foreach (var option in Enum.GetValues<T>())
                    if (option.ToString().Equals(name, StringComparison.OrdinalIgnoreCase)) return option;
                throw new InvalidValueException($"\"{value}\" is not a {field}. Use {string.Join(", ", Enum.GetNames<T>())}.");
            }

            private (DateTime From, DateTime To) ReadTimes(string value)
            {
                var (from, to) = ReadDates(value);
                return (from.ToDateTime(TimeOnly.MinValue), to.ToDateTime(TimeOnly.MaxValue));
            }

            /// <summary>Reads a day, "&gt;=day" and the like, or "day..day". Both ends are included.</summary>
            private (DateOnly From, DateOnly To) ReadDates(string value)
            {
                if (value.Split("..") is [var first, var last]) return (ReadDate(first), ReadDate(last));
                if (value.StartsWith(">=")) return (ReadDate(value[2..]), DateOnly.MaxValue);
                if (value.StartsWith("<=")) return (DateOnly.MinValue, ReadDate(value[2..]));
                if (value.StartsWith('>')) return (ReadDate(value[1..]).AddDays(1), DateOnly.MaxValue);
                if (value.StartsWith('<')) return (DateOnly.MinValue, ReadDate(value[1..]).AddDays(-1));
                var date = ReadDate(value);
                return (date, date);
            }

            private DateOnly ReadDate(string value)
            {
                var relative = RelativeDate.Match(value);
                if (relative.Success)
                    return relative.Groups[1].Success ? _today.AddDays(int.Parse(relative.Groups[1].Value, CultureInfo.InvariantCulture)) : _today;
                if (DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) && date.Year is > 1 and < 9999)
                    return date;
                throw new InvalidValueException($"\"{value}\" is not a date. Use a day such as 2026-12-31, today or today-7d.");
            }
        }
    }
}
