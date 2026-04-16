namespace InstagramClone.ViewModels;

public class HomeFeedViewModel
{
    public List<HomeStoryViewModel> Stories { get; set; } = new();
    public List<HomePostItemViewModel> Posts { get; set; } = new();
    public List<SuggestedUserViewModel> SuggestedUsers { get; set; } = new();
}

public class SuggestedUserViewModel
{
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public string? ProfilePictureUrl { get; set; }
}
