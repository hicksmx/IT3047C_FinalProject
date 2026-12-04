namespace IT3047C_FinalProject.Models
{
    // Junction table: Games <-> Platforms (composite key set in the DbContext)
    public class GamePlatform
    {
        public int GameId { get; set; }
        public Game Game { get; set; } = null!;

        public int PlatformId { get; set; }
        public Platform Platform { get; set; } = null!;
    }
}
