using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json; // 👈 Importante agregar

namespace MegaCine.Models
{
    public class Calificacion
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int PeliculaId { get; set; }

        [ForeignKey("PeliculaId")]
        [JsonIgnore] // 👈 Evita el loop al serializar
        public virtual Pelicula? Pelicula { get; set; }

        // Hacer UsuarioId opcional para usuarios no registrados
        public string? UsuarioId { get; set; }

        [ForeignKey("UsuarioId")]
        public virtual ApplicationUser? Usuario { get; set; }

        // Campo para nombre de usuario no registrado
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string? NombreUsuarioAnonimo { get; set; }

        [Required(ErrorMessage = "La puntuación es obligatoria")]
        [Range(1, 5, ErrorMessage = "La puntuación debe estar entre 1 y 5")]
        public int Puntuacion { get; set; }

        [StringLength(500, ErrorMessage = "El comentario no puede exceder 500 caracteres")]
        public string? Comentario { get; set; }

        public DateTime FechaCalificacion { get; set; } = DateTime.Now;

        // Propiedad para mostrar el nombre
        [NotMapped]
        public string NombreDisplay =>
            !string.IsNullOrEmpty(UsuarioId) ?
            (Usuario?.NombreCompleto ?? Usuario?.UserName ?? "Usuario") :
            (NombreUsuarioAnonimo ?? "Anónimo");
    }
}
