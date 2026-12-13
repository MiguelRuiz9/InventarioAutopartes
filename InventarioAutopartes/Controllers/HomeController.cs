using InventarioAutopartes.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventarioAutopartes.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ReporteRepository reportes;
        private readonly ProductoRepository productos;
        private readonly MovimientoRepository movimientos;

        public HomeController(ReporteRepository reportes, ProductoRepository productos, MovimientoRepository movimientos)
        {
            this.reportes = reportes;
            this.productos = productos;
            this.movimientos = movimientos;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            ViewBag.Resumen = await reportes.Resumen(ct);
            ViewBag.StockBajo = (await productos.StockBajo(ct)).Take(5).ToList();
            ViewBag.Movimientos = (await movimientos.Listar(null, null, ct)).Take(5).ToList();
            return View();
        }

        [AllowAnonymous]
        public IActionResult Error() => View();
    }
}
