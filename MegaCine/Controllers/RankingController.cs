using Microsoft.AspNetCore.Mvc;
using MegaCine.Data;
using MegaCine.Models;
using System.Linq;

namespace MegaCine.Controllers
{
    public class RankingController : Controller
    {
        private readonly MegaCineDbContext _context;

        public RankingController(MegaCineDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Calcular ranking: promedio de calificaciones y número de votos
            var ranking = _context.Peliculas
                .Select(p => new RankingViewModel
                {
                    Titulo = p.Titulo,
                    Promedio = p.Calificaciones.Any()
                        ? p.Calificaciones.Average(c => c.Puntuacion)
                        : 0,
                    Votos = p.Calificaciones.Count
                })
                .OrderByDescending(r => r.Promedio)
                .ThenByDescending(r => r.Votos)
                .Take(10) // mostramos solo el top 10
                .ToList();

            return View(ranking);
        }
    }
}
