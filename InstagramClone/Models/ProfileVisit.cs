namespace InstagramClone.Models
{
    public class ProfileVisit
    {
        public int Id { get; set; }
        public string ProfileId { get; set; } = null!;
        public string VisitorId { get; set; } = null!;
        public DateTime VisitedAt { get; set; }
        public ApplicationUser UserProfile { get; set; } = null!;
        public ApplicationUser UserVisitor { get; set; } = null!;
    }
}
