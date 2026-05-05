


namespace GAME_ZONE.Services
{
    public class CategoriesService : ICategoriesService
    {
        private readonly AppDbContext _context;

        public CategoriesService(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<SelectListItem> GetSelectLists()
        {
            return _context.Categorias.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name });
        }
    }
}
