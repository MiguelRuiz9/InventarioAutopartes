using System.ComponentModel.DataAnnotations;

namespace InventarioAutopartes.ViewModels
{
    public class ProveedorVm
    {
        public int ProveedorId { get; set; }

        [Required(ErrorMessage = "Ingrese el RUC.")]
        [RegularExpression(@"^\d{11}$", ErrorMessage = "El RUC debe tener 11 dígitos.")]
        [Display(Name = "RUC")]
        public string Ruc { get; set; } = "";

        [Required(ErrorMessage = "Ingrese la razón social.")]
        [StringLength(120, ErrorMessage = "Máximo 120 caracteres.")]
        [Display(Name = "Razón social")]
        public string RazonSocial { get; set; } = "";

        [RegularExpression(@"^\d{7,15}$", ErrorMessage = "Solo números (7 a 15 dígitos).")]
        [Display(Name = "Teléfono")]
        public string? Telefono { get; set; }

        [EmailAddress(ErrorMessage = "Correo no válido.")]
        public string? Correo { get; set; }
    }
}
