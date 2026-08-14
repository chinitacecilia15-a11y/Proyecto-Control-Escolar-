using System.Text.Json.Serialization;

namespace CEBD13_07_2026.Web.Models
{
    public class EstadoDto
    {
        [JsonPropertyName("idEstado")]
        public int IdEstado { get; set; }

        [JsonPropertyName("nombre")]
        public string Nombre { get; set; } = string.Empty;
    }
}