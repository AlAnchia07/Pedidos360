# Pedidos360 — Inventario y pedidos B2B
Aplicación ASP.NET Core MVC para gestionar productos, clientes, inventario y pedidos. Incluye Identity, EF Core, SQL Server y consultas AJAX.

## Instalación local (Windows)
1. Instalar Visual Studio 2022 con la carga ASP.NET y desarrollo web, SDK .NET 8 y SQL Server Express LocalDB.
2. Clonar y entrar en la raíz del repositorio:
   ```powershell
   git clone https://github.com/AlAnchia07/Pedidos360.git
   cd Pedidos360
   dotnet restore
   dotnet build
   ```
3. Abrir `Pedidos360.sln` en Visual Studio. Seleccionar `Pedidos360` como proyecto de inicio y proyecto predeterminado de la consola NuGet. Revisar la conexión `DefaultConnection` de `Pedidos360/appsettings.Development.json` (LocalDB, base Pedidos360DB). No compartir credenciales personales.
4. En Herramientas > Administrador de paquetes NuGet > Consola del administrador de paquetes ejecutar:
   ```powershell
   Update-Database -Project Pedidos360 -StartupProject Pedidos360
   ```
   Alternativa CLI desde la raíz, con dotnet-ef 8 instalado: `dotnet ef database update --project Pedidos360 --startup-project Pedidos360`.
5. Ejecutar con F5 o `dotnet run --project Pedidos360 --launch-profile https`. Abrir https://localhost:7054 (o la URL de la consola). Si hace falta, confiar en el certificado local con `dotnet dev-certs https --trust`.

## Usuarios de demostración
Solo en Development, se crean automáticamente al iniciar después de aplicar las migraciones. Contraseña de prueba común: `Demo360!Qa2026` (no usar en producción).

| Usuario | Rol |
|---|---|
| admin@demo.local | Admin |
| ventas@demo.local | Ventas |
| ops@demo.local | Operaciones |

El administrador inicial previo se conserva. El seeder agrega 12 productos, 2 categorías y 8 clientes ficticios identificados por QA, sin borrar datos existentes ni duplicar registros en ejecuciones consecutivas normales. Las imágenes son marcadores genéricos y los datos no son reales.

## Orden de revisión
1. Admin: productos, categorías, clientes, usuarios.
2. Ventas: búsqueda AJAX, cálculo, creación y detalle del pedido; comprobar stock antes y después.
3. Operaciones: ajustar stock y consultar pedidos; verificar que no puede crear pedidos.
4. Comprobar validaciones, API sin sesión, páginas de error, exportaciones, auditoría y reportes.
5. Completar [checklist de QA](docs/QA.md) con resultados reales y evidencias.

## Diagnóstico
- Si falla la conexión, verificar LocalDB con `sqllocaldb info` y la cadena de conexión.
- Si faltan tablas, ejecutar Update-Database antes de iniciar.
- Revisar la consola/salida de Visual Studio para excepciones y mensajes de logging.
- No ejecutar script.sql además de las migraciones sobre la misma base sin revisar su contenido.
- Para instalación limpia usar otra carpeta y otra base de datos local; no eliminar la base de trabajo.
