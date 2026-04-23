namespace InstagramClone.Models
{
    public class PostReport
    {
        public int Id { get; set; }
        public string ReporterId { get; set; } = string.Empty;
        public int PostId { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Post Post { get; set; } = null!;
        public ApplicationUser Reporter { get; set; } = null!;

    }
}
