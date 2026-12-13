namespace InventarioAutopartes.Models
{
    public class Proveedor
    {
        public int ProveedorId { get; set; }
        public string Ruc { get; set; } = "";
        public string RazonSocial { get; set; } = "";
        public string? Telefono { get; set; }
        public string? Correo { get; set; }
    }
}
