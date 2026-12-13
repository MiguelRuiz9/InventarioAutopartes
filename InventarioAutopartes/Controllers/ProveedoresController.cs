using InventarioAutopartes.Data;
using InventarioAutopartes.Models;
using InventarioAutopartes.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace InventarioAutopartes.Controllers
{
    [Authorize(Roles = "Administrador,JefeAlmacen")]
    public class ProveedoresController : Controller
    {
        private readonly ProveedorRepository repo;

        public ProveedoresController(ProveedorRepository repo)
        {
            this.repo = repo;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
            => View(await repo.Listar(ct));

        public IActionResult Crear() => View("Formulario", new ProveedorVm());

        public async Task<IActionResult> Editar(int id, CancellationToken ct)
        {
            var p = await repo.Obtener(id, ct);
            if (p is null) return NotFound();
            return View("Formulario", new ProveedorVm
            {
                ProveedorId = p.ProveedorId,
                Ruc = p.Ruc,
                RazonSocial = p.RazonSocial,
                Telefono = p.Telefono,
                Correo = p.Correo
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Guardar(ProveedorVm m, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View("Formulario", m);

            var proveedor = new Proveedor
            {
                ProveedorId = m.ProveedorId,
                Ruc = m.Ruc,
                RazonSocial = m.RazonSocial,
                Telefono = m.Telefono,
                Correo = m.Correo
            };
            try
            {
                await repo.Guardar(proveedor, ct);
                TempData["Ok"] = "Proveedor guardado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (SqlException ex)
            {
                ViewBag.Error = ex.Message;
                return View("Formulario", m);
            }
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
        {
            try
            {
                await repo.Eliminar(id, ct);
                TempData["Ok"] = "Proveedor eliminado.";
            }
            catch (SqlException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
