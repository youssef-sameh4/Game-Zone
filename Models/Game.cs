

namespace GAME_ZONE.Models
{
    public class Game : BaseEntity
    {

        [MaxLength(2250)]
        public string Description { get; set; } = string.Empty;
        [MaxLength(500)]
        public string Cover { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public Category Categorie { get; set; } = default!;
        public ICollection<GameDevice> GameDevices { get; set; } = new List<GameDevice>();
    }
}
