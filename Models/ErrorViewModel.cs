namespace Mission07_Mitton.Models
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        // Show request id only when one exists for troubleshooting.
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
