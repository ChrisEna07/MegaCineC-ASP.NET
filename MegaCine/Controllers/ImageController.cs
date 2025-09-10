using MegaCine.Data;
using MegaCine.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MegaCine.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImageController : ControllerBase
    {
        private readonly MegaCineDbContext _context;

        public ImageController(MegaCineDbContext context)
        {
            _context = context;
        }

        [HttpGet("poster/{id}")]
        public async Task<IActionResult> GetPoster(int id)
        {
            var pelicula = await _context.Peliculas
                .Where(p => p.Id == id)
                .Select(p => new { p.PosterData, p.PosterContentType })
                .FirstOrDefaultAsync();

            if (pelicula == null || pelicula.PosterData == null || pelicula.PosterData.Length == 0)
            {
                // Retornar una imagen por defecto si no hay poster
                return File(System.IO.File.ReadAllBytes("wwwroot/images/default-poster.jpg"), "image/jpeg");
            }

            return File(pelicula.PosterData, pelicula.PosterContentType ?? "image/jpeg");
        }
    }
}