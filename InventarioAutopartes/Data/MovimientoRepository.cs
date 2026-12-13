using System.Data;
using InventarioAutopartes.Models;
using Microsoft.Data.SqlClient;

namespace InventarioAutopartes.Data
{
    public class MovimientoRepository
    {
        private readonly string cadena;

        public MovimientoRepository(IConfiguration configuration)
        {
            cadena = configuration.GetConnectionString("InventarioDB")
                ?? throw new InvalidOperationException("No existe la cadena de conexión");
        }

        // Registra la cabecera y todos los productos en UNA transacción:
        // si un producto falla (ej. stock insuficiente) no se guarda nada.
        public async Task<(int Id, string Numero)> Registrar(MovimientoRequest m, int usuarioId, CancellationToken ct)
        {
            await using var cn = new SqlConnection(cadena);
            await cn.OpenAsync(ct);
            using var transaccion = cn.BeginTransaction();
            try
            {
                // 1. Cabecera
                await using var cmd = new SqlCommand("Movimiento_Registrar", cn, transaccion) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.Add("@Tipo", SqlDbType.VarChar, 10).Value = m.Tipo;
                cmd.Parameters.Add("@ProveedorId", SqlDbType.Int).Value = (object?)m.ProveedorId ?? DBNull.Value;
                cmd.Parameters.Add("@Documento", SqlDbType.NVarChar, 30).Value = (object?)m.Documento ?? DBNull.Value;
                cmd.Parameters.Add("@Destino", SqlDbType.NVarChar, 100).Value = (object?)m.Destino ?? DBNull.Value;
                cmd.Parameters.Add("@Observacion", SqlDbType.NVarChar, 200).Value = (object?)m.Observacion ?? DBNull.Value;
                cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
                cmd.Parameters.Add("@MovimientoId", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@Numero", SqlDbType.VarChar, 12).Direction = ParameterDirection.Output;
                await cmd.ExecuteNonQueryAsync(ct);

                int id = Convert.ToInt32(cmd.Parameters["@MovimientoId"].Value);
                string numero = Convert.ToString(cmd.Parameters["@Numero"].Value)!;

                // 2. Detalle: un registro por cada producto
                foreach (var item in m.Items)
                {
                    await using var det = new SqlCommand("Movimiento_AgregarDetalle", cn, transaccion) { CommandType = CommandType.StoredProcedure };
                    det.Parameters.Add("@MovimientoId", SqlDbType.Int).Value = id;
                    det.Parameters.Add("@ProductoId", SqlDbType.Int).Value = item.ProductoId;
                    det.Parameters.Add("@Cantidad", SqlDbType.Int).Value = item.Cantidad;
                    await det.ExecuteNonQueryAsync(ct);
                }

                transaccion.Commit();      // todo bien: se confirma
                return (id, numero);
            }
            catch
            {
                transaccion.Rollback();    // algo falló: se deshace todo
                throw;
            }
        }

        public async Task Aprobar(int id, int usuarioId, CancellationToken ct)
        {
            await using var cn = new SqlConnection(cadena);
            await using var cmd = new SqlCommand("Movimiento_Aprobar", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@MovimientoId", SqlDbType.Int).Value = id;
            cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
            await cn.OpenAsync(ct);
            await cmd.ExecuteNonQueryAsync(ct);
        }

        public async Task Rechazar(int id, int usuarioId, string motivo, CancellationToken ct)
        {
            await using var cn = new SqlConnection(cadena);
            await using var cmd = new SqlCommand("Movimiento_Rechazar", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@MovimientoId", SqlDbType.Int).Value = id;
            cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
            cmd.Parameters.Add("@Motivo", SqlDbType.NVarChar, 200).Value = motivo;
            await cn.OpenAsync(ct);
            await cmd.ExecuteNonQueryAsync(ct);
        }

        public async Task<List<Movimiento>> Listar(string? tipo, string? estado, CancellationToken ct)
        {
            var lista = new List<Movimiento>();
            await using var cn = new SqlConnection(cadena);
            await using var cmd = new SqlCommand("Movimiento_Listar", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@Tipo", SqlDbType.VarChar, 10).Value = (object?)tipo ?? DBNull.Value;
            cmd.Parameters.Add("@Estado", SqlDbType.VarChar, 10).Value = (object?)estado ?? DBNull.Value;
            await cn.OpenAsync(ct);
            await using var dr = await cmd.ExecuteReaderAsync(ct);
            while (await dr.ReadAsync(ct)) lista.Add(Mapper(dr));
            return lista;
        }

        // Cabecera + detalle de una nota
        public async Task<Movimiento?> Obtener(int id, CancellationToken ct)
        {
            await using var cn = new SqlConnection(cadena);
            await cn.OpenAsync(ct);

            Movimiento? m;
            await using (var cmd = new SqlCommand("Movimiento_Obtener", cn) { CommandType = CommandType.StoredProcedure })
            {
                cmd.Parameters.Add("@MovimientoId", SqlDbType.Int).Value = id;
                await using var dr = await cmd.ExecuteReaderAsync(ct);
                m = await dr.ReadAsync(ct) ? Mapper(dr) : null;
            }
            if (m is null) return null;

            await using var cmdDet = new SqlCommand("Movimiento_Detalle", cn) { CommandType = CommandType.StoredProcedure };
            cmdDet.Parameters.Add("@MovimientoId", SqlDbType.Int).Value = id;
            await using var drDet = await cmdDet.ExecuteReaderAsync(ct);
            while (await drDet.ReadAsync(ct))
            {
                m.Detalle.Add(new MovimientoDetalle
                {
                    Codigo = drDet["Codigo"].ToString()!,
                    Producto = drDet["Producto"].ToString()!,
                    Cantidad = Convert.ToInt32(drDet["Cantidad"]),
                    Precio = Convert.ToDecimal(drDet["Precio"]),
                    Subtotal = Convert.ToDecimal(drDet["Subtotal"])
                });
            }
            return m;
        }

        private static Movimiento Mapper(SqlDataReader dr) => new()
        {
            MovimientoId = Convert.ToInt32(dr["MovimientoId"]),
            Numero = dr["Numero"].ToString()!,
            Tipo = dr["Tipo"].ToString()!,
            Fecha = Convert.ToDateTime(dr["Fecha"]),
            Proveedor = dr["Proveedor"] as string,
            Documento = dr["Documento"] as string,
            Destino = dr["Destino"] as string,
            Observacion = dr["Observacion"] as string,
            Estado = dr["Estado"].ToString()!,
            Usuario = dr["Usuario"].ToString()!,
            AprobadoPor = dr["AprobadoPor"] as string,
            FechaAprobacion = dr["FechaAprobacion"] as DateTime?,
            MotivoRechazo = dr["MotivoRechazo"] as string,
            TotalUnidades = dr["TotalUnidades"] as int? ?? 0
        };
    }
}
