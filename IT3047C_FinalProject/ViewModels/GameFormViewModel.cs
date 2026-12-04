using System.ComponentModel.DataAnnotations;

namespace IT3047C_FinalProject.ViewModels
{
    // One checkbox in the platform / genre lists
    public class CheckItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool Selected { get; set; }
    }

    // Used by the Add Game and Edit Game forms
    public class GameFormViewModel
    {
        public int GameId { get; set; }

        [Required(ErrorMessage = "Please enter the game's title.")]
        [StringLength(200, ErrorMessage = "The title can be at most 200 characters.")]
        public string? Title { get; set; }

        [Required(ErrorMessage = "Please enter the release date.")]
        [DataType(DataType.Date)]
        [Display(Name = "Release date")]
        public DateTime? ReleaseDate { get; set; }

        public List<CheckItem> Platforms { get; set; } = new();
        public List<CheckItem> Genres { get; set; } = new();
    }
}
