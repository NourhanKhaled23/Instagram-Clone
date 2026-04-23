namespace InstagramClone.ViewModels;

public class HomeFeedViewModel
{
    public List<HomeStoryViewModel> Stories { get; set; } = new();
    public List<HomePostItemViewModel> Posts { get; set; } = new();
    public List<SuggestedUserViewModel> SuggestedUsers { get; set; } = new();
}
