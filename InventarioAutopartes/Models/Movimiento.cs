namespace InventarioAutopartes.Models
{
    // Nota de ingreso o nota de salida
    public class Movimiento
    {
        public int MovimientoId { get; set; }
        public string Numero { get; set; } = "";
        public string Tipo { get; set; } = "";          // INGRESO | SALIDA
        public DateTime Fecha { get; set; }
        public string? Proveedor { get; set; }
        public string? Documento { get; set; }
        public string? Destino { get; set; }
        public string? Observacion { get; set; }
        public string Estado { get; set; } = "";        // REGISTRADO | PENDIENTE | APROBADO | RECHAZADO
        public string Usuario { get; set; } = "";
        public string? AprobadoPor { get; set; }
        public DateTime? FechaAprobacion { get; set; }
        public string? MotivoRechazo { get; set; }
        public int TotalUnidades { get; set; }

        public List<MovimientoDetalle> Detalle { get; set; } = new();
    }

    public class MovimientoDetalle
    {
        public string Codigo { get; set; } = "";
        public string Producto { get; set; } = "";
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
        public decimal Subtotal { get; set; }
    }

    // Datos que envía la página por AJAX (JSON) para registrar una nota
    public class MovimientoRequest
    {
        public string Tipo { get; set; } = "";
        public int? ProveedorId { get; set; }
        public string? Documento { get; set; }
        public string? Destino { get; set; }
        public string? Observacion { get; set; }
        public List<ItemRequest> Items { get; set; } = new();
    }

    public class ItemRequest
    {
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
    }
}
