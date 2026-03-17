using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using PoliclinicoPV.Models;

namespace PoliclinicoPV.DataAccess
{
    public class MonturaDAL
    {
        public List<Montura> ObtenerTodos(bool soloActivos = false)
        {
            var lista = new List<Montura>();
            string sql = soloActivos
                ? "SELECT * FROM monturas WHERE estado = 'ACTIVO' ORDER BY marca, descripcion"
                : "SELECT * FROM monturas ORDER BY marca, descripcion";

            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read()) lista.Add(Mapear(r));
            }
            return lista;
        }

        public List<Montura> Buscar(string texto)
        {
            var lista = new List<Montura>();
            string sql = @"SELECT * FROM monturas
                           WHERE (marca LIKE @t OR descripcion LIKE @t OR codigo LIKE @t)
                             AND estado = 'ACTIVO'
                           ORDER BY marca LIMIT 50";
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@t", $"%{texto}%");
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) lista.Add(Mapear(r));
            }
            return lista;
        }

        // VERIFICA SI SE REPITE EL CODIGO EN EL BD
        public bool ExisteCodigo(string codigo, int idExcluir = 0)
        {
            string sql = @"SELECT COUNT(*) FROM monturas
                   WHERE codigo = @codigo
                     AND id_montura != @id";
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@codigo", codigo);
                cmd.Parameters.AddWithValue("@id", idExcluir);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        // Stock bajo — para alertas
        public List<Montura> ObtenerStockBajo()
        {
            var lista = new List<Montura>();
            string sql = @"SELECT * FROM monturas
                           WHERE stock_actual <= stock_minimo AND estado = 'ACTIVO'
                           ORDER BY stock_actual";
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read()) lista.Add(Mapear(r));
            }
            return lista;
        }

        public int Insertar(Montura m)
        {
            string sql = @"INSERT INTO monturas
                           (codigo, marca, descripcion, precio, stock_actual, stock_minimo, estado)
                           VALUES (@codigo, @marca, @desc, @precio, @stock, @minimo, @estado);
                           SELECT LAST_INSERT_ID();";
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@codigo", (object)m.Codigo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@marca", m.Marca);
                cmd.Parameters.AddWithValue("@desc", m.Descripcion);
                cmd.Parameters.AddWithValue("@precio", m.Precio);
                cmd.Parameters.AddWithValue("@stock", m.StockActual);
                cmd.Parameters.AddWithValue("@minimo", m.StockMinimo);
                cmd.Parameters.AddWithValue("@estado", m.Estado);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public bool Actualizar(Montura m)
        {
            string sql = @"UPDATE monturas SET
                           codigo = @codigo, marca = @marca, descripcion = @desc,
                           precio = @precio, stock_minimo = @minimo, estado = @estado
                           WHERE id_montura = @id";
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@codigo", (object)m.Codigo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@marca", m.Marca);
                cmd.Parameters.AddWithValue("@desc", m.Descripcion);
                cmd.Parameters.AddWithValue("@precio", m.Precio);
                cmd.Parameters.AddWithValue("@minimo", m.StockMinimo);
                cmd.Parameters.AddWithValue("@estado", m.Estado);
                cmd.Parameters.AddWithValue("@id", m.IdMontura);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Actualizar solo el stock (se usa desde VentaDAL en la misma transacción)
        public bool ActualizarStock(MySqlConnection conn, MySqlTransaction tx,
                                    int idMontura, int nuevoStock)
        {
            string sql = "UPDATE monturas SET stock_actual = @stock WHERE id_montura = @id";
            using (var cmd = new MySqlCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@stock", nuevoStock);
                cmd.Parameters.AddWithValue("@id", idMontura);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Eliminar(int id)
        {
            string sql = "UPDATE monturas SET estado = 'INACTIVO' WHERE id_montura = @id";
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private Montura Mapear(MySqlDataReader r) => new Montura
        {
            IdMontura = Convert.ToInt32(r["id_montura"]),
            Codigo = r["codigo"] == DBNull.Value ? null : r["codigo"].ToString(),
            Marca = r["marca"].ToString(),
            Descripcion = r["descripcion"].ToString(),
            Precio = Convert.ToDecimal(r["precio"]),
            StockActual = Convert.ToInt32(r["stock_actual"]),
            StockMinimo = Convert.ToInt32(r["stock_minimo"]),
            Estado = r["estado"].ToString(),
            FechaRegistro = Convert.ToDateTime(r["fecha_registro"])
        };
    }
}
