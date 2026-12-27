using FeedbackHub.Domain.Helpers;

namespace FeedbackHub.Tests
{
    public class HtmlTextTests
    {
        [Theory]
        [InlineData(null, "")]
        [InlineData("<p></p>", "")]
        [InlineData("Plain text", "Plain text")]
        [InlineData("<p>One</p><p>Two<br>three</p>", "One Two three")]
        [InlineData("<ul><li>a</li>\n<li>b</li></ul>", "a b")]
        [InlineData("log<strong>in</strong> <span style=\"color: red\">now</span>", "login now")]
        [InlineData("Tom &amp; Jerry&nbsp;&lt;b&gt;", "Tom & Jerry <b>")]
        [InlineData("a < b and c > d", "a < b and c > d")]
        [InlineData("x<!-- hidden --><style>p { color: red }</style>y", "x y")]
        [InlineData("see <img src=\"data:image/png;base64,AAAA\"> here", "see here")]
        public void Keeps_only_the_words(string? html, string expected) => Assert.Equal(expected, HtmlText.ToPlainText(html));

        [Fact(Timeout = 5000)]
        public async Task Odd_input_does_not_take_long() =>
            await Task.Run(() => HtmlText.ToPlainText(string.Concat(Enumerable.Repeat("<a <!-- <style>", 50_000))));
    }
}
