using System.Security.Claims;
using InventarioAutopartes.Data;
using InventarioAutopartes.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace InventarioAutopartes.Controllers.Api
{
    [ApiController]
    [Route("api/movimientos")]
    [Authorize]
    public class MovimientosApiController : ControllerBase
    {
        private readonly MovimientoRepository repo;

        public MovimientosApiController(MovimientoRepository repo)
        {
            this.repo = repo;
        }

        // GET api/movimientos?tipo=SALIDA&estado=PENDIENTE
        [HttpGet]
        public async Task<ActionResult<List<Movimiento>>> Listar(string? tipo, string? estado, CancellationToken ct)
            => Ok(await repo.Listar(tipo, estado, ct));

        // GET api/movimientos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Movimiento>> Obtener(int id, CancellationToken ct)
        {
            var movimiento = await repo.Obtener(id, ct);
            if (movimiento is null) return NotFound();
            return Ok(movimiento);
        }

        // POST api/movimientos   (recibe la nota en JSON desde la página)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador,Almacenero")]
        public async Task<IActionResult> Registrar(MovimientoRequest m, CancellationToken ct)
        {
            // Validaciones
            if (m.Tipo != "INGRESO" && m.Tipo != "SALIDA")
                return BadRequest(new { mensaje = "Tipo de movimiento no válido." });
            if (m.Items.Count == 0)
                return BadRequest(new { mensaje = "Agregue al menos un producto." });
            if (m.Items.Select(i => i.ProductoId).Distinct().Count() != m.Items.Count)
                return BadRequest(new { mensaje = "Hay productos repetidos." });
            if (m.Tipo == "INGRESO" && (m.ProveedorId is null || string.IsNullOrWhiteSpace(m.Documento)))
                return BadRequest(new { mensaje = "Seleccione el proveedor e ingrese la guía o factura." });
            if (m.Tipo == "SALIDA" && string.IsNullOrWhiteSpace(m.Destino))
                return BadRequest(new { mensaje = "Ingrese el destino de la salida." });

            try
            {
                int usuarioId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                var (id, numero) = await repo.Registrar(m, usuarioId, ct);

                var mensaje = m.Tipo == "INGRESO"
                    ? $"Nota de ingreso {numero} registrada. El stock fue actualizado."
                    : $"Nota de salida {numero} registrada. Queda pendiente de aprobación del Jefe de Almacén.";
                return Ok(new { movimientoId = id, numero, mensaje });
            }
            catch (SqlException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}
