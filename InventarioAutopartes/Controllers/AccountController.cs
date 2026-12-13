using System.Security.Claims;
using InventarioAutopartes.Data;
using InventarioAutopartes.Helpers;
using InventarioAutopartes.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace InventarioAutopartes.Controllers
{
    public class AccountController : Controller
    {
        private readonly UsuarioRepository repo;

        public AccountController(UsuarioRepository repo)
        {
            this.repo = repo;
        }

        [HttpGet]
        public IActionResult Login() => View(new LoginVm());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVm m, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(m);

            try
            {
                var usuario = await repo.Login(m.Usuario, Seguridad.Cifrar(m.Clave), ct);
                if (usuario is null)
                {
                    ViewBag.Error = "Usuario o contraseña incorrectos.";
                    return View(m);
                }

                // Datos del usuario que se guardan en la cookie
                var claims = new List<Claim>
                {
                    new(ClaimTypes.NameIdentifier, usuario.UsuarioId.ToString()),
                    new(ClaimTypes.Name, usuario.NombreCompleto),
                    new(ClaimTypes.Role, usuario.Rol)
                };
                var identidad = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identidad));

                return RedirectToAction("Index", "Home");
            }
            catch (SqlException ex)
            {
                ViewBag.Error = "No se pudo conectar a la base de datos: " + ex.Message;
                return View(m);
            }
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        public IActionResult AccesoDenegado() => View();
    }
}
