using Microsoft.AspNetCore.Mvc;
using portafiopersonal.Models;
using System.Diagnostics;

namespace portafiopersonal.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // GET: /Home/Index  (Página principal del portafolio)
        public IActionResult Index()
        {
            // --- Construcción del ViewModel (Tipado Fuerte) ---
            // Se arma un solo objeto con toda la información del portafolio
            // (Perfil, Habilidades y Proyectos) y se envía a la vista mediante Model.
            var viewModel = new PortafolioViewModel
            {
                Perfil = new Perfil
                {
                    Nombre = "Janser Noé Mejía Hernández",
                    TituloProfesional = "Estudiante de Programación en Internet",
                    Descripcion = "Desarrollador en formación, enfocado en aplicaciones web " +
                                   "con el patrón MVC utilizando C# y ASP.NET Core.",
                    Email = "janser.mejia@example.com",
                    GitHubUrl = "https://github.com/janser-mejia",
                    LinkedInUrl = "https://linkedin.com/in/janser-mejia",
                    FotoUrl = "/images/perfil.jpg"
                },

                Habilidades = new List<Habilidad>
                {
                    new Habilidad { Nombre = "C#",           Categoria = "Lenguaje",     NivelPorcentaje = 85 },
                    new Habilidad { Nombre = "ASP.NET Core",  Categoria = "Framework",    NivelPorcentaje = 75 },
                    new Habilidad { Nombre = "HTML5 / CSS3",  Categoria = "Frontend",     NivelPorcentaje = 80 },
                    new Habilidad { Nombre = "SQL Server",    Categoria = "Base de Datos",NivelPorcentaje = 70 },
                    new Habilidad { Nombre = "JavaScript",    Categoria = "Frontend",     NivelPorcentaje = 65 },
                },

                Proyectos = new List<Proyecto>
                {
                    new Proyecto
                    {
                        Titulo = "Portafolio Personal MVC",
                        Descripcion = "Sitio web de portafolio construido con el patrón " +
                                      "Modelo-Vista-Controlador de ASP.NET Core.",
                        ImagenUrl = "/images/proyecto-portafolio.jpg",
                        RepositorioUrl = "https://github.com/janser-mejia/portafiopersonal",
                        Tecnologias = new List<string> { "C#", "ASP.NET Core MVC", "Razor" }
                    },
                    new Proyecto
                    {
                        Titulo = "Sistema de Gestión Académica",
                        Descripcion = "Aplicación web para el registro y seguimiento de " +
                                      "calificaciones estudiantiles.",
                        ImagenUrl = "/images/proyecto-academico.jpg",
                        RepositorioUrl = "https://github.com/janser-mejia/gestion-academica",
                        Tecnologias = new List<string> { "C#", "SQL Server", "Entity Framework" }
                    },
                    new Proyecto
                    {
                        Titulo = "API REST de Tareas",
                        Descripcion = "API para la administración de tareas con operaciones " +
                                      "CRUD completas.",
                        ImagenUrl = "/images/proyecto-api.jpg",
                        RepositorioUrl = "https://github.com/janser-mejia/api-tareas",
                        Tecnologias = new List<string> { "C#", "ASP.NET Core Web API", "JSON" }
                    },
                }
            };

            // --- Datos adicionales (Tipado Débil) ---
            // ViewBag / ViewData se usan aquí para metadatos simples,
            // como el título de la página, que no forman parte del modelo principal.
            ViewBag.TituloPagina = "Mi Portafolio Personal";
            ViewData["MensajeBienvenida"] = "Bienvenido a mi portafolio de desarrollo web";

            // Se envía el ViewModel fuertemente tipado a la vista.
            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }

    public class ErrorViewModel
    {
        public string? RequestId { get; set; }
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
