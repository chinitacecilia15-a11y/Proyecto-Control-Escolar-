using System.Text.Json.Serialization;

namespace CEBD13_07_2026.Web.Models
{
    public class CarreraDto
    {
        [JsonPropertyName("idCarrera")]
        public int IdCarrera { get; set; }

        [JsonPropertyName("nombre")]
        public string Nombre { get; set; } = string.Empty;

        // Le agregamos get y set para que Razor pueda leerlo sin error
        [JsonPropertyName("nombreCarrera")]
        public string NombreCarrera
        {
            get => Nombre;
            set => Nombre = value;
        }
    }
}