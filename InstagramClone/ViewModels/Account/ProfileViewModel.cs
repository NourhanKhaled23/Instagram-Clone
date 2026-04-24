namespace InstagramClone.ViewModels.Account
{
    public class ProfileViewModel
    {
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string? FullName { get; set; }
        public string? Bio { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public DateTime CreatedAt { get; set; }

        public int PostsCount { get; set; }
        public int FollowersCount { get; set; }
        public int FollowingCount { get; set; }
        public bool IsVerified { get; set; }

        // Follow status properties
        public bool IsFollowingByCurrentUser { get; set; }
        public bool IsFollowedByCurrentUser { get; set; }
        public bool HasPendingRequest { get; set; }
        public bool IsPrivate { get; set; }
        
        // Block properties
        public bool IsBlockedByCurrentUser { get; set; }
        public bool HasBlockedCurrentUser { get; set; }

        public List<ProfilePostItemViewModel> Posts { get; set; } = [];
        public List<ProfilePostItemViewModel> Reels { get; set; } = [];
    }

    public class ProfilePostItemViewModel
    {
        public int Id { get; set; }
        public string MediaUrl { get; set; } = string.Empty;
        public bool IsVideo { get; set; }
        public string? Caption { get; set; }
        public int LikesCount { get; set; }
        public int CommentsCount { get; set; }
    }
}
