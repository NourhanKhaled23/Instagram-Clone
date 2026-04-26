namespace InstagramClone.ViewModels.Account;

public class ReelViewModel
{
    public int Id { get; set; }
    public string MediaUrl { get; set; } = string.Empty;
    public string? Caption { get; set; }

    public string UserName { get; set; } = string.Empty;
    public string? ProfilePicture { get; set; }
}