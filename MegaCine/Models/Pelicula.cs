using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MegaCine.Models
{
    // Este es el modelo de la película, que contiene una lista de calificaciones.
    public class Pelicula
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es obligatorio")]
        [StringLength(100, ErrorMessage = "El título no puede exceder 100 caracteres")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La sinopsis es obligatoria")]
        [StringLength(500, ErrorMessage = "La sinopsis no puede exceder 500 caracteres")]
        public string Sinopsis { get; set; } = string.Empty;

        [Required(ErrorMessage = "El director es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre del director no puede exceder 100 caracteres")]
        public string Director { get; set; } = string.Empty;

        [Required(ErrorMessage = "El género es obligatorio")]
        [StringLength(50, ErrorMessage = "El género no puede exceder 50 caracteres")]
        public string Genero { get; set; } = string.Empty;

        [Display(Name = "Año de lanzamiento")]
        [Range(1900, 2100, ErrorMessage = "El año debe estar entre 1900 y 2100")]
        public int AnioLanzamiento { get; set; }

        [Display(Name = "Duración (minutos)")]
        [Range(1, 1500, ErrorMessage = "La duración debe estar entre 1 y 1500 minutos")]
        public int Duracion { get; set; }

        [Display(Name = "Ruta del Poster")]
        [StringLength(200, ErrorMessage = "La ruta del poster no puede exceder 200 caracteres")]
        public string PosterPath { get; set; } = string.Empty;

        public byte[]? PosterData { get; set; }

        [NotMapped]
        [Display(Name = "Poster")]
        public IFormFile? PosterFile { get; set; }

        [NotMapped]
        public string? PosterContentType { get; set; }

        public virtual ICollection<Calificacion>? Calificaciones { get; set; }

        [Display(Name = "Calificación promedio")]
        public double CalificacionPromedio
        {
            get
            {
                if (Calificaciones == null || !Calificaciones.Any())
                    return 0;

                return Calificaciones.Average(c => c.Puntuacion);
            }
        }
    }
    }