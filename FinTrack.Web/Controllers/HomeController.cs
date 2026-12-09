using System.Diagnostics;
using FinTrack.Shared.Enums;
using FinTrack.Web.Formatting;
using FinTrack.Web.Resources;
using FinTrack.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace FinTrack.Web.Controllers
{
    // Úvodní stránka a chybová stránka
    public class HomeController : Controller
    {
        private readonly IStringLocalizer<Language> _localizer;

        public HomeController(IStringLocalizer<Language> localizer)
        {
            _localizer = localizer;
        }

        public IActionResult Index()
        {
            // TODO: nahradit daty ze služby
            var month = new DateOnly(2026, 12, 1);
            var balanceDays = new[] { 1, 2, 3, 4, 5, 6, 8 };
            var monthsBack = Enumerable.Range(0, 6).Select(i => month.AddMonths(i - 5)).ToList();

            var model = new DashboardViewModel
            {
                SelectedMonth = month,
                AvailableMonths = [month, month.AddMonths(-1), month.AddMonths(-2)],
                TotalBalance = 48250.00m,
                MonthIncome = 62000.00m,
                MonthExpense = 13750.00m,
                BalanceChart = new ChartSeriesViewModel
                {
                    Labels = balanceDays.Select(d => CzechFormat.ShortDate(new DateOnly(2026, 12, d))).ToList(),
                    Datasets =
                    [
                        new ChartDatasetViewModel
                        {
                            Label = _localizer["LBL_TOTAL_BALANCE"],
                            Values = [40100m, 41900m, 41600m, 44300m, 43800m, 46100m, 48250m]
                        }
                    ]
                },
                CashFlowChart = new ChartSeriesViewModel
                {
                    Labels = monthsBack.Select(CzechFormat.MonthShort).ToList(),
                    Datasets =
                    [
                        new ChartDatasetViewModel
                        {
                            Label = _localizer["LBL_INCOME"],
                            Values = [42000m, 42000m, 45500m, 42000m, 48200m, 62000m]
                        },
                        new ChartDatasetViewModel
                        {
                            Label = _localizer["LBL_EXPENSES"],
                            Values = [31200m, 35800m, 29400m, 33100m, 38900m, 13750m]
                        }
                    ]
                },
                RecentTransactions =
                [
                    new TransactionRowViewModel { Title = "Albert", CategoryName = "Jídlo", CategoryIcon = "bi-cart3", Date = new DateOnly(2026, 12, 8), Amount = 642.00m, Type = TransactionType.Expense },
                    new TransactionRowViewModel { Title = "Výplata", CategoryName = "Příjem", CategoryIcon = "bi-cash-stack", Date = new DateOnly(2026, 12, 5), Amount = 42000.00m, Type = TransactionType.Income },
                    new TransactionRowViewModel { Title = "Spotify", CategoryName = "Zábava", CategoryIcon = "bi-music-note-beamed", Date = new DateOnly(2026, 12, 3), Amount = 169.00m, Type = TransactionType.Expense },
                    new TransactionRowViewModel { Title = "České dráhy", CategoryName = "Doprava", CategoryIcon = "bi-train-front", Date = new DateOnly(2026, 12, 2), Amount = 290.00m, Type = TransactionType.Expense }
                ],
                Budgets =
                [
                    new BudgetProgressViewModel { CategoryName = "Jídlo", Spent = 2880m, Limit = 4000m, Percent = 72, Remaining = 1120m },
                    new BudgetProgressViewModel { CategoryName = "Zábava", Spent = 960m, Limit = 1000m, Percent = 96, Remaining = 40m },
                    new BudgetProgressViewModel { CategoryName = "Doprava", Spent = 1240m, Limit = 1000m, Percent = 124, Exceeded = 240m, IsOverBudget = true }
                ]
            };

            return View(model);
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
