

namespace GAME_ZONE.Services
{
    public interface ICategoriesService
    {
        IEnumerable<SelectListItem> GetSelectLists();
    }
}