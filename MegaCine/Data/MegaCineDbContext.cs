using MegaCine.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MegaCine.Data
{
    public class MegaCineDbContext : IdentityDbContext<ApplicationUser>
    {
        public MegaCineDbContext(DbContextOptions<MegaCineDbContext> options) : base(options)
        {
        }

        public DbSet<Pelicula> Peliculas { get; set; }
        public DbSet<Calificacion> Calificaciones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de relaciones y restricciones
            modelBuilder.Entity<Calificacion>()
                .HasOne(c => c.Pelicula)
                .WithMany(p => p.Calificaciones)
                .HasForeignKey(c => c.PeliculaId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relación opcional con usuario (puede ser null para usuarios anónimos)
            modelBuilder.Entity<Calificacion>()
                .HasOne(c => c.Usuario)
                .WithMany(u => u.Calificaciones)
                .HasForeignKey(c => c.UsuarioId)
                .OnDelete(DeleteBehavior.SetNull); // SetNull en lugar de Cascade

            // Índice único solo para usuarios registrados (no para anónimos)
            modelBuilder.Entity<Calificacion>()
                .HasIndex(c => new { c.PeliculaId, c.UsuarioId })
                .IsUnique()
                .HasFilter("[UsuarioId] IS NOT NULL");

            // Configuración de propiedades para Pelicula
            modelBuilder.Entity<Pelicula>()
                .Property(p => p.Titulo)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Pelicula>()
                .Property(p => p.Director)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Pelicula>()
                .Property(p => p.Genero)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<Pelicula>()
                .Property(p => p.Sinopsis)
                .HasMaxLength(500);
        }
    }
}