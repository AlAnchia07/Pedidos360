using System.Text.Json;

namespace Pedidos360.Models
{
    public class AuditoriaViewModel
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Accion { get; set; } = string.Empty;
        public string Tabla { get; set; } = string.Empty;
        public int RegistroId { get; set; }
        public string Usuario { get; set; } = string.Empty;
        public string? RegistroAnterior { get; set; }
        public string? NuevoRegistro { get; set; }
        public Dictionary<string, JsonElement>? DatosAnteriores { get; set; }
        public Dictionary<string, JsonElement>? DatosNuevos { get; set; }
    }
}
