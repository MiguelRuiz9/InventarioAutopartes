using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventarioAutopartes.ViewModels
{
    public class ProductoVm
    {
        public int ProductoId { get; set; }

        [Required(ErrorMessage = "Ingrese el código.")]
        [StringLength(20, ErrorMessage = "Máximo 20 caracteres.")]
        [Display(Name = "Código")]
        public string Codigo { get; set; } = "";

        [Required(ErrorMessage = "Ingrese el nombre.")]
        [StringLength(120, ErrorMessage = "Máximo 120 caracteres.")]
        public string Nombre { get; set; } = "";

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione una categoría.")]
        [Display(Name = "Categoría")]
        public int CategoriaId { get; set; }

        [StringLength(50, ErrorMessage = "Máximo 50 caracteres.")]
        public string? Marca { get; set; }

        [Range(0.01, 100000, ErrorMessage = "El precio debe ser mayor a 0.")]
        [Display(Name = "Precio (S/)")]
        public decimal Precio { get; set; }

        [Range(0, 10000, ErrorMessage = "Valor entre 0 y 10000.")]
        [Display(Name = "Stock mínimo")]
        public int StockMinimo { get; set; } = 5;

        public List<SelectListItem> Categorias { get; set; } = new();
    }
}
