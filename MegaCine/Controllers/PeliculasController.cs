using MegaCine.Data;
using MegaCine.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MegaCine.Controllers
{
    public class PeliculasController : Controller
    {
        private readonly MegaCineDbContext _context;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly PosterSettings _posterSettings;

        public PeliculasController(MegaCineDbContext context,
                                   IWebHostEnvironment hostingEnvironment,
                                   IOptions<PosterSettings> posterSettings)
        {
            _context = context;
            _hostingEnvironment = hostingEnvironment;
            _posterSettings = posterSettings.Value;
        }

        // GET: Peliculas
        [AllowAnonymous]
        public async Task<IActionResult> Index(string filtro, string genero, int pagina = 1, int tamanoPagina = 6)
        {
            ViewData["FiltroActual"] = filtro;
            ViewData["GeneroActual"] = genero;
            ViewData["PaginaActual"] = pagina;
            ViewData["TamanoPagina"] = tamanoPagina;

            // Incluimos las calificaciones para que el modelo pueda calcular el promedio.
            var peliculas = from p in _context.Peliculas.Include(p => p.Calificaciones)
                            select p;

            if (!string.IsNullOrEmpty(filtro))
            {
                peliculas = peliculas.Where(p => p.Titulo.Contains(filtro) ||
                                                 p.Director.Contains(filtro) ||
                                                 p.Sinopsis.Contains(filtro));
            }

            if (!string.IsNullOrEmpty(genero) && genero != "Todos")
            {
                peliculas = peliculas.Where(p => p.Genero == genero);
            }

            var totalPeliculas = await peliculas.CountAsync();
            var totalPaginas = (int)Math.Ceiling(totalPeliculas / (double)tamanoPagina);

            ViewData["TotalPaginas"] = totalPaginas;

            var peliculasPaginadas = await peliculas
                .OrderBy(p => p.Titulo)
                .Skip((pagina - 1) * tamanoPagina)
                .Take(tamanoPagina)
                .ToListAsync();

            // Obtener lista de géneros para el filtro
            var generos = await _context.Peliculas.Select(p => p.Genero).Distinct().ToListAsync();
            ViewBag.Generos = generos;

            return View(peliculasPaginadas);
        }

        // GET: Peliculas/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pelicula = await _context.Peliculas
                .Include(p => p.Calificaciones)
                .ThenInclude(c => c.Usuario) // Incluir información del usuario
                .FirstOrDefaultAsync(m => m.Id == id);

            if (pelicula == null)
            {
                return NotFound();
            }

            return View(pelicula);
        }

        // GET: Peliculas/Create
        [Authorize(Roles = "Administrador,Empleado")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Peliculas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador,Empleado")]
        public async Task<IActionResult> Create([Bind("Id,Titulo,Sinopsis,Director,Genero,AnioLanzamiento,Duracion,PosterFile")] Pelicula pelicula)
        {
            if (ModelState.IsValid)
            {
                // Procesar la imagen del poster
                if (pelicula.PosterFile != null && pelicula.PosterFile.Length > 0)
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await pelicula.PosterFile.CopyToAsync(memoryStream);
                        pelicula.PosterData = memoryStream.ToArray();
                        pelicula.PosterContentType = pelicula.PosterFile.ContentType;
                    }
                }

                _context.Add(pelicula);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(pelicula);
        }

        // GET: Peliculas/Edit/5
        [Authorize(Roles = "Administrador,Empleado")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pelicula = await _context.Peliculas.FindAsync(id);
            if (pelicula == null)
            {
                return NotFound();
            }
            return View(pelicula);
        }

        // POST: Peliculas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador,Empleado")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Titulo,Sinopsis,Director,Genero,AnioLanzamiento,Duracion,PosterData,PosterContentType,PosterFile")] Pelicula pelicula)
        {
            if (id != pelicula.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Procesar la nueva imagen si se proporciona
                    if (pelicula.PosterFile != null && pelicula.PosterFile.Length > 0)
                    {
                        using (var memoryStream = new MemoryStream())
                        {
                            await pelicula.PosterFile.CopyToAsync(memoryStream);
                            pelicula.PosterData = memoryStream.ToArray();
                            pelicula.PosterContentType = pelicula.PosterFile.ContentType;
                        }
                    }

                    _context.Update(pelicula);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PeliculaExists(pelicula.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(pelicula);
        }

        // GET: Peliculas/Delete/5
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pelicula = await _context.Peliculas
                .FirstOrDefaultAsync(m => m.Id == id);
            if (pelicula == null)
            {
                return NotFound();
            }

            return View(pelicula);
        }

        // POST: Peliculas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pelicula = await _context.Peliculas.FindAsync(id);
            if (pelicula != null)
            {
                // Eliminar la imagen del poster si existe
                if (!string.IsNullOrEmpty(pelicula.PosterPath))
                {
                    var fileName = Path.GetFileName(pelicula.PosterPath);
                    var filePath = Path.Combine(_posterSettings.PhysicalPath, fileName);
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }

                _context.Peliculas.Remove(pelicula);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PeliculaExists(int id)
        {
            return _context.Peliculas.Any(e => e.Id == id);
        }

        // POST: Peliculas/Calificar/5
        [HttpPost]
        [AllowAnonymous] // Permitir a todos calificar
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Calificar(int id, int puntuacion, string? nombreUsuario, string? comentario)
        {
            var pelicula = await _context.Peliculas.FindAsync(id);
            if (pelicula == null)
            {
                return NotFound();
            }

            // Obtener el usuario actual si está autenticado
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var usuarioAutenticado = !string.IsNullOrEmpty(userId);

            // Validación: Si quiere comentar, debe estar autenticado
            if (!string.IsNullOrEmpty(comentario) && !usuarioAutenticado)
            {
                TempData["ErrorMessage"] = "Debes iniciar sesión para agregar comentarios";
                return RedirectToAction("Details", new { id });
            }

            // Para usuarios autenticados
            if (usuarioAutenticado)
            {
                var calificacionExistente = await _context.Calificaciones
                    .FirstOrDefaultAsync(c => c.PeliculaId == id && c.UsuarioId == userId);

                if (calificacionExistente != null)
                {
                    // Actualizar calificación existente
                    calificacionExistente.Puntuacion = puntuacion;
                    calificacionExistente.Comentario = comentario;
                    calificacionExistente.FechaCalificacion = DateTime.Now;
                    TempData["SuccessMessage"] = "¡Calificación actualizada!";
                }
                else
                {
                    // Crear nueva calificación para usuario registrado
                    var calificacion = new Calificacion
                    {
                        PeliculaId = id,
                        UsuarioId = userId,
                        Puntuacion = puntuacion,
                        Comentario = comentario,
                        FechaCalificacion = DateTime.Now
                    };
                    _context.Calificaciones.Add(calificacion);
                    TempData["SuccessMessage"] = "¡Calificación enviada!";
                }
            }
            else
            {
                // Para usuarios no autenticados
                var calificacion = new Calificacion
                {
                    PeliculaId = id,
                    NombreUsuarioAnonimo = string.IsNullOrEmpty(nombreUsuario) ? null : nombreUsuario.Trim(),
                    Puntuacion = puntuacion,
                    Comentario = null, // No permitir comentarios sin registro
                    FechaCalificacion = DateTime.Now
                };
                _context.Calificaciones.Add(calificacion);
                TempData["SuccessMessage"] = "¡Calificación enviada!";
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Details", new { id });
        }
    }
}
