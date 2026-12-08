using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pedidos360.Data;
using Pedidos360.Models;
using Pedidos360.Models.ViewModels;
using Pedidos360.Security;

namespace Pedidos360.Controllers
{
    [Authorize(Roles = RoleNames.AllRoles)]
    public class ReportesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Ventas(DateTime? desde, DateTime? hasta, int? clienteId)
        {
            var clientes = await _context.Clientes
                .AsNoTracking()
                .OrderBy(c => c.Nombre)
                .ToListAsync();

            var modelo = new ReporteVentasViewModel
            {
                Desde = desde,
                Hasta = hasta,
                ClienteId = clienteId,
                Clientes = clientes
            };

            var fechaDesde = desde?.Date;
            var fechaHastaExclusiva = hasta?.Date.AddDays(1);

            if (desde.HasValue && hasta.HasValue && desde.Value.Date > hasta.Value.Date)
            {
                modelo.Error = "La fecha inicial debe ser anterior o igual a la fecha final.";
                return View(modelo);
            }

            if (clienteId.HasValue && !clientes.Any(c => c.Id == clienteId.Value))
            {
                modelo.Error = "El cliente seleccionado no existe.";
                return View(modelo);
            }

            var consulta = _context.Pedidos
                .AsNoTracking()
                .Include(p => p.Cliente)
                .Where(p => p.Estado != Pedido.EstadoPedido.Cancelado);

            if (fechaDesde.HasValue)
                consulta = consulta.Where(p => p.Fecha >= fechaDesde.Value);

            if (fechaHastaExclusiva.HasValue)
                consulta = consulta.Where(p => p.Fecha < fechaHastaExclusiva.Value);

            if (clienteId.HasValue)
                consulta = consulta.Where(p => p.ClienteId == clienteId.Value);

            modelo.TotalVendido = await consulta.SumAsync(p => (decimal?)p.Total) ?? 0m;
            modelo.CantidadPedidos = await consulta.CountAsync();
            modelo.Pedidos = await consulta
                .OrderByDescending(p => p.Fecha)
                .ThenByDescending(p => p.Id)
                .ToListAsync();

            return View(modelo);
        }
    }
}
