namespace InventarioAutopartes.Models
{
    public class Kardex
    {
        public DateTime Fecha { get; set; }
        public string Numero { get; set; } = "";
        public string Tipo { get; set; } = "";
        public string? Referencia { get; set; }
        public int Entrada { get; set; }
        public int Salida { get; set; }
        public int Saldo { get; set; }
    }

    public class Resumen
    {
        public int TotalProductos { get; set; }
        public int TotalUnidades { get; set; }
        public decimal ValorInventario { get; set; }
        public int StockBajo { get; set; }
        public int SalidasPendientes { get; set; }
    }
}
