using FinTrack.Shared.Enums;

namespace FinTrack.Web.ViewModels
{
    // Řádek seznamu transakcí
    public class TransactionRowViewModel
    {
        public string Title { get; init; } = string.Empty;

        public string CategoryName { get; init; } = string.Empty;

        // Třída ikony Bootstrap Icons, např. "bi-cart3"
        public string CategoryIcon { get; init; } = "bi-tag";

        public DateOnly Date { get; init; }

        // Kladná částka; znaménko určuje Type
        public decimal Amount { get; init; }

        public TransactionType Type { get; init; }
    }
}
