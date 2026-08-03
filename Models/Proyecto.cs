namespace portafiopersonal.Models
{
    /// <summary>
    /// Representa un proyecto individual mostrado en el portafolio.
    /// </summary>
    public class Proyecto
    {
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string ImagenUrl { get; set; } = string.Empty;
        public string RepositorioUrl { get; set; } = string.Empty;

        /// <summary>
        /// Lista de tecnologías utilizadas en el proyecto (ej. "C#", "ASP.NET Core", "SQL Server").
        /// </summary>
        public List<string> Tecnologias { get; set; } = new();
    }
}
