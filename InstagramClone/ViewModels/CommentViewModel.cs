namespace InstagramClone.ViewModels;

public class CommentViewModel
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty; 
    public string UserName { get; set; } = string.Empty;
    public string? FullName { get; set; } 
    public string? UserProfilePictureUrl { get; set; }
    public string Content { get; set; } = string.Empty;
    public string CreatedAtText { get; set; } = string.Empty;
}
