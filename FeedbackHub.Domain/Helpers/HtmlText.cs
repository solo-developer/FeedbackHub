using System.Net;
using System.Text.RegularExpressions;

namespace FeedbackHub.Domain.Helpers
{
    public static class HtmlText
    {
        // NonBacktracking keeps odd or very long input from taking long.
        private const RegexOptions Options = RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.NonBacktracking;

        private static readonly Regex Hidden = new("<!--.*?-->|<style[^>]*>.*?</style>|<script[^>]*>.*?</script>", Options);
        // These can sit inside a word, so they leave no space behind.
        private static readonly Regex InlineTag = new("</?(a|b|code|del|em|font|i|ins|mark|s|small|span|strike|strong|sub|sup|u)(\\s[^>]*)?>", Options);
        private static readonly Regex OtherTag = new("</?[a-z][^>]*>", Options);
        private static readonly Regex Spaces = new("\\s+", Options);

        /// <summary>The words of a formatted text, for searching. Not for display.</summary>
        public static string ToPlainText(string? html)
        {
            if (string.IsNullOrWhiteSpace(html)) return "";
            var text = Hidden.Replace(html, " ");
            text = InlineTag.Replace(text, "");
            text = OtherTag.Replace(text, " ");
            return Spaces.Replace(WebUtility.HtmlDecode(text), " ").Trim();
        }
    }
}
