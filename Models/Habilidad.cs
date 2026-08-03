namespace portafiopersonal.Models
{
    /// <summary>
    /// Representa una habilidad técnica y su nivel de dominio.
    /// </summary>
    public class Habilidad
    {
        public string Nombre { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;

        /// <summary>
        /// Nivel de dominio expresado en porcentaje (0 a 100).
        /// </summary>
        public int NivelPorcentaje { get; set; }
    }
}
