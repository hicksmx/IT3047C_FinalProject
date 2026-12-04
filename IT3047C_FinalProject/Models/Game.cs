using System.ComponentModel.DataAnnotations;

namespace IT3047C_FinalProject.Models
{
    public class Game
    {
        public int GameId { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime ReleaseDate { get; set; }

        public List<GamePlatform> GamePlatforms { get; set; } = new();
        public List<GameGenre> GameGenres { get; set; } = new();
        public List<Review> Reviews { get; set; } = new();
    }
}
