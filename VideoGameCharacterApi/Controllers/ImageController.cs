using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace VideoGameCharacterApi.Controllers
{
    [Authorize(Roles = "Admin,Player")]
    [ApiController]
    [Route("images")]
    public class ImageController : BaseApiController
    {
        private readonly IWebHostEnvironment _env;

        public ImageController(IWebHostEnvironment env) => _env = env;

        [HttpGet("{fileName}")]
        public IActionResult GetCharacterImage(string fileName)
        {
            // path menuju folder private
            var path = Path.Combine(_env.ContentRootPath, "Resources", "Images", fileName);

            if (!System.IO.File.Exists(path)) return NotFound();

            var image = System.IO.File.OpenRead(path);

            // mengembalikan file sebagai stream gambar
            return File(image, "image/jpeg");
        }
    }
}
