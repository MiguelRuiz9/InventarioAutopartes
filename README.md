# Sistema de Control de Inventario – Comercial Autopartes S.A.C.

Aplicación web para gestionar el inventario de una tienda de autopartes: productos, proveedores, notas de ingreso y salida con aprobación, kardex y alertas de stock bajo.

**Tecnologías:** ASP.NET Core 10 MVC · Web API · ADO.NET · SQL Server · Bootstrap · jQuery/AJAX

> Proyecto académico del curso *Desarrollo de Servicios Web I* (Ciclo 5).

## Capturas

### Inicio de sesión
![Inicio de sesión](docs/login.png)

### Productos
![Productos](docs/productos.png)

### Nota de salida
![Nota de salida](docs/nota-salida.png)

### Kardex
![Kardex](docs/kardex.png)


## Requisitos

- Visual Studio 2026 (o .NET 10 SDK)
- SQL Server / SQL Server Express y SSMS

## Cómo ejecutarlo

1. **Base de datos:** en SSMS abre `BaseDeDatos/BD_InventarioAutopartes.sql` y ejecútalo (F5).
   El script elimina y vuelve a crear la base con datos de prueba.
2. **Cadena de conexión:** en `InventarioAutopartes/appsettings.json` el servidor está configurado como `.\SQLEXPRESS01`.
   Cámbialo por el nombre de tu instancia si es diferente.
3. Abre `InventarioAutopartes.slnx` en Visual Studio y ejecuta el proyecto (F5).

## Usuarios de prueba

| Usuario | Contraseña | Perfil | Permisos |
|---|---|---|---|
| admin | Admin123 | Administrador | Acceso total |
| jefe | Jefe123 | Jefe de Almacén | Productos, categorías, proveedores y aprobar/rechazar salidas |
| almacen | Almacen123 | Almacenero | Registrar notas de ingreso y salida, consultar |

## Funcionalidades

- **Nota de ingreso:** registra mercadería recibida del proveedor; el stock aumenta al guardar.
- **Nota de salida:** registra mercadería enviada a talleres o sucursales. Queda en estado **PENDIENTE** y el stock se descuenta solo cuando el Jefe de Almacén la aprueba.
- **Kardex:** historial de entradas, salidas y saldo por producto.
- **Stock bajo:** lista de productos con stock igual o menor al mínimo.

## API REST

Todos los endpoints requieren haber iniciado sesión.

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/productos` | Lista los productos. Filtro opcional: `?buscar=texto` |
| GET | `/api/productos/{id}` | Obtiene un producto por su id |
| GET | `/api/movimientos` | Lista las notas de ingreso y salida. Filtros opcionales: `?tipo=INGRESO\|SALIDA` y `?estado=PENDIENTE` |
| GET | `/api/movimientos/{id}` | Obtiene una nota con su detalle |
| POST | `/api/movimientos` | Registra una nota de ingreso o salida en JSON. Solo Administrador y Almacenero (requiere token antifalsificación) |

## Estructura del proyecto

```
Controllers/              Controladores MVC
Controllers/Api/          Web API REST (productos y movimientos)
Data/                     Repositorios ADO.NET que ejecutan procedimientos almacenados
Models/                   Clases de datos
ViewModels/               Formularios con validaciones
Views/                    Vistas Razor (Bootstrap)
wwwroot/js/movimiento.js  Detalle de la nota con jQuery + AJAX + JSON
BaseDeDatos/              Script de creación de la base de datos
```

## Aspectos técnicos

- **Procedimientos almacenados** para todos los mantenimientos (`Listar`, `Obtener`, `Registrar`, `Actualizar`, `Eliminar`).
- **Transacciones en C#:** `MovimientoRepository.Registrar` usa `SqlTransaction` para guardar cabecera y detalle como una sola operación.
- **Transacciones en SQL:** `Movimiento_Aprobar` usa `BEGIN TRANSACTION / COMMIT`.
- **AJAX y JSON:** la nota carga productos con `$.getJSON` y se guarda con `$.ajax` (POST JSON).
- **Autorización por roles** con `[Authorize(Roles = "...")]`; el menú se adapta al perfil.
- **Inyección de dependencias:** los repositorios se registran en `Program.cs`.

## Autor

**Miguel Angel Ruiz Moncada** – [GitHub](https://github.com/MiguelRuiz9)

Desarrollado con apoyo de herramientas de IA como asistente de programación.