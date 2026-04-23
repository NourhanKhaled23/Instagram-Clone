namespace InstagramClone.ViewModels.Account
{
    public class AdminDashboardViewModel
    {
        public string UserName { get; set; } = string.Empty;
        public string? FullName { get; set; }
        public string? Bio { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public DateTime CreatedAt { get; set; }

        public int TotalUsers { get; set; }
        public int TotalPosts { get; set; }
        public int TotalReports { get; set; }

        public List<PostReportViewModel> Reports { get; set; } = new();
        public List<AdminUserViewModel> Admins { get; set; } = new();
    }
}
