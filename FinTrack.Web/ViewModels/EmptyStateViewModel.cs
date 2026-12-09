namespace FinTrack.Web.ViewModels
{
    // Prázdný stav: ikona + nadpis + jedno CTA (texty už lokalizované)
    public class EmptyStateViewModel
    {
        public string Icon { get; init; } = "bi-inbox";

        public string Headline { get; init; } = string.Empty;

        public string? ActionText { get; init; }

        public string? ActionUrl { get; init; }
    }
}
