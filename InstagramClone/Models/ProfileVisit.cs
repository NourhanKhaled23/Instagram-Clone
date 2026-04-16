namespace InstagramClone.Models
{
    public class ProfileVisit
    {
        public int Id { get; set; }
        public string ProfileId { get; set; }
        public string VisitorId { get; set; }
        public DateTime VisitedAt { get; set; }
        public ApplicationUser UserProfile { get; set; }
        public ApplicationUser UserVisitor { get; set; }
    }
}
