using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using PoliclinicoPV.Models;

namespace PoliclinicoPV.DataAccess
{
    public class MedicamentoDAL
    {
        public List<Medicamento> ObtenerTodos(bool soloActivos = false)
        {
            var lista = new List<Medicamento>();
            string sql = soloActivos
                ? "SELECT * FROM medicamentos WHERE estado = 'VIGENTE' ORDER BY nombre"
                : "SELECT * FROM medicamentos ORDER BY nombre";

            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read()) lista.Add(Mapear(r));
            }
            return lista;
        }

        public List<Medicamento> Buscar(string texto)
        {
            var lista = new List<Medicamento>();
            string sql = @"SELECT * FROM medicamentos
                           WHERE (nombre LIKE @t OR categoria LIKE @t OR contenido LIKE @t)
                             AND estado = 'VIGENTE'
                           ORDER BY nombre LIMIT 50";
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@t", $"%{texto}%");
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) lista.Add(Mapear(r));
            }
            return lista;
        }

        public int Insertar(Medicamento m)
        {
            string sql = @"INSERT INTO medicamentos
                           (nombre, categoria, funcion, contenido, precio,
                            stock_actual, stock_minimo, fecha_vencimiento, estado)
                           VALUES (@nombre, @cat, @fun, @cont, @precio,
                                   @stock, @minimo, @venc, @estado);
                           SELECT LAST_INSERT_ID();";
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@nombre", m.Nombre);
                cmd.Parameters.AddWithValue("@cat", m.Categoria);
                cmd.Parameters.AddWithValue("@fun", (object)m.Funcion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@cont", (object)m.Contenido ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@precio", m.Precio);
                cmd.Parameters.AddWithValue("@stock", m.StockActual);
                cmd.Parameters.AddWithValue("@minimo", m.StockMinimo);
                cmd.Parameters.AddWithValue("@venc", (object)m.FechaVencimiento ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@estado", m.Estado);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public bool Actualizar(Medicamento m)
        {
            string sql = @"UPDATE medicamentos SET
                           nombre = @nombre, categoria = @cat, funcion = @fun,
                           contenido = @cont, precio = @precio, stock_minimo = @minimo,
                           fecha_vencimiento = @venc, estado = @estado
                           WHERE id_medicamento = @id";
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@nombre", m.Nombre);
                cmd.Parameters.AddWithValue("@cat", m.Categoria);
                cmd.Parameters.AddWithValue("@fun", (object)m.Funcion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@cont", (object)m.Contenido ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@precio", m.Precio);
                cmd.Parameters.AddWithValue("@minimo", m.StockMinimo);
                cmd.Parameters.AddWithValue("@venc", (object)m.FechaVencimiento ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@estado", m.Estado);
                cmd.Parameters.AddWithValue("@id", m.IdMedicamento);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool ActualizarStock(MySqlConnection conn, MySqlTransaction tx,
                                    int idMedicamento, int nuevoStock)
        {
            string sql = "UPDATE medicamentos SET stock_actual = @stock WHERE id_medicamento = @id";
            using (var cmd = new MySqlCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@stock", nuevoStock);
                cmd.Parameters.AddWithValue("@id", idMedicamento);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private Medicamento Mapear(MySqlDataReader r) => new Medicamento
        {
            IdMedicamento = Convert.ToInt32(r["id_medicamento"]),
            Nombre = r["nombre"].ToString(),
            Categoria = r["categoria"].ToString(),
            Funcion = r["funcion"] == DBNull.Value ? null : r["funcion"].ToString(),
            Contenido = r["contenido"] == DBNull.Value ? null : r["contenido"].ToString(),
            Precio = Convert.ToDecimal(r["precio"]),
            StockActual = Convert.ToInt32(r["stock_actual"]),
            StockMinimo = Convert.ToInt32(r["stock_minimo"]),
            FechaVencimiento = r["fecha_vencimiento"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["fecha_vencimiento"]),
            Estado = r["estado"].ToString(),
            FechaRegistro = Convert.ToDateTime(r["fecha_registro"])
        };

        // Agrega el método Eliminar para permitir que MedicamentoBLL lo invoque
        public bool Eliminar(int id)
        {
            string sql = "DELETE FROM medicamentos WHERE id_medicamento = @id";
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
