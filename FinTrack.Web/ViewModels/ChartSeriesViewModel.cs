namespace FinTrack.Web.ViewModels
{
    // Data pro graf Chart.js (popisky osy X + jedna nebo více řad)
    public class ChartSeriesViewModel
    {
        public IReadOnlyList<string> Labels { get; init; } = [];

        public IReadOnlyList<ChartDatasetViewModel> Datasets { get; init; } = [];
    }

    public class ChartDatasetViewModel
    {
        public string Label { get; init; } = string.Empty;

        public IReadOnlyList<decimal> Values { get; init; } = [];
    }
}
