using System.Data;
using InventarioAutopartes.Models;
using Microsoft.Data.SqlClient;

namespace InventarioAutopartes.Data
{
    public class CategoriaRepository
    {
        private readonly string cadena;

        public CategoriaRepository(IConfiguration configuration)
        {
            cadena = configuration.GetConnectionString("InventarioDB")
                ?? throw new InvalidOperationException("No existe la cadena de conexión");
        }

        public async Task<List<Categoria>> Listar(CancellationToken ct)
        {
            var lista = new List<Categoria>();
            await using var cn = new SqlConnection(cadena);
            await using var cmd = new SqlCommand("Categoria_Listar", cn) { CommandType = CommandType.StoredProcedure };
            await cn.OpenAsync(ct);
            await using var dr = await cmd.ExecuteReaderAsync(ct);
            while (await dr.ReadAsync(ct)) lista.Add(Mapper(dr));
            return lista;
        }

        public async Task<Categoria?> Obtener(int id, CancellationToken ct)
        {
            await using var cn = new SqlConnection(cadena);
            await using var cmd = new SqlCommand("Categoria_Obtener", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@CategoriaId", SqlDbType.Int).Value = id;
            await cn.OpenAsync(ct);
            await using var dr = await cmd.ExecuteReaderAsync(ct);
            return await dr.ReadAsync(ct) ? Mapper(dr) : null;
        }

        // Registra (id = 0) o actualiza (id > 0)
        public async Task Guardar(Categoria c, CancellationToken ct)
        {
            var procedimiento = c.CategoriaId == 0 ? "Categoria_Registrar" : "Categoria_Actualizar";
            await using var cn = new SqlConnection(cadena);
            await using var cmd = new SqlCommand(procedimiento, cn) { CommandType = CommandType.StoredProcedure };
            if (c.CategoriaId > 0) cmd.Parameters.Add("@CategoriaId", SqlDbType.Int).Value = c.CategoriaId;
            cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 60).Value = c.Nombre;
            await cn.OpenAsync(ct);
            await cmd.ExecuteNonQueryAsync(ct);
        }

        public async Task Eliminar(int id, CancellationToken ct)
        {
            await using var cn = new SqlConnection(cadena);
            await using var cmd = new SqlCommand("Categoria_Eliminar", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@CategoriaId", SqlDbType.Int).Value = id;
            await cn.OpenAsync(ct);
            await cmd.ExecuteNonQueryAsync(ct);
        }

        private static Categoria Mapper(SqlDataReader dr) => new()
        {
            CategoriaId = Convert.ToInt32(dr["CategoriaId"]),
            Nombre = dr["Nombre"].ToString()!,
            Productos = Convert.ToInt32(dr["Productos"])
        };
    }
}
