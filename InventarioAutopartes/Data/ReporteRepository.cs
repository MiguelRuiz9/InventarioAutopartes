using System.Data;
using InventarioAutopartes.Models;
using Microsoft.Data.SqlClient;

namespace InventarioAutopartes.Data
{
    public class ReporteRepository
    {
        private readonly string cadena;

        public ReporteRepository(IConfiguration configuration)
        {
            cadena = configuration.GetConnectionString("InventarioDB")
                ?? throw new InvalidOperationException("No existe la cadena de conexión");
        }

        // Números del panel de inicio
        public async Task<Resumen> Resumen(CancellationToken ct)
        {
            await using var cn = new SqlConnection(cadena);
            await using var cmd = new SqlCommand("Dashboard_Resumen", cn) { CommandType = CommandType.StoredProcedure };
            await cn.OpenAsync(ct);
            await using var dr = await cmd.ExecuteReaderAsync(ct);
            await dr.ReadAsync(ct);
            return new Resumen
            {
                TotalProductos = Convert.ToInt32(dr["TotalProductos"]),
                TotalUnidades = Convert.ToInt32(dr["TotalUnidades"]),
                ValorInventario = Convert.ToDecimal(dr["ValorInventario"]),
                StockBajo = Convert.ToInt32(dr["StockBajo"]),
                SalidasPendientes = Convert.ToInt32(dr["SalidasPendientes"])
            };
        }

        // Entradas, salidas y saldo de un producto
        public async Task<List<Kardex>> Kardex(int productoId, CancellationToken ct)
        {
            var lista = new List<Kardex>();
            await using var cn = new SqlConnection(cadena);
            await using var cmd = new SqlCommand("Kardex_Listar", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@ProductoId", SqlDbType.Int).Value = productoId;
            await cn.OpenAsync(ct);
            await using var dr = await cmd.ExecuteReaderAsync(ct);
            while (await dr.ReadAsync(ct))
            {
                lista.Add(new Kardex
                {
                    Fecha = Convert.ToDateTime(dr["Fecha"]),
                    Numero = dr["Numero"].ToString()!,
                    Tipo = dr["Tipo"].ToString()!,
                    Referencia = dr["Referencia"] as string,
                    Entrada = Convert.ToInt32(dr["Entrada"]),
                    Salida = Convert.ToInt32(dr["Salida"]),
                    Saldo = Convert.ToInt32(dr["Saldo"])
                });
            }
            return lista;
        }
    }
}
