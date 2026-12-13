using InventarioAutopartes.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventarioAutopartes.Controllers
{
    [Authorize]
    public class ReportesController : Controller
    {
        private readonly ReporteRepository reportes;
        private readonly ProductoRepository productos;

        public ReportesController(ReporteRepository reportes, ProductoRepository productos)
        {
            this.reportes = reportes;
            this.productos = productos;
        }

        public async Task<IActionResult> Kardex(int? productoId, CancellationToken ct)
        {
            ViewBag.Productos = await productos.Listar(null, ct);
            ViewBag.ProductoId = productoId;

            if (productoId is null) return View(new List<Models.Kardex>());

            ViewBag.Producto = await productos.Obtener(productoId.Value, ct);
            return View(await reportes.Kardex(productoId.Value, ct));
        }

        public async Task<IActionResult> StockBajo(CancellationToken ct)
            => View(await productos.StockBajo(ct));
    }
}
