namespace InstagramClone.ViewModels.Post;

public class PostDetailsViewModel
{
    public int Id { get; set; }
    public string? Caption { get; set; }
    public string MediaUrl { get; set; } = string.Empty;
    public MediaType MediaType { get; set; }
    public string OwnerId { get; set; } = string.Empty;
    public string OwnerUserName { get; set; } = string.Empty;
    public string? OwnerProfilePictureUrl { get; set; }
    public int LikesCount { get; set; }
    public List<LikedUserViewModel> LikedUsers { get; set; } = new();
    public List<PostCommentViewModel> Comments { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}
