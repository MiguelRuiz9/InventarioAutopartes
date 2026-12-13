using System.Data;
using InventarioAutopartes.Models;
using Microsoft.Data.SqlClient;

namespace InventarioAutopartes.Data
{
    public class ProductoRepository
    {
        private readonly string cadena;

        public ProductoRepository(IConfiguration configuration)
        {
            cadena = configuration.GetConnectionString("InventarioDB")
                ?? throw new InvalidOperationException("No existe la cadena de conexión");
        }

        public async Task<List<Producto>> Listar(string? buscar, CancellationToken ct)
        {
            var lista = new List<Producto>();
            await using var cn = new SqlConnection(cadena);
            await using var cmd = new SqlCommand("Producto_Listar", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@Buscar", SqlDbType.NVarChar, 100).Value = (object?)buscar ?? DBNull.Value;
            await cn.OpenAsync(ct);
            await using var dr = await cmd.ExecuteReaderAsync(ct);
            while (await dr.ReadAsync(ct)) lista.Add(Mapper(dr));
            return lista;
        }

        // Productos con stock menor o igual al stock mínimo
        public async Task<List<Producto>> StockBajo(CancellationToken ct)
        {
            var lista = new List<Producto>();
            await using var cn = new SqlConnection(cadena);
            await using var cmd = new SqlCommand("Producto_StockBajo", cn) { CommandType = CommandType.StoredProcedure };
            await cn.OpenAsync(ct);
            await using var dr = await cmd.ExecuteReaderAsync(ct);
            while (await dr.ReadAsync(ct)) lista.Add(Mapper(dr));
            return lista;
        }

        public async Task<Producto?> Obtener(int id, CancellationToken ct)
        {
            await using var cn = new SqlConnection(cadena);
            await using var cmd = new SqlCommand("Producto_Obtener", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@ProductoId", SqlDbType.Int).Value = id;
            await cn.OpenAsync(ct);
            await using var dr = await cmd.ExecuteReaderAsync(ct);
            return await dr.ReadAsync(ct) ? Mapper(dr) : null;
        }

        // Registra (id = 0) o actualiza (id > 0). El stock no se toca aquí.
        public async Task Guardar(Producto p, CancellationToken ct)
        {
            var procedimiento = p.ProductoId == 0 ? "Producto_Registrar" : "Producto_Actualizar";
            await using var cn = new SqlConnection(cadena);
            await using var cmd = new SqlCommand(procedimiento, cn) { CommandType = CommandType.StoredProcedure };
            if (p.ProductoId > 0) cmd.Parameters.Add("@ProductoId", SqlDbType.Int).Value = p.ProductoId;
            cmd.Parameters.Add("@Codigo", SqlDbType.VarChar, 20).Value = p.Codigo;
            cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 120).Value = p.Nombre;
            cmd.Parameters.Add("@CategoriaId", SqlDbType.Int).Value = p.CategoriaId;
            cmd.Parameters.Add("@Marca", SqlDbType.NVarChar, 50).Value = (object?)p.Marca ?? DBNull.Value;
            cmd.Parameters.Add("@Precio", SqlDbType.Decimal).Value = p.Precio;
            cmd.Parameters.Add("@StockMinimo", SqlDbType.Int).Value = p.StockMinimo;
            await cn.OpenAsync(ct);
            await cmd.ExecuteNonQueryAsync(ct);
        }

        public async Task Eliminar(int id, CancellationToken ct)
        {
            await using var cn = new SqlConnection(cadena);
            await using var cmd = new SqlCommand("Producto_Eliminar", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@ProductoId", SqlDbType.Int).Value = id;
            await cn.OpenAsync(ct);
            await cmd.ExecuteNonQueryAsync(ct);
        }

        private static Producto Mapper(SqlDataReader dr) => new()
        {
            ProductoId = Convert.ToInt32(dr["ProductoId"]),
            Codigo = dr["Codigo"].ToString()!,
            Nombre = dr["Nombre"].ToString()!,
            CategoriaId = Convert.ToInt32(dr["CategoriaId"]),
            Categoria = dr["Categoria"].ToString()!,
            Marca = dr["Marca"] as string,
            Precio = Convert.ToDecimal(dr["Precio"]),
            Stock = Convert.ToInt32(dr["Stock"]),
            StockMinimo = Convert.ToInt32(dr["StockMinimo"])
        };
    }
}
