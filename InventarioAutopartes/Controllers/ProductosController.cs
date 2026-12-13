using InventarioAutopartes.Data;
using InventarioAutopartes.Models;
using InventarioAutopartes.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;

namespace InventarioAutopartes.Controllers
{
    [Authorize]
    public class ProductosController : Controller
    {
        private readonly ProductoRepository repo;
        private readonly CategoriaRepository categorias;

        public ProductosController(ProductoRepository repo, CategoriaRepository categorias)
        {
            this.repo = repo;
            this.categorias = categorias;
        }

        // Todos los perfiles pueden ver los productos
        public async Task<IActionResult> Index(string? buscar, CancellationToken ct)
        {
            ViewBag.Buscar = buscar;
            return View(await repo.Listar(buscar, ct));
        }

        [Authorize(Roles = "Administrador,JefeAlmacen")]
        public async Task<IActionResult> Crear(CancellationToken ct)
            => View("Formulario", await CargarCategorias(new ProductoVm(), ct));

        [Authorize(Roles = "Administrador,JefeAlmacen")]
        public async Task<IActionResult> Editar(int id, CancellationToken ct)
        {
            var p = await repo.Obtener(id, ct);
            if (p is null) return NotFound();

            var vm = new ProductoVm
            {
                ProductoId = p.ProductoId,
                Codigo = p.Codigo,
                Nombre = p.Nombre,
                CategoriaId = p.CategoriaId,
                Marca = p.Marca,
                Precio = p.Precio,
                StockMinimo = p.StockMinimo
            };
            return View("Formulario", await CargarCategorias(vm, ct));
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador,JefeAlmacen")]
        public async Task<IActionResult> Guardar(ProductoVm m, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View("Formulario", await CargarCategorias(m, ct));

            var producto = new Producto
            {
                ProductoId = m.ProductoId,
                Codigo = m.Codigo.ToUpper(),
                Nombre = m.Nombre,
                CategoriaId = m.CategoriaId,
                Marca = m.Marca,
                Precio = m.Precio,
                StockMinimo = m.StockMinimo
            };
            try
            {
                await repo.Guardar(producto, ct);
                TempData["Ok"] = "Producto guardado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (SqlException ex)
            {
                ViewBag.Error = ex.Message;
                return View("Formulario", await CargarCategorias(m, ct));
            }
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador,JefeAlmacen")]
        public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
        {
            try
            {
                await repo.Eliminar(id, ct);
                TempData["Ok"] = "Producto eliminado.";
            }
            catch (SqlException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<ProductoVm> CargarCategorias(ProductoVm vm, CancellationToken ct)
        {
            vm.Categorias = (await categorias.Listar(ct))
                .Select(c => new SelectListItem(c.Nombre, c.CategoriaId.ToString()))
                .ToList();
            return vm;
        }
    }
}
