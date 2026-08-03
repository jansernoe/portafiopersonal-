namespace portafiopersonal.Models
{
    /// <summary>
    /// Representa la información personal que se muestra en el portafolio.
    /// </summary>
    public class Perfil
    {
        public string Nombre { get; set; } = string.Empty;
        public string TituloProfesional { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string GitHubUrl { get; set; } = string.Empty;
        public string LinkedInUrl { get; set; } = string.Empty;
        public string FotoUrl { get; set; } = string.Empty;
    }
}
