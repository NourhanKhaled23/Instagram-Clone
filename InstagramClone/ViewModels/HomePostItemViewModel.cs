namespace InstagramClone.ViewModels;

public class HomePostItemViewModel
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty; // Added this
    public string UserName { get; set; } = string.Empty;
    public string UserInitial { get; set; } = "U";
    public string? UserProfilePictureUrl { get; set; } // Added this
    public string MediaUrl { get; set; } = string.Empty;
    public bool IsImage { get; set; }
    public bool IsVideo { get; set; }
    public string? Caption { get; set; }
    public string CreatedAtText { get; set; } = string.Empty;
    public int LikeCount { get; set; }
    public int CommentCount { get; set; } // Added this
    public bool IsLikedByCurrentUser { get; set; }
    public List<CommentViewModel> Comments { get; set; } = [];
}

public class CommentViewModel
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty; // Added this
    public string UserName { get; set; } = string.Empty;
    public string? FullName { get; set; } // Added this
    public string? UserProfilePictureUrl { get; set; } // Added this
    public string Content { get; set; } = string.Empty;
    public string CreatedAtText { get; set; } = string.Empty;
}
