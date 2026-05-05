

namespace GAME_ZONE.Services
{
    public class GamesService : IGamesService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly string _imagesPath;
        public GamesService(AppDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
            var folderPath = FileSettings.ImagesPath.TrimStart('/');
            _imagesPath = Path.Combine(_webHostEnvironment.WebRootPath, folderPath);
        }

        public IEnumerable<Game> GetAll()
        {
            return _context.Games
                .Include(c => c.Categorie)
                .Include(d => d.GameDevices)
                .ThenInclude(d => d.Device)
                .AsNoTracking().ToList();
        }
        public Game? GetById(int id)
        {
            return _context.Games
               .Include(c => c.Categorie)
               .Include(d => d.GameDevices)
               .ThenInclude(d => d.Device)
               .AsNoTracking().FirstOrDefault(g=>g.Id == id);
        }
        public async Task Create(CreateGameFromViewModel model)
        {
            var coverName = await SaveCover(model.Cover);
            var game = new Game()
            {
                Name = model.Name,
                Description = model.Description,
                Cover = coverName,
                CategoryId = model.CategoryId,
                GameDevices = model.SelectedDevices.Select(d => new GameDevice { DeviceId = d }).ToList()

            };
            _context.Add(game);
            _context.SaveChanges();
        }

       

       

        private async Task<string> SaveCover(IFormFile cover)
        {
            var coverName = $"{Guid.NewGuid()}{Path.GetExtension(cover.FileName)}";

            var path = Path.Combine(_imagesPath, coverName);
            if (!Directory.Exists(_imagesPath))
            {
                Directory.CreateDirectory(_imagesPath);
            }

            using var stream = File.Create(path);
            await cover.CopyToAsync(stream);
            return coverName;
        }

        public async Task<Game?> Update(EditGameFormViewModel model)
        {
            var game = _context.Games
             .Include(g => g.GameDevices)
             .SingleOrDefault(g => g.Id == model.Id);

            if (game is null)
                return null;

            var hasNewCover = model.Cover is not null;
            var oldCover = game.Cover;

            game.Name = model.Name;
            game.Description = model.Description;
            game.CategoryId = model.CategoryId;
            game.GameDevices = model.SelectedDevices.Select(d => new GameDevice { DeviceId = d }).ToList();

            if (hasNewCover)
            {
                game.Cover = await SaveCover(model.Cover!);
            }

            var effectedRows = _context.SaveChanges();

            if (effectedRows > 0)
            {
                if (hasNewCover)
                {
                    var cover = Path.Combine(_imagesPath, oldCover);
                    File.Delete(cover);
                }

                return game;
            }
            else
            {
                var cover = Path.Combine(_imagesPath, game.Cover);
                File.Delete(cover);

                return null;
            }
        }

        public bool Delete(int id)
        {
            var isDeleted = false;
            var game = _context.Games.Find(id);
            if(game is null)
            {
                return isDeleted;
            }
            _context.Games.Remove(game);
            var effectedRows = _context.SaveChanges();
            if(effectedRows>0)
            {
                isDeleted = true;

                var cover = Path.Combine(_imagesPath, game.Cover);
                File.Delete(cover);
            }
            return isDeleted;
        }
    }
}
