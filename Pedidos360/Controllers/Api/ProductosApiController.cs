using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pedidos360.Data;
using Pedidos360.Security;

namespace Pedidos360.Controllers.Api
{
    [Route("api/productos")]
    [ApiController]
    [Authorize(Roles = RoleNames.AllRoles)]
    public class ProductosApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductosApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /api/productos/buscar?q=...&limit=10
        [HttpGet("buscar")]
        public async Task<IActionResult> Buscar([FromQuery] string? q, [FromQuery] int limit = 50)
        {
            limit = Math.Min(Math.Max(limit, 1), 50);

            var consulta = _context.Productos
                .Where(p => p.Activo && p.Stock > 0);

            if (!string.IsNullOrWhiteSpace(q))
                consulta = consulta.Where(p => p.Nombre.Contains(q!));

            var items = await consulta
                .OrderBy(p => p.Nombre)
                .Take(limit)
                .Select(p => new
                {
                    id = p.Id,
                    nombre = p.Nombre,
                    precio = p.Precio,
                    impuesto = p.ImpuestoPorc,
                    stock = p.Stock
                })
                .ToListAsync();

            return Ok(items);
        }
    }
}
