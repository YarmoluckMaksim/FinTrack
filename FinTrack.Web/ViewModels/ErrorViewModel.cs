namespace FinTrack.Web.ViewModels
{
    // Model chybové stránky
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
