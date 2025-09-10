using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MegaCine.Data;
using MegaCine.Models;
using System.Linq;

namespace MegaCine.Controllers
{
    public class HomeController : Controller
    {
        private readonly MegaCineDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(MegaCineDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            // Estadísticas para la página de inicio
            ViewData["TotalPeliculas"] = await _context.Peliculas.CountAsync();
            ViewData["TotalUsuarios"] = await _context.Users.CountAsync();
            ViewData["TotalCalificaciones"] = await _context.Calificaciones.CountAsync();

            // Calcular el promedio de todas las calificaciones
            var promedio = await _context.Calificaciones
                .Where(c => c.Puntuacion > 0)
                .AverageAsync(c => (double?)c.Puntuacion) ?? 0;
            ViewData["PromedioCalificacion"] = promedio.ToString("0.0");

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetTopMovies()
        {
            try
            {
                // Método 1: Usando cálculo en memoria (más seguro)
                var peliculasConCalificaciones = await _context.Peliculas
                    .Include(p => p.Calificaciones)
                    .Where(p => p.Calificaciones != null && p.Calificaciones.Any())
                    .ToListAsync();

                var topMovies = peliculasConCalificaciones
                    .Select(p => new
                    {
                        id = p.Id,
                        titulo = p.Titulo,
                        sinopsis = p.Sinopsis,
                        genero = p.Genero,
                        director = p.Director,
                        anioLanzamiento = p.AnioLanzamiento,
                        duracion = p.Duracion,
                        promedioCalificacion = Math.Round(p.Calificaciones.Average(c => c.Puntuacion), 1),
                        totalCalificaciones = p.Calificaciones.Count
                    })
                    .OrderByDescending(p => p.promedioCalificacion)
                    .ThenByDescending(p => p.totalCalificaciones)
                    .Take(6)
                    .ToList();

                return Json(topMovies);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener películas top");
                return Json(new { error = "Error al cargar las películas" });
            }
        }

        // Método alternativo si el anterior no funciona
        [HttpGet]
        public async Task<IActionResult> GetTopMoviesAlternative()
        {
            try
            {
                // Método 2: Usando proyección con EF
                var topMovies = await _context.Peliculas
                    .Include(p => p.Calificaciones)
                    .Where(p => p.Calificaciones.Any())
                    .Select(p => new
                    {
                        id = p.Id,
                        titulo = p.Titulo,
                        sinopsis = p.Sinopsis,
                        genero = p.Genero,
                        director = p.Director,
                        anioLanzamiento = p.AnioLanzamiento,
                        duracion = p.Duracion,
                        promedioCalificacion = Math.Round((double)p.Calificaciones.Average(c => c.Puntuacion), 1),
                        totalCalificaciones = p.Calificaciones.Count
                    })
                    .OrderByDescending(p => p.promedioCalificacion)
                    .ThenByDescending(p => p.totalCalificaciones)
                    .Take(6)
                    .ToListAsync();

                return Json(topMovies);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener películas top (método alternativo)");

                // Método 3: Como último recurso, devolver películas sin calificaciones
                var peliculasSinCalificaciones = await _context.Peliculas
                    .Take(6)
                    .Select(p => new
                    {
                        id = p.Id,
                        titulo = p.Titulo,
                        sinopsis = p.Sinopsis,
                        genero = p.Genero,
                        director = p.Director,
                        anioLanzamiento = p.AnioLanzamiento,
                        duracion = p.Duracion,
                        promedioCalificacion = 0.0,
                        totalCalificaciones = 0
                    })
                    .ToListAsync();

                return Json(peliculasSinCalificaciones);
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // Método para debug: Verificar calificaciones en la base de datos
        [HttpGet]
        public async Task<IActionResult> DebugCalificaciones()
        {
            try
            {
                var calificaciones = await _context.Calificaciones
                    .Include(c => c.Pelicula)
                    .Include(c => c.Usuario) // Incluir el usuario
                    .Select(c => new
                    {
                        Pelicula = c.Pelicula.Titulo,
                        Puntuacion = c.Puntuacion,
                        Usuario = c.Usuario.NombreCompleto ?? c.Usuario.UserName, // Usar nombre real
                        Comentario = c.Comentario,
                        Fecha = c.FechaCalificacion
                    })
                    .ToListAsync();

                return Json(calificaciones);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en DebugCalificaciones");
                return Json(new { error = ex.Message });
            }
        }
    }
}