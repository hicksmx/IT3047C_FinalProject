using System.ComponentModel.DataAnnotations;

namespace IT3047C_FinalProject.Models
{
    public class Genre
    {
        public int GenreId { get; set; }

        [Required, StringLength(100)]
        public string GenreName { get; set; } = string.Empty;

        public List<GameGenre> GameGenres { get; set; } = new();
    }
}
