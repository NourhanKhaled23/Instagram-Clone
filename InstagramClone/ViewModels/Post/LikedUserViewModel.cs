namespace InstagramClone.ViewModels.Post;

public class LikedUserViewModel
{
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public bool IsVerified { get; set; }

    public string? ProfilePictureUrl { get; set; }
}
