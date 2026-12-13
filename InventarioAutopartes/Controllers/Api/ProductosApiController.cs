using InventarioAutopartes.Data;
using InventarioAutopartes.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventarioAutopartes.Controllers.Api
{
    [ApiController]
    [Route("api/productos")]
    [Authorize]
    public class ProductosApiController : ControllerBase
    {
        private readonly ProductoRepository repo;

        public ProductosApiController(ProductoRepository repo)
        {
            this.repo = repo;
        }

        // GET api/productos  o  api/productos?buscar=filtro
        [HttpGet]
        public async Task<ActionResult<List<Producto>>> Listar(string? buscar, CancellationToken ct)
            => Ok(await repo.Listar(buscar, ct));

        // GET api/productos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Producto>> Obtener(int id, CancellationToken ct)
        {
            var producto = await repo.Obtener(id, ct);
            if (producto is null) return NotFound();
            return Ok(producto);
        }
    }
}
