namespace FinTrack.Web.ViewModels
{
    // Čerpání rozpočtu kategorie (hodnoty dodává služba, View jen zobrazuje)
    public class BudgetProgressViewModel
    {
        public string CategoryName { get; init; } = string.Empty;

        public decimal Spent { get; init; }

        public decimal Limit { get; init; }

        public int Percent { get; init; }

        // Zbývá (při překročení 0)
        public decimal Remaining { get; init; }

        // O kolik je rozpočet překročen (jinak 0)
        public decimal Exceeded { get; init; }

        public bool IsOverBudget { get; init; }

        // Šířka pruhu omezená na 100 %
        public int BarPercent => Math.Clamp(Percent, 0, 100);
    }
}
