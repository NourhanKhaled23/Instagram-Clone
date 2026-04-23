namespace InstagramClone.ViewModels.Post
{
    public class PostReportViewModel
    {
        public int? Id { get; set; }
        public int PostId { get; set; }
        public string? ReporterId { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int? ReportCount { get; set; }
    }
}
