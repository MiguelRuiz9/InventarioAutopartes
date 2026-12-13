using System.ComponentModel.DataAnnotations;

namespace InventarioAutopartes.ViewModels
{
    public class CategoriaVm
    {
        public int CategoriaId { get; set; }

        [Required(ErrorMessage = "Ingrese el nombre.")]
        [StringLength(60, ErrorMessage = "Máximo 60 caracteres.")]
        public string Nombre { get; set; } = "";
    }
}
