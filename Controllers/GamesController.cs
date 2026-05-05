using System.Threading.Tasks;

namespace GAME_ZONE.Controllers
{
    public class GamesController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ICategoriesService _categoriesService;
        private readonly IDevicesService _devicesService;
        private readonly IGamesService _gamesService;
        public GamesController(AppDbContext context,
            ICategoriesService categoriesService = null,
            IDevicesService devicesService = null, IGamesService gamesService = null)
        {
            _context = context;
            _categoriesService = categoriesService;
            _devicesService = devicesService;
            this._gamesService = gamesService;
        }

        public IActionResult Index()
        {
            var games = _gamesService.GetAll();
            return View(games);
        }

        public IActionResult Details(int id)
        {
            var game=_gamesService.GetById(id);
            if(game is null)
            {
                return NotFound();
            }
            return View(game);
           
        }

       

        [HttpGet]
        public IActionResult Create()
        {
            CreateGameFromViewModel viewModel = new CreateGameFromViewModel()
            {

                Categories = _categoriesService.GetSelectLists(),
                Devices = _devicesService.GetDevices()
            };

            return View("Create", viewModel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateGameFromViewModel viewModel)
        {


            if (!ModelState.IsValid)
            {
                viewModel.Categories = _categoriesService.GetSelectLists();
                viewModel.Devices = _devicesService.GetDevices();
                return View(viewModel);
            }
            await _gamesService.Create(viewModel);
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Edit(int id)
        {
            var game = _gamesService.GetById(id);

            if (game is null)
                return NotFound();

            EditGameFormViewModel viewModel = new()
            {
                Id = id,
                Name = game.Name,
                Description = game.Description,
                CategoryId = game.CategoryId,
                SelectedDevices = game.GameDevices.Select(d => d.DeviceId).ToList(),
                Categories = _categoriesService.GetSelectLists(),
                Devices = _devicesService.GetDevices(),
                CurrentCover = game.Cover
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditGameFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = _categoriesService.GetSelectLists();
                model.Devices = _devicesService.GetDevices();
                return View(model);
            }

            var game = await _gamesService.Update(model);

            if (game is null)
                return BadRequest();

            return RedirectToAction(nameof(Index));
        }
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            
           var isdeleted= _gamesService.Delete(id);
            return isdeleted ? Ok() : BadRequest();
        }
    }


}
