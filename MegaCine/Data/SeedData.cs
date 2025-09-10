using MegaCine.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MegaCine.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            var context = serviceProvider.GetRequiredService<MegaCineDbContext>();

            // Crear roles si no existen
            string[] roleNames = { "Administrador", "Empleado", "Usuario" };
            foreach (var roleName in roleNames)
            {
                var roleExist = await roleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Crear usuario administrador si no existe
            var adminUser = await userManager.FindByEmailAsync("admin@megacine.com");
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = "admin@megacine.com",
                    Email = "admin@megacine.com",
                    NombreCompleto = "Administrador MegaCine",
                    EmailConfirmed = true
                };

                var createPowerUser = await userManager.CreateAsync(adminUser, "Admin123!");
                if (createPowerUser.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Administrador");
                }
            }

            // Crear usuario empleado si no existe
            var empleadoUser = await userManager.FindByEmailAsync("empleado@megacine.com");
            if (empleadoUser == null)
            {
                empleadoUser = new ApplicationUser
                {
                    UserName = "empleado@megacine.com",
                    Email = "empleado@megacine.com",
                    NombreCompleto = "Empleado MegaCine",
                    EmailConfirmed = true
                };

                var createEmpleado = await userManager.CreateAsync(empleadoUser, "Empleado123!");
                if (createEmpleado.Succeeded)
                {
                    await userManager.AddToRoleAsync(empleadoUser, "Empleado");
                }
            }

            // Crear usuario normal de ejemplo
            var usuarioNormal = await userManager.FindByEmailAsync("usuario@megacine.com");
            if (usuarioNormal == null)
            {
                usuarioNormal = new ApplicationUser
                {
                    UserName = "usuario@megacine.com",
                    Email = "usuario@megacine.com",
                    NombreCompleto = "Usuario Ejemplo",
                    EmailConfirmed = true
                };

                var createUsuario = await userManager.CreateAsync(usuarioNormal, "Usuario123!");
                if (createUsuario.Succeeded)
                {
                    await userManager.AddToRoleAsync(usuarioNormal, "Usuario");
                }
            }

            // Agregar películas de ejemplo si no existen
            if (!context.Peliculas.Any())
            {
                var peliculas = new List<Pelicula>
                {
                    new Pelicula
                    {
                        Titulo = "El Padrino",
                        Sinopsis = "La historia de la familia Corleone, una de las más poderosas familias mafiosas de Nueva York.",
                        Director = "Francis Ford Coppola",
                        Genero = "Drama",
                        AnioLanzamiento = 1972,
                        Duracion = 175,
                        PosterPath = "/posters/padrino.jpg"
                    },
                    new Pelicula
                    {
                        Titulo = "Pulp Fiction",
                        Sinopsis = "Las vidas de dos matones, un boxeador y una pareja de atracadores se entrelazan en cuatro historias de violencia y redención.",
                        Director = "Quentin Tarantino",
                        Genero = "Crimen",
                        AnioLanzamiento = 1994,
                        Duracion = 154,
                        PosterPath = "/posters/pulpfiction.jpg"
                    },
                    new Pelicula
                    {
                        Titulo = "El Señor de los Anillos: La Comunidad del Anillo",
                        Sinopsis = "Un hobbit recibe un anillo con poderes malignos y debe emprender un viaje para destruirlo.",
                        Director = "Peter Jackson",
                        Genero = "Fantasía",
                        AnioLanzamiento = 2001,
                        Duracion = 178,
                        PosterPath = "/posters/lotr.jpg"
                    },
                    new Pelicula
                    {
                        Titulo = "Matrix",
                        Sinopsis = "Un hacker descubre la verdad sobre su realidad y su papel en la guerra contra los controladores de ésta.",
                        Director = "Lana y Lilly Wachowski",
                        Genero = "Ciencia Ficción",
                        AnioLanzamiento = 1999,
                        Duracion = 136,
                        PosterPath = "/posters/matrix.jpg"
                    },
                    new Pelicula
                    {
                        Titulo = "Forrest Gump",
                        Sinopsis = "La vida de Forrest Gump, un hombre con un coeficiente intelectual bajo pero con un corazón de oro.",
                        Director = "Robert Zemeckis",
                        Genero = "Drama",
                        AnioLanzamiento = 1994,
                        Duracion = 142,
                        PosterPath = "/posters/forrestgump.jpg"
                    },
                    new Pelicula
                    {
                        Titulo = "Interestelar",
                        Sinopsis = "Un grupo de exploradores viaja a través de un agujero de gusano en el espacio en un intento de asegurar la supervivencia de la humanidad.",
                        Director = "Christopher Nolan",
                        Genero = "Ciencia Ficción",
                        AnioLanzamiento = 2014,
                        Duracion = 169,
                        PosterPath = "/posters/interstellar.jpg"
                    },
                    new Pelicula
                    {
                        Titulo = "El Rey León",
                        Sinopsis = "Un joven león debe reclamar su trono después de que su padre es asesinado por su tío.",
                        Director = "Roger Allers, Rob Minkoff",
                        Genero = "Animación",
                        AnioLanzamiento = 1994,
                        Duracion = 88,
                        PosterPath = "/posters/reyleon.jpg"
                    },
                    new Pelicula
                    {
                        Titulo = "Titanic",
                        Sinopsis = "Una joven de alta sociedad y un artista pobre se enamoran a bordo del transatlántico Titanic durante su viaje inaugural.",
                        Director = "James Cameron",
                        Genero = "Romance",
                        AnioLanzamiento = 1997,
                        Duracion = 194,
                        PosterPath = "/posters/titanic.jpg"
                    },
                    new Pelicula
                    {
                        Titulo = "Jurassic Park",
                        Sinopsis = "Un parque temático con dinosaurios clonados se convierte en una pesadilla cuando los animales escapan.",
                        Director = "Steven Spielberg",
                        Genero = "Aventura",
                        AnioLanzamiento = 1993,
                        Duracion = 127,
                        PosterPath = "/posters/jurassicpark.jpg"
                    },
                    new Pelicula
                    {
                        Titulo = "Gladiador",
                        Sinopsis = "Un general romano es traicionado y busca venganza contra el corrupto emperador que asesinó su familia.",
                        Director = "Ridley Scott",
                        Genero = "Acción",
                        AnioLanzamiento = 2000,
                        Duracion = 155,
                        PosterPath = "/posters/gladiator.jpg"
                    },
                    new Pelicula
                    {
                        Titulo = "El Silencio de los Inocentes",
                        Sinopsis = "Una joven agente del FBI debe confiar en un asesino en serie encarcelado para atrapar a otro asesino.",
                        Director = "Jonathan Demme",
                        Genero = "Thriller",
                        AnioLanzamiento = 1991,
                        Duracion = 118,
                        PosterPath = "/posters/silencio.jpg"
                    },
                    new Pelicula
                    {
                        Titulo = "Volver al Futuro",
                        Sinopsis = "Un adolescente es enviado accidentalmente 30 años al pasado en un DeLorean convertido en máquina del tiempo.",
                        Director = "Robert Zemeckis",
                        Genero = "Ciencia Ficción",
                        AnioLanzamiento = 1985,
                        Duracion = 116,
                        PosterPath = "/posters/backtothefuture.jpg"
                    },
                    new Pelicula
                    {
                        Titulo = "Cadena Perpetua",
                        Sinopsis = "Un banquero es sentenciado a cadena perpetua por un crimen que no cometió y forma una amistad que le cambia la vida.",
                        Director = "Frank Darabont",
                        Genero = "Drama",
                        AnioLanzamiento = 1994,
                        Duracion = 142,
                        PosterPath = "/posters/shawshank.jpg"
                    },
                    new Pelicula
                    {
                        Titulo = "El Caballero Oscuro",
                        Sinopsis = "Batman se enfrenta al Joker, un criminal psicópata que quiere sumir Gotham City en la anarquía.",
                        Director = "Christopher Nolan",
                        Genero = "Acción",
                        AnioLanzamiento = 2008,
                        Duracion = 152,
                        PosterPath = "/posters/darkknight.jpg"
                    },
                    new Pelicula
                    {
                        Titulo = "Star Wars: Episodio IV - Una Nueva Esperanza",
                        Sinopsis = "Luke Skywalker se une a la Alianza Rebelde para destruir la Estrella de la Muerte del Imperio Galáctico.",
                        Director = "George Lucas",
                        Genero = "Ciencia Ficción",
                        AnioLanzamiento = 1977,
                        Duracion = 121,
                        PosterPath = "/posters/starwars.jpg"
                    }
                };

                context.Peliculas.AddRange(peliculas);
                await context.SaveChangesAsync();
            }

            // Agregar calificaciones de ejemplo si no existen
            if (!context.Calificaciones.Any() && context.Peliculas.Any() && context.Users.Any())
            {
                // Obtener usuarios y películas
                var usuarios = await context.Users.ToListAsync();
                var peliculas = await context.Peliculas.ToListAsync();

                var calificaciones = new List<Calificacion>
                {
                    new Calificacion
                    {
                        PeliculaId = peliculas[0].Id, // El Padrino
                        UsuarioId = adminUser.Id,
                        Puntuacion = 5,
                        Comentario = "Excelente película, un clásico del cine",
                        FechaCalificacion = DateTime.Now.AddDays(-10)
                    },
                    new Calificacion
                    {
                        PeliculaId = peliculas[0].Id, // El Padrino
                        UsuarioId = empleadoUser.Id,
                        Puntuacion = 4,
                        Comentario = "Muy buena actuación de Marlon Brando",
                        FechaCalificacion = DateTime.Now.AddDays(-5)
                    },
                    new Calificacion
                    {
                        PeliculaId = peliculas[1].Id, // Pulp Fiction
                        UsuarioId = adminUser.Id,
                        Puntuacion = 5,
                        Comentario = "Tarantino en su mejor momento",
                        FechaCalificacion = DateTime.Now.AddDays(-8)
                    },
                    new Calificacion
                    {
                        PeliculaId = peliculas[1].Id, // Pulp Fiction
                        UsuarioId = empleadoUser.Id,
                        Puntuacion = 5,
                        Comentario = "Diálogos increíbles y actuaciones memorables",
                        FechaCalificacion = DateTime.Now.AddDays(-3)
                    },
                    new Calificacion
                    {
                        PeliculaId = peliculas[2].Id, // El Señor de los Anillos
                        UsuarioId = adminUser.Id,
                        Puntuacion = 5,
                        Comentario = "Épica aventura de fantasía",
                        FechaCalificacion = DateTime.Now.AddDays(-7)
                    },
                    new Calificacion
                    {
                        PeliculaId = peliculas[3].Id, // Matrix
                        UsuarioId = empleadoUser.Id,
                        Puntuacion = 4,
                        Comentario = "Revolucionaria en efectos visuales",
                        FechaCalificacion = DateTime.Now.AddDays(-2)
                    },
                    new Calificacion
                    {
                        PeliculaId = peliculas[4].Id, // Forrest Gump
                        UsuarioId = adminUser.Id,
                        Puntuacion = 5,
                        Comentario = "Conmovedora historia de superación",
                        FechaCalificacion = DateTime.Now.AddDays(-6)
                    },
                    new Calificacion
                    {
                        PeliculaId = peliculas[5].Id, // Interestelar
                        UsuarioId = empleadoUser.Id,
                        Puntuacion = 5,
                        Comentario = "Ciencia ficción con corazón",
                        FechaCalificacion = DateTime.Now.AddDays(-4)
                    },
                    new Calificacion
                    {
                        PeliculaId = peliculas[6].Id, // El Rey León
                        UsuarioId = adminUser.Id,
                        Puntuacion = 4,
                        Comentario = "Clásico de animación para todas las edades",
                        FechaCalificacion = DateTime.Now.AddDays(-9)
                    },
                    new Calificacion
                    {
                        PeliculaId = peliculas[7].Id, // Titanic
                        UsuarioId = empleadoUser.Id,
                        Puntuacion = 4,
                        Comentario = "Historia de amor épica",
                        FechaCalificacion = DateTime.Now.AddDays(-1)
                    }
                };

                context.Calificaciones.AddRange(calificaciones);
                await context.SaveChangesAsync();
            }
        }
    }
}