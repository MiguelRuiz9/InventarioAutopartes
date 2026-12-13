using System.ComponentModel.DataAnnotations;

namespace InventarioAutopartes.ViewModels
{
    public class LoginVm
    {
        [Required(ErrorMessage = "Ingrese su usuario.")]
        public string Usuario { get; set; } = "";

        [Required(ErrorMessage = "Ingrese su contraseña.")]
        [DataType(DataType.Password)]
        public string Clave { get; set; } = "";
    }
}
