using InventarioAutopartes.Data;
using InventarioAutopartes.Models;
using InventarioAutopartes.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace InventarioAutopartes.Controllers
{
    [Authorize(Roles = "Administrador,JefeAlmacen")]
    public class CategoriasController : Controller
    {
        private readonly CategoriaRepository repo;

        public CategoriasController(CategoriaRepository repo)
        {
            this.repo = repo;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
            => View(await repo.Listar(ct));

        public IActionResult Crear() => View("Formulario", new CategoriaVm());

        public async Task<IActionResult> Editar(int id, CancellationToken ct)
        {
            var c = await repo.Obtener(id, ct);
            if (c is null) return NotFound();
            return View("Formulario", new CategoriaVm { CategoriaId = c.CategoriaId, Nombre = c.Nombre });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Guardar(CategoriaVm m, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View("Formulario", m);

            try
            {
                await repo.Guardar(new Categoria { CategoriaId = m.CategoriaId, Nombre = m.Nombre }, ct);
                TempData["Ok"] = "Categoría guardada correctamente.";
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
                TempData["Ok"] = "Categoría eliminada.";
            }
            catch (SqlException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
