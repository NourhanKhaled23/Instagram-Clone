using Microsoft.AspNetCore.Http;

namespace InstagramClone.ViewModels.Account
{
    public class EditProfileViewModel
    {
        public string? FullName { get; set; }
        public string? Bio { get; set; }
        public string? Gender { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public IFormFile? ProfileImage { get; set; }
    }
}