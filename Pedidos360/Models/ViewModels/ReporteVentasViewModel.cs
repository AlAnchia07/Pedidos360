using Pedidos360.Models;

namespace Pedidos360.Models.ViewModels
{
    public class ReporteVentasViewModel
    {
        public DateTime? Desde { get; set; }
        public DateTime? Hasta { get; set; }
        public int? ClienteId { get; set; }
        public IReadOnlyList<Cliente> Clientes { get; set; } = [];
        public IReadOnlyList<Pedido> Pedidos { get; set; } = [];
        public decimal TotalVendido { get; set; }
        public int CantidadPedidos { get; set; }
        public string? Error { get; set; }
    }
}
