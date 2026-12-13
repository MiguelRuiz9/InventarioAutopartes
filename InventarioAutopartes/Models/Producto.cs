namespace InventarioAutopartes.Models
{
    public class Producto
    {
        public int ProductoId { get; set; }
        public string Codigo { get; set; } = "";
        public string Nombre { get; set; } = "";
        public int CategoriaId { get; set; }
        public string Categoria { get; set; } = "";
        public string? Marca { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public int StockMinimo { get; set; }

        public bool StockBajo => Stock <= StockMinimo;
    }
}
