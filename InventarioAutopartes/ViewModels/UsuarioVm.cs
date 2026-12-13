using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventarioAutopartes.ViewModels
{
    public class UsuarioVm
    {
        public int UsuarioId { get; set; }

        [Required(ErrorMessage = "Ingrese los nombres.")]
        [StringLength(60, ErrorMessage = "Máximo 60 caracteres.")]
        public string Nombres { get; set; } = "";

        [Required(ErrorMessage = "Ingrese los apellidos.")]
        [StringLength(60, ErrorMessage = "Máximo 60 caracteres.")]
        public string Apellidos { get; set; } = "";

        [Required(ErrorMessage = "Ingrese el usuario.")]
        [StringLength(30, MinimumLength = 4, ErrorMessage = "Entre 4 y 30 caracteres.")]
        [Display(Name = "Usuario")]
        public string NombreUsuario { get; set; } = "";

        // Obligatoria al crear. Al editar, si se deja vacía no se cambia.
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Mínimo 6 caracteres.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string? Clave { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un perfil.")]
        [Display(Name = "Perfil")]
        public int RolId { get; set; }

        public List<SelectListItem> Roles { get; set; } = new();
    }
}
