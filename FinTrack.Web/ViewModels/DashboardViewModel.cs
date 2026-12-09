namespace FinTrack.Web.ViewModels
{
    // Data stránky Přehled
    public class DashboardViewModel
    {
        public DateOnly SelectedMonth { get; init; }

        public IReadOnlyList<DateOnly> AvailableMonths { get; init; } = [];

        public decimal TotalBalance { get; init; }

        public decimal MonthIncome { get; init; }

        public decimal MonthExpense { get; init; }

        public ChartSeriesViewModel BalanceChart { get; init; } = new();

        public ChartSeriesViewModel CashFlowChart { get; init; } = new();

        public IReadOnlyList<TransactionRowViewModel> RecentTransactions { get; init; } = [];

        public IReadOnlyList<BudgetProgressViewModel> Budgets { get; init; } = [];
    }
}
