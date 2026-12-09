using FinTrack.Shared.Enums;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FinTrack.Web.Formatting
{
    // HTML helpery pro částky a data ve View
    public static class FormatHtmlHelperExtensions
    {
        // Částka transakce: příjem "+" zeleně, výdaj "−" barvou textu
        public static IHtmlContent Money(this IHtmlHelper html, decimal amount, TransactionType type)
        {
            var css = CzechFormat.IsIncome(type) ? "money money-positive" : "money";
            return Span(css, CzechFormat.Sign(type) + CzechFormat.Amount(amount));
        }

        // Neutrální částka (zůstatek apod.); záporná dostane "−"
        public static IHtmlContent Money(this IHtmlHelper html, decimal amount)
            => Span("money", CzechFormat.Sign(amount) + CzechFormat.Amount(amount));

        // Velké číslo: haléře a měna světlejší ("48 250,|00 Kč")
        public static IHtmlContent MoneyHero(this IHtmlHelper html, decimal amount)
        {
            var text = CzechFormat.Sign(amount) + CzechFormat.Amount(amount);
            var comma = text.LastIndexOf(',');
            var content = new HtmlContentBuilder();
            content.AppendHtml("<span class=\"money money-hero\">");
            content.Append(text[..(comma + 1)]);
            content.AppendHtml("<span class=\"money-fraction\">");
            content.Append(text[(comma + 1)..]);
            content.AppendHtml("</span></span>");
            return content;
        }

        // Částka jako text (např. do lokalizovaných vět)
        public static string MoneyText(this IHtmlHelper html, decimal amount, bool decimals = true, bool currency = true)
            => CzechFormat.Sign(amount) + CzechFormat.Amount(amount, decimals, currency);

        // Částka se znaménkem podle typu jako text
        public static string MoneyText(this IHtmlHelper html, decimal amount, TransactionType type)
            => CzechFormat.Sign(type) + CzechFormat.Amount(amount);

        public static IHtmlContent Date(this IHtmlHelper html, DateOnly date)
            => Time(date, CzechFormat.Date(date));

        public static IHtmlContent ShortDate(this IHtmlHelper html, DateOnly date)
            => Time(date, CzechFormat.ShortDate(date));

        public static string Month(this IHtmlHelper html, DateOnly month) => CzechFormat.Month(month);

        public static string Percent(this IHtmlHelper html, int value) => CzechFormat.Percent(value);

        private static IHtmlContent Span(string css, string text)
        {
            var tag = new TagBuilder("span");
            tag.AddCssClass(css);
            tag.InnerHtml.Append(text);
            return tag;
        }

        private static IHtmlContent Time(DateOnly date, string text)
        {
            var tag = new TagBuilder("time");
            tag.Attributes["datetime"] = date.ToString("yyyy-MM-dd");
            tag.InnerHtml.Append(text);
            return tag;
        }
    }
}
