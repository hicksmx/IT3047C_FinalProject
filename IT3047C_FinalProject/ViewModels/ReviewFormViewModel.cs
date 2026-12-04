using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace IT3047C_FinalProject.ViewModels
{
    // Used by the Add Review form. The game comes from the page the reviewer clicked
    // "Add review" on, so GameId is a hidden field (the reviewer never types a game).
    public class ReviewFormViewModel
    {
        public int GameId { get; set; }
        public string GameTitle { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a username.")]
        [StringLength(50, ErrorMessage = "The username can be at most 50 characters.")]
        public string? Username { get; set; }

        [Required(ErrorMessage = "Please choose a score from 1 to 10.")]
        [Range(1, 10, ErrorMessage = "The score must be between 1 and 10.")]
        public int? Score { get; set; }

        [Required(ErrorMessage = "Please write your review.")]
        [StringLength(4000, ErrorMessage = "The review can be at most 4000 characters.")]
        [Display(Name = "Review")]
        public string? ReviewText { get; set; }

        // The dropdown value: a PlatformId, or the word "other"
        [Required(ErrorMessage = "Please choose the platform you played on.")]
        [Display(Name = "Platform played on")]
        public string? PlatformChoice { get; set; }

        [StringLength(100, ErrorMessage = "The platform can be at most 100 characters.")]
        [Display(Name = "Other platform")]
        public string? OtherPlatform { get; set; }

        public List<SelectListItem> PlatformOptions { get; set; } = new();
    }
}
