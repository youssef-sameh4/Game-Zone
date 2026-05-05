

namespace GAME_ZONE.ViewModel
{
    public class CreateGameFromViewModel: GameFormViewModel
    {
   
        [AllowedExtensions(FileSettings.AllowedExtensions), MaxFileSizeAttribute(FileSettings.MaxFileSizeInBytes)]
        public IFormFile Cover { get; set; } = default!;
       
    }
}
