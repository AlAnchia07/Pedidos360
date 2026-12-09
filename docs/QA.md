# Checklist de aceptación — Pedidos360
Responsable: Kevin Castillo Quezada — Integrante 5. Registrar fecha, commit (`git rev-parse --short HEAD`), entorno y evidencia por prueba. Estados: Pendiente / Aprobado / Fallido / Bloqueado. Ninguna prueba se marca aprobada sin ejecutarla.

| ID | Procedimiento | Resultado esperado | Estado / evidencia |
|---|---|---|---|
| QA01 | Clonar en otra carpeta, restaurar, compilar y aplicar migraciones a una BD nueva | Sin errores de compilación ni migración | Pendiente |
| QA02 | Iniciar dos veces; revisar usuarios, productos y clientes QA | 3 cuentas, 12 productos, 2 categorías, 8 clientes QA sin duplicados | Pendiente |
| QA03 | Entrar como Admin; crear, editar y eliminar producto de prueba sin pedidos asociados | CRUD correcto e imagen visible | Pendiente |
| QA04 | Crear producto sin imagen, precio 0, stock negativo | Se rechazan valores inválidos | Pendiente |
| QA05 | Filtrar productos por nombre y categoría; revisar paginación | Resultados correctos y páginas disponibles | Pendiente |
| QA06 | Crear/editar/eliminar cliente de prueba; buscar por nombre y cédula | CRUD y búsqueda correctos | Pendiente |
| QA07 | Crear cliente con correo inválido o campos vacíos | No guarda, muestra errores | Pendiente |
| QA08 | Ventas: crear pedido con QA Cuaderno, cantidad 2, descuento fijo 100 | Subtotal 2900, IVA 377, total 3277 | Pendiente |
| QA09 | Confirmar QA08 y revisar detalle e inventario | Stock disminuye 2; totales y usuario/fecha persistidos | Pendiente |
| QA10 | Intentar cantidad cero, mayor al stock o descuento superior al subtotal | Rechazo sin cambiar stock | Pendiente |
| QA11 | Ventas intenta /Productos/Delete/{id}; Operaciones intenta /Pedidos/Create | Acceso denegado | Pendiente |
| QA12 | Operaciones ajusta stock y consulta pedido | Operación permitida; stock no negativo | Pendiente |
| QA13 | Sin sesión: /api/productos/buscar?q=QA y POST /api/pedidos/calcular | HTTP 401 | Pendiente |
| QA14 | Con sesión: buscar QA con limit=50 y calcular pedido válido desde interfaz | Máximo 10 coincidencias; totales correctos | Pendiente |
| QA15 | Abrir ruta inexistente y /Error/500 | Vistas personalizadas, HTTP 404 y 500 respectivamente | Pendiente |
| QA16 | Revisar salida de Visual Studio tras iniciar y ante excepción real controlada en entorno de pruebas | Logging de inicio y error sin mostrar detalles al usuario | Pendiente |
| QA17 | Exportar detalle PDF/Excel; comparar totales | Archivos legibles y datos correctos | Pendiente |
| QA18 | Consultar auditoría después de crear o editar producto | Acción, fecha y usuario correctos | Pendiente |
| QA19 | Reportes: filtrar por fecha/cliente | Total y cantidad coinciden con pedidos | Pendiente |
| QA20 | Revisar ER/3FN con informe, README, historial y PRs | Evidencias disponibles | Pendiente |

## Hallazgos de revisión estática
- El listado de productos carga todos los resultados (`ToListAsync`) y pagina en JavaScript en la vista. Verificar el cambio de páginas y filtros en QA05.
- La búsqueda API permitía 50 resultados; se limita a 10 según el enunciado. La interfaz aún envía limit=50 pero el servidor aplica el máximo.
- Se reutilizó el middleware de errores y se añadió logging de excepción; la ruta directa /Error/500 prueba la vista, no una excepción real.
- No se verificó compilación ni ejecución SQL Server en el entorno de preparación; realizar QA01 en Windows.

## Evidencias
Guardar capturas de compilación, migraciones, datos iniciales, roles, pedido/totales, stock, validaciones y errores. Registrar fallos con pasos para reproducir, resultado esperado/real y responsable. No incluir contraseñas personales ni cadenas de conexión privadas.
