using System.ComponentModel.DataAnnotations;

namespace InstagramClone.ViewModels.Post;

public class EditPostViewModel
{
    public int Id { get; set; }

    [StringLength(2200)]
    [Required]
    public string Caption { get; set; } = string.Empty;
}