using System.ComponentModel.DataAnnotations;

namespace IT3047C_FinalProject.Models
{
    public class Platform
    {
        public int PlatformId { get; set; }

        [Required, StringLength(100)]
        public string PlatformName { get; set; } = string.Empty;

        public List<GamePlatform> GamePlatforms { get; set; } = new();
    }
}
