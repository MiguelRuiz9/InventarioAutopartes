using System.Security.Claims;
using InventarioAutopartes.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace InventarioAutopartes.Controllers
{
    [Authorize]
    public class MovimientosController : Controller
    {
        private readonly MovimientoRepository repo;
        private readonly ProveedorRepository proveedores;

        public MovimientosController(MovimientoRepository repo, ProveedorRepository proveedores)
        {
            this.repo = repo;
            this.proveedores = proveedores;
        }

        // Lista de notas (filtro por tipo o estado)
        public async Task<IActionResult> Index(string? tipo, string? estado, CancellationToken ct)
        {
            ViewBag.Tipo = tipo;
            ViewBag.Estado = estado;
            return View(await repo.Listar(tipo, estado, ct));
        }

        // Páginas para registrar (el guardado se hace por AJAX a la API)
        [Authorize(Roles = "Administrador,Almacenero")]
        public async Task<IActionResult> Ingreso(CancellationToken ct)
        {
            ViewBag.Tipo = "INGRESO";
            ViewBag.Proveedores = await proveedores.Listar(ct);
            return View("Registrar");
        }

        [Authorize(Roles = "Administrador,Almacenero")]
        public IActionResult Salida()
        {
            ViewBag.Tipo = "SALIDA";
            return View("Registrar");
        }

        public async Task<IActionResult> Detalle(int id, CancellationToken ct)
        {
            var movimiento = await repo.Obtener(id, ct);
            if (movimiento is null) return NotFound();
            return View(movimiento);
        }

        // El Jefe de Almacén aprueba la salida: recién ahí se descuenta el stock
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador,JefeAlmacen")]
        public async Task<IActionResult> Aprobar(int id, CancellationToken ct)
        {
            try
            {
                await repo.Aprobar(id, UsuarioId(), ct);
                TempData["Ok"] = "Salida aprobada. El stock fue descontado.";
            }
            catch (SqlException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Detalle), new { id });
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador,JefeAlmacen")]
        public async Task<IActionResult> Rechazar(int id, string motivo, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(motivo))
            {
                TempData["Error"] = "Ingrese el motivo del rechazo.";
                return RedirectToAction(nameof(Detalle), new { id });
            }
            try
            {
                await repo.Rechazar(id, UsuarioId(), motivo, ct);
                TempData["Ok"] = "Salida rechazada.";
            }
            catch (SqlException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Detalle), new { id });
        }

        private int UsuarioId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }
}
