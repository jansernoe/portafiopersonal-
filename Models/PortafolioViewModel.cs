namespace portafiopersonal.Models
{
    /// <summary>
    /// ViewModel utilizado para enviar de forma fuertemente tipada
    /// toda la información necesaria para renderizar la página de inicio del portafolio.
    /// </summary>
    public class PortafolioViewModel
    {
        public Perfil Perfil { get; set; } = new();
        public List<Habilidad> Habilidades { get; set; } = new();
        public List<Proyecto> Proyectos { get; set; } = new();
    }
}
