using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Pedidos360.Models;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Security.Cryptography;
using System.Text;

namespace Pedidos360.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options,
            IHttpContextAccessor httpContextAccessor)
            : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public DbSet<Producto> Productos { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<PedidoDetalle> PedidoDetalles { get; set; }
        public DbSet<Auditoria> Auditorias { get; set; }

        public override int SaveChanges()
        {
            var cambios = ObtenerCambiosAuditables();
            if (cambios.Count == 0)
                return base.SaveChanges();

            var filas = CrearFilasAuditoria(cambios);

            Auditorias.AddRange(filas.Where(f => f.Fila.Accion != "INSERT").Select(f => f.Fila));

            using var transaccion = Database.CurrentTransaction == null
                ? Database.BeginTransaction()
                : null;

            var resultado = base.SaveChanges();

            var inserts = filas.Where(f => f.Fila.Accion == "INSERT").ToList();
            if (inserts.Count > 0)
            {
                foreach (var (entrada, fila) in inserts)
                {
                    fila.RegistroId = ObtenerRegistroId(entrada);
                    fila.NuevoRegistro = Serializar(entrada.CurrentValues);
                }

                Auditorias.AddRange(inserts.Select(i => i.Fila));
                base.SaveChanges();
            }

            transaccion?.Commit();
            return resultado;
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var cambios = ObtenerCambiosAuditables();
            if (cambios.Count == 0)
                return await base.SaveChangesAsync(cancellationToken);

            var filas = CrearFilasAuditoria(cambios);

            Auditorias.AddRange(filas.Where(f => f.Fila.Accion != "INSERT").Select(f => f.Fila));

            await using var transaccion = Database.CurrentTransaction == null
                ? await Database.BeginTransactionAsync(cancellationToken)
                : null;

            var resultado = await base.SaveChangesAsync(cancellationToken);

            var inserts = filas.Where(f => f.Fila.Accion == "INSERT").ToList();
            if (inserts.Count > 0)
            {
                foreach (var (entrada, fila) in inserts)
                {
                    fila.RegistroId = ObtenerRegistroId(entrada);
                    fila.NuevoRegistro = Serializar(entrada.CurrentValues);
                }

                Auditorias.AddRange(inserts.Select(i => i.Fila));
                await base.SaveChangesAsync(cancellationToken);
            }

            if (transaccion != null)
                await transaccion.CommitAsync(cancellationToken);

            return resultado;
        }

        private List<EntityEntry> ObtenerCambiosAuditables()
        {
            ChangeTracker.DetectChanges();

            return ChangeTracker.Entries()
                .Where(e => e.Entity.GetType().Namespace == "Pedidos360.Models"
                         && e.Entity is not Auditoria
                         && (e.State == EntityState.Added
                          || e.State == EntityState.Modified
                          || e.State == EntityState.Deleted))
                .ToList();
        }

        private static string Serializar(PropertyValues valores)
        {
            var datos = new Dictionary<string, object?>();

            foreach (var propiedad in valores.Properties)
            {
                var valor = valores[propiedad];

                if (valor is byte[] bytes)
                {
                    var hash = Convert.ToHexString(SHA256.HashData(bytes))[..8];
                    datos[propiedad.Name] = $"[binario: {bytes.Length} bytes, hash {hash}]";
                }
                else if (valor is string texto && texto.Length > 1000)
                {
                    var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(texto)))[..8];
                    datos[propiedad.Name] = $"[texto largo: {texto.Length} caracteres, hash {hash}]";
                }
                else
                {
                    datos[propiedad.Name] = valor;
                }
            }

            return JsonSerializer.Serialize(datos);
        }

        private string? ObtenerUsuarioId()
        {
            return _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        private static int ObtenerRegistroId(EntityEntry entrada)
        {
            var nombreClave = entrada.Metadata.FindPrimaryKey()!.Properties[0].Name;
            var clave = entrada.Property(nombreClave);
            return clave.IsTemporary ? 0 : Convert.ToInt32(clave.CurrentValue);
        }

        private List<(EntityEntry Entrada, Auditoria Fila)> CrearFilasAuditoria(List<EntityEntry> cambios)
        {
            var filas = new List<(EntityEntry Entrada, Auditoria Fila)>();

            foreach (var entrada in cambios)
            {
                var fila = new Auditoria
                {
                    Accion = entrada.State switch
                    {
                        EntityState.Added => "INSERT",
                        EntityState.Modified => "UPDATE",
                        EntityState.Deleted => "DELETE",
                        _ => string.Empty
                    },
                    Tabla = entrada.Metadata.GetTableName() ?? entrada.Metadata.ClrType.Name,
                    Fecha = DateTime.Now,
                    UsuarioId = ObtenerUsuarioId()
                };

                if (entrada.State != EntityState.Added)
                    fila.RegistroId = ObtenerRegistroId(entrada);

                if (entrada.State == EntityState.Modified || entrada.State == EntityState.Deleted)
                    fila.RegistroAnterior = Serializar(entrada.OriginalValues);

                if (entrada.State == EntityState.Modified)
                    fila.NuevoRegistro = Serializar(entrada.CurrentValues);

                filas.Add((entrada, fila));
            }

            return filas;
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Producto>()
                .Property(p => p.Precio)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Producto>()
                .Property(p => p.Stock)
                .IsConcurrencyToken();

            modelBuilder.Entity<Producto>()
                .Property(p => p.ImpuestoPorc)
                .HasPrecision(5, 2);

            modelBuilder.Entity<Producto>()
                .Property(p => p.StockMinimo)
                .HasDefaultValue(0);

            modelBuilder.Entity<Producto>()
                .Property(p => p.ImagenDatos)
                .HasColumnType("varbinary(max)");

            modelBuilder.Entity<Producto>()
                .HasOne(p => p.Categoria)
                .WithMany(c => c.Productos)
                .HasForeignKey(p => p.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Pedido>()
                .Property(p => p.Subtotal).HasPrecision(18, 2);

            modelBuilder.Entity<Pedido>()
                .Property(p => p.Impuestos).HasPrecision(18, 2);

            modelBuilder.Entity<Pedido>()
                .Property(p => p.Total).HasPrecision(18, 2);

            modelBuilder.Entity<PedidoDetalle>()
                .Property(d => d.PrecioUnit).HasPrecision(18, 2);

            modelBuilder.Entity<PedidoDetalle>()
                .Property(d => d.Descuento).HasPrecision(18, 2);

            modelBuilder.Entity<PedidoDetalle>()
                .Property(d => d.ImpuestoPorc).HasPrecision(5, 2);

            modelBuilder.Entity<PedidoDetalle>()
                .Property(d => d.TotalLinea).HasPrecision(18, 2);
        }
    }
}
