namespace InstagramClone.ViewModels.Account;

public class ProfilePostItemViewModel
{
    public int Id { get; set; }
    public string MediaUrl { get; set; } = string.Empty;
    public bool IsVideo { get; set; }
    public string? Caption { get; set; }
    public int LikesCount { get; set; }
    public int CommentsCount { get; set; }
}