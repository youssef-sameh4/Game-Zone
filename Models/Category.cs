namespace GAME_ZONE.Models
{
    public class Category : BaseEntity
    {

        public List<Game> Games { get; set; } = new List<Game>();


    }
}
