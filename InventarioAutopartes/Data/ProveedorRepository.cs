using System.Data;
using InventarioAutopartes.Models;
using Microsoft.Data.SqlClient;

namespace InventarioAutopartes.Data
{
    public class ProveedorRepository
    {
        private readonly string cadena;

        public ProveedorRepository(IConfiguration configuration)
        {
            cadena = configuration.GetConnectionString("InventarioDB")
                ?? throw new InvalidOperationException("No existe la cadena de conexión");
        }

        public async Task<List<Proveedor>> Listar(CancellationToken ct)
        {
            var lista = new List<Proveedor>();
            await using var cn = new SqlConnection(cadena);
            await using var cmd = new SqlCommand("Proveedor_Listar", cn) { CommandType = CommandType.StoredProcedure };
            await cn.OpenAsync(ct);
            await using var dr = await cmd.ExecuteReaderAsync(ct);
            while (await dr.ReadAsync(ct)) lista.Add(Mapper(dr));
            return lista;
        }

        public async Task<Proveedor?> Obtener(int id, CancellationToken ct)
        {
            await using var cn = new SqlConnection(cadena);
            await using var cmd = new SqlCommand("Proveedor_Obtener", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@ProveedorId", SqlDbType.Int).Value = id;
            await cn.OpenAsync(ct);
            await using var dr = await cmd.ExecuteReaderAsync(ct);
            return await dr.ReadAsync(ct) ? Mapper(dr) : null;
        }

        // Registra (id = 0) o actualiza (id > 0)
        public async Task Guardar(Proveedor p, CancellationToken ct)
        {
            var procedimiento = p.ProveedorId == 0 ? "Proveedor_Registrar" : "Proveedor_Actualizar";
            await using var cn = new SqlConnection(cadena);
            await using var cmd = new SqlCommand(procedimiento, cn) { CommandType = CommandType.StoredProcedure };
            if (p.ProveedorId > 0) cmd.Parameters.Add("@ProveedorId", SqlDbType.Int).Value = p.ProveedorId;
            cmd.Parameters.Add("@Ruc", SqlDbType.Char, 11).Value = p.Ruc;
            cmd.Parameters.Add("@RazonSocial", SqlDbType.NVarChar, 120).Value = p.RazonSocial;
            cmd.Parameters.Add("@Telefono", SqlDbType.VarChar, 15).Value = (object?)p.Telefono ?? DBNull.Value;
            cmd.Parameters.Add("@Correo", SqlDbType.NVarChar, 100).Value = (object?)p.Correo ?? DBNull.Value;
            await cn.OpenAsync(ct);
            await cmd.ExecuteNonQueryAsync(ct);
        }

        public async Task Eliminar(int id, CancellationToken ct)
        {
            await using var cn = new SqlConnection(cadena);
            await using var cmd = new SqlCommand("Proveedor_Eliminar", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@ProveedorId", SqlDbType.Int).Value = id;
            await cn.OpenAsync(ct);
            await cmd.ExecuteNonQueryAsync(ct);
        }

        private static Proveedor Mapper(SqlDataReader dr) => new()
        {
            ProveedorId = Convert.ToInt32(dr["ProveedorId"]),
            Ruc = dr["Ruc"].ToString()!,
            RazonSocial = dr["RazonSocial"].ToString()!,
            Telefono = dr["Telefono"] as string,
            Correo = dr["Correo"] as string
        };
    }
}
