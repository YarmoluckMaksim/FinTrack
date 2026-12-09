using System.Globalization;
using FinTrack.Shared.Enums;

namespace FinTrack.Web.Formatting
{
    // Formátování částek a dat pro cs-CZ (pouze prezentace, žádná logika)
    public static class CzechFormat
    {
        public static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("cs-CZ");

        private const string Nbsp = " ";
        private const string Minus = "−";
        private const string Currency = "Kč";

        // "12 345,00 Kč" (bez znaménka)
        public static string Amount(decimal value, bool decimals = true, bool currency = true)
        {
            var number = Math.Abs(value).ToString(decimals ? "N2" : "N0", Culture);
            return currency ? number + Nbsp + Currency : number;
        }

        // Znaménko podle typu pohybu: příjem "+", výdaj "−"
        public static string Sign(TransactionType type) =>
            type is TransactionType.Income or TransactionType.TransferIn ? "+" : Minus;

        // Znaménko čísla: jen záporné hodnoty dostanou "−"
        public static string Sign(decimal value) => value < 0 ? Minus : string.Empty;

        public static bool IsIncome(TransactionType type) =>
            type is TransactionType.Income or TransactionType.TransferIn;

        // "8. 12. 2026"
        public static string Date(DateOnly date) => date.ToString("d'. 'M'. 'yyyy", Culture);

        // "8. 12."
        public static string ShortDate(DateOnly date) => date.ToString("d'. 'M'.'", Culture);

        // "Prosinec 2026"
        public static string Month(DateOnly month)
        {
            var name = Culture.DateTimeFormat.GetMonthName(month.Month);
            return string.Concat(name[..1].ToUpper(Culture), name[1..], " ", month.Year.ToString(Culture));
        }

        // "pro"
        public static string MonthShort(DateOnly month) =>
            Culture.DateTimeFormat.GetAbbreviatedMonthName(month.Month);

        // "72 %"
        public static string Percent(int value) => value.ToString(Culture) + Nbsp + "%";
    }
}
