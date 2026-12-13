using System.Data;
using InventarioAutopartes.Models;
using Microsoft.Data.SqlClient;

namespace InventarioAutopartes.Data
{
    public class UsuarioRepository
    {
        private readonly string cadena;

        // Inyección de dependencias para obtener la cadena de conexión
        public UsuarioRepository(IConfiguration configuration)
        {
            cadena = configuration.GetConnectionString("InventarioDB")
                ?? throw new InvalidOperationException("No existe la cadena de conexión");
        }

        public async Task<Usuario?> Login(string nombreUsuario, string clave, CancellationToken ct)
        {
            await using var cn = new SqlConnection(cadena);
            await using var cmd = new SqlCommand("Usuario_Login", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@NombreUsuario", SqlDbType.NVarChar, 30).Value = nombreUsuario;
            cmd.Parameters.Add("@Clave", SqlDbType.Char, 64).Value = clave;
            await cn.OpenAsync(ct);
            await using var dr = await cmd.ExecuteReaderAsync(ct);
            return await dr.ReadAsync(ct) ? Mapper(dr) : null;
        }

        public async Task<List<Usuario>> Listar(CancellationToken ct)
        {
            var lista = new List<Usuario>();
            await using var cn = new SqlConnection(cadena);
            await using var cmd = new SqlCommand("Usuario_Listar", cn) { CommandType = CommandType.StoredProcedure };
            await cn.OpenAsync(ct);
            await using var dr = await cmd.ExecuteReaderAsync(ct);
            while (await dr.ReadAsync(ct)) lista.Add(Mapper(dr));
            return lista;
        }

        public async Task<Usuario?> Obtener(int id, CancellationToken ct)
        {
            await using var cn = new SqlConnection(cadena);
            await using var cmd = new SqlCommand("Usuario_Obtener", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = id;
            await cn.OpenAsync(ct);
            await using var dr = await cmd.ExecuteReaderAsync(ct);
            return await dr.ReadAsync(ct) ? Mapper(dr) : null;
        }

        // Registra (id = 0) o actualiza (id > 0). Si clave es null al actualizar, no se cambia.
        public async Task Guardar(Usuario u, string? clave, CancellationToken ct)
        {
            var procedimiento = u.UsuarioId == 0 ? "Usuario_Registrar" : "Usuario_Actualizar";
            await using var cn = new SqlConnection(cadena);
            await using var cmd = new SqlCommand(procedimiento, cn) { CommandType = CommandType.StoredProcedure };
            if (u.UsuarioId > 0) cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = u.UsuarioId;
            cmd.Parameters.Add("@Nombres", SqlDbType.NVarChar, 60).Value = u.Nombres;
            cmd.Parameters.Add("@Apellidos", SqlDbType.NVarChar, 60).Value = u.Apellidos;
            cmd.Parameters.Add("@NombreUsuario", SqlDbType.NVarChar, 30).Value = u.NombreUsuario;
            cmd.Parameters.Add("@Clave", SqlDbType.Char, 64).Value = (object?)clave ?? DBNull.Value;
            cmd.Parameters.Add("@RolId", SqlDbType.Int).Value = u.RolId;
            await cn.OpenAsync(ct);
            await cmd.ExecuteNonQueryAsync(ct);
        }

        public async Task CambiarEstado(int id, CancellationToken ct)
        {
            await using var cn = new SqlConnection(cadena);
            await using var cmd = new SqlCommand("Usuario_CambiarEstado", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = id;
            await cn.OpenAsync(ct);
            await cmd.ExecuteNonQueryAsync(ct);
        }

        public async Task<List<Rol>> ListarRoles(CancellationToken ct)
        {
            var lista = new List<Rol>();
            await using var cn = new SqlConnection(cadena);
            await using var cmd = new SqlCommand("Rol_Listar", cn) { CommandType = CommandType.StoredProcedure };
            await cn.OpenAsync(ct);
            await using var dr = await cmd.ExecuteReaderAsync(ct);
            while (await dr.ReadAsync(ct))
                lista.Add(new Rol { RolId = Convert.ToInt32(dr["RolId"]), Nombre = dr["Nombre"].ToString()! });
            return lista;
        }

        private static Usuario Mapper(SqlDataReader dr) => new()
        {
            UsuarioId = Convert.ToInt32(dr["UsuarioId"]),
            Nombres = dr["Nombres"].ToString()!,
            Apellidos = dr["Apellidos"].ToString()!,
            NombreUsuario = dr["NombreUsuario"].ToString()!,
            RolId = Convert.ToInt32(dr["RolId"]),
            Rol = dr["Rol"].ToString()!,
            Activo = Convert.ToBoolean(dr["Activo"])
        };
    }
}
