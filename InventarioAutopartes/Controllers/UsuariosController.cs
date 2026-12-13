using InventarioAutopartes.Data;
using InventarioAutopartes.Helpers;
using InventarioAutopartes.Models;
using InventarioAutopartes.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;

namespace InventarioAutopartes.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class UsuariosController : Controller
    {
        private readonly UsuarioRepository repo;

        public UsuariosController(UsuarioRepository repo)
        {
            this.repo = repo;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
            => View(await repo.Listar(ct));

        public async Task<IActionResult> Crear(CancellationToken ct)
            => View("Formulario", await CargarRoles(new UsuarioVm(), ct));

        public async Task<IActionResult> Editar(int id, CancellationToken ct)
        {
            var u = await repo.Obtener(id, ct);
            if (u is null) return NotFound();

            var vm = new UsuarioVm
            {
                UsuarioId = u.UsuarioId,
                Nombres = u.Nombres,
                Apellidos = u.Apellidos,
                NombreUsuario = u.NombreUsuario,
                RolId = u.RolId
            };
            return View("Formulario", await CargarRoles(vm, ct));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Guardar(UsuarioVm m, CancellationToken ct)
        {
            if (m.UsuarioId == 0 && string.IsNullOrWhiteSpace(m.Clave))
                ModelState.AddModelError(nameof(m.Clave), "Ingrese la contraseña.");

            if (!ModelState.IsValid) return View("Formulario", await CargarRoles(m, ct));

            var usuario = new Usuario
            {
                UsuarioId = m.UsuarioId,
                Nombres = m.Nombres,
                Apellidos = m.Apellidos,
                NombreUsuario = m.NombreUsuario,
                RolId = m.RolId
            };
            var clave = string.IsNullOrWhiteSpace(m.Clave) ? null : Seguridad.Cifrar(m.Clave);

            try
            {
                await repo.Guardar(usuario, clave, ct);
                TempData["Ok"] = "Usuario guardado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (SqlException ex)
            {
                ViewBag.Error = ex.Message;
                return View("Formulario", await CargarRoles(m, ct));
            }
        }

        // Activa o desactiva el usuario
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id, CancellationToken ct)
        {
            await repo.CambiarEstado(id, ct);
            TempData["Ok"] = "Estado del usuario actualizado.";
            return RedirectToAction(nameof(Index));
        }

        private async Task<UsuarioVm> CargarRoles(UsuarioVm vm, CancellationToken ct)
        {
            vm.Roles = (await repo.ListarRoles(ct))
                .Select(r => new SelectListItem(r.Nombre, r.RolId.ToString()))
                .ToList();
            return vm;
        }
    }
}
