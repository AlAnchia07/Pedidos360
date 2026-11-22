using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Pedidos360.Data;
using Pedidos360.Models;
using Pedidos360.Security;
using System.Text.Json;

namespace Pedidos360.Controllers
{
    [Authorize(Roles = RoleNames.Admin)]
    public class AuditoriasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AuditoriasController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var auditorias = await _context.Auditorias
                .AsNoTracking()
                .OrderByDescending(a => a.Fecha)
                .Take(100)
                .ToListAsync();

            var idsUsuarios = auditorias
                .Where(a => a.UsuarioId != null)
                .Select(a => a.UsuarioId!)
                .Distinct()
                .ToList();

            var correos = await _context.Users
                .AsNoTracking()
                .Where(u => idsUsuarios.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => u.Email ?? u.UserName ?? u.Id);

            var modelo = auditorias.Select(a => new AuditoriaViewModel
            {
                Id = a.Id,
                Fecha = a.Fecha,
                Accion = a.Accion,
                Tabla = a.Tabla,
                RegistroId = a.RegistroId,
                Usuario = a.UsuarioId == null
                    ? "Sistema"
                    : correos.GetValueOrDefault(a.UsuarioId, "Usuario eliminado"),
                RegistroAnterior = a.RegistroAnterior,
                NuevoRegistro = a.NuevoRegistro
            }).ToList();

            return View(modelo);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var auditoria = await _context.Auditorias
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id);

            if (auditoria == null)
                return NotFound();

            string usuario;
            if (auditoria.UsuarioId == null)
            {
                usuario = "Sistema";
            }
            else
            {
                usuario = await _context.Users
                    .AsNoTracking()
                    .Where(u => u.Id == auditoria.UsuarioId)
                    .Select(u => u.Email ?? u.UserName ?? u.Id)
                    .FirstOrDefaultAsync() ?? "Usuario eliminado";
            }

            var modelo = new AuditoriaViewModel
            {
                Id = auditoria.Id,
                Fecha = auditoria.Fecha,
                Accion = auditoria.Accion,
                Tabla = auditoria.Tabla,
                RegistroId = auditoria.RegistroId,
                Usuario = usuario,
                DatosAnteriores = LeerJson(auditoria.RegistroAnterior),
                DatosNuevos = LeerJson(auditoria.NuevoRegistro)
            };

            return View(modelo);
        }

        private static Dictionary<string, JsonElement>? LeerJson(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return null;

            return JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json);
        }
    }
}
