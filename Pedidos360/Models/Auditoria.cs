using System.ComponentModel.DataAnnotations;

namespace Pedidos360.Models
{
    public class Auditoria
    {
        public int Id { get; set; }

        [MaxLength(10)]
        public string Accion { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Tabla { get; set; } = string.Empty;

        public int RegistroId { get; set; }

        [MaxLength(450)]
        public string? UsuarioId { get; set; }
        public DateTime Fecha { get; set; }

        public string? RegistroAnterior { get; set; }
        public string? NuevoRegistro { get; set; }
    }
}