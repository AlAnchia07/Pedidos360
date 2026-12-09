using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Pedidos360.Data;
using Pedidos360.Models;

namespace Pedidos360.Security;

// Datos ficticios exclusivos del entorno Development.
public static class DemoSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IWebHostEnvironment environment)
    {
        if (!environment.IsDevelopment()) return;
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();
        foreach (var (email, role) in new[] {
            ("admin@demo.local", RoleNames.Admin), ("ventas@demo.local", RoleNames.Ventas),
            ("ops@demo.local", RoleNames.Operaciones) })
        {
            var user = await users.FindByEmailAsync(email);
            if (user == null)
            {
                user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true, LockoutEnabled = true };
                Check(await users.CreateAsync(user, "Demo360!Qa2026"));
            }
            if (!await users.IsInRoleAsync(user, role)) Check(await users.AddToRoleAsync(user, role));
        }
        var categories = new Dictionary<string, Categoria>();
        foreach (var name in new[] { "QA Oficina", "QA Tecnología" })
        {
            var category = await db.Categorias.FirstOrDefaultAsync(c => c.Nombre == name);
            if (category == null) { category = new Categoria { Nombre = name }; db.Categorias.Add(category); }
            categories[name] = category;
        }
        await db.SaveChangesAsync();
        var names = new[] { "Cuaderno", "Bolígrafo", "Carpeta", "Grapadora", "Resma papel", "Archivador", "Mouse", "Teclado", "Cable USB", "Memoria USB", "Audífonos", "Base portátil" };
        decimal[] prices = [1500, 500, 1200, 3500, 4200, 6000, 8500, 12500, 3000, 6500, 15000, 18000];
        // Imagen genérica de prueba, no fotografía comercial.
        var picture = Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAEAAAABACAIAAAAlC+aJAAAAZElEQVR4nO3PMQ0AIQDAQMC/NUZWtLwIhssnPQXt3OeOP1s64FUDWgNaA1oDWgNaA1oDWgNaA1oDWgNaA1oDWgNaA1oDWgNaA1oDWgNaA1oDWgNaA1oDWgNaA1oDWgNaA1oD2gfi6wMADkJsHQAAAABJRU5ErkJggg==");
        for (var i = 0; i < names.Length; i++)
        {
            var name = "QA " + names[i];
            if (await db.Productos.AnyAsync(p => p.Nombre == name)) continue;
            db.Productos.Add(new Producto { Nombre = name, CategoriaId = categories[i < 6 ? "QA Oficina" : "QA Tecnología"].Id,
                Precio = prices[i], ImpuestoPorc = 13, Stock = 25 + i, StockMinimo = 5,
                ImagenDatos = picture, ImagenContentType = "image/png", Activo = true });
        }
        for (var i = 1; i <= 8; i++)
        {
            var cedula = $"QA-{i:D4}";
            if (await db.Clientes.AnyAsync(c => c.Cedula == cedula)) continue;
            db.Clientes.Add(new Cliente { Nombre = $"Cliente QA {i:D2}", Cedula = cedula,
                Correo = $"cliente{i}@example.com", Telefono = $"222200{i:D2}", Direccion = "Dirección ficticia de prueba" });
        }
        await db.SaveChangesAsync();
        logger.LogInformation("Datos de demostración QA verificados.");
    }
    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded) throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
    }
}
