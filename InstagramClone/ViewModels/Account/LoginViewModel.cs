using Microsoft.AspNetCore.Authentication;
using System.ComponentModel.DataAnnotations;

namespace InstagramClone.ViewModels.Account
{

    public class LoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Remember Me")]
        public bool RememberMe { get; set; }

        // third party login provider
        public IEnumerable<AuthenticationScheme>? Schemes { get; set; } = new List<AuthenticationScheme>();
    }
}
