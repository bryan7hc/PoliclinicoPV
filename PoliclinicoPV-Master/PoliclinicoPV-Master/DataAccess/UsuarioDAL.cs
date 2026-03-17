using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using PoliclinicoPV.Models;

namespace PoliclinicoPV.DataAccess
{
    public class UsuarioDAL
    {
        // ── LOGIN ─────────────────────────────────────────────────
        public Usuario Login(string usuario, string passwordHash)
        {
            Usuario u = null;

            // ← Cambiar SELECT específico por SELECT *
            string sql = @"SELECT *
                   FROM usuarios
                   WHERE usuario  = @usuario
                     AND password = @password
                     AND estado   = 1";

            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@usuario", usuario);
                cmd.Parameters.AddWithValue("@password", passwordHash);
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read()) u = Mapear(r);
                }
            }
            return u;
        }

        // ── LISTAR ────────────────────────────────────────────────
        public List<Usuario> ObtenerTodos()
        {
            var lista = new List<Usuario>();
            string sql = "SELECT * FROM usuarios ORDER BY nombre";

            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read()) lista.Add(Mapear(r));
            }
            return lista;
        }

        // ── INSERTAR ──────────────────────────────────────────────
        public bool Insertar(Usuario u)
        {
            string sql = @"INSERT INTO usuarios (nombre, usuario, password, rol, estado)
                           VALUES (@nombre, @usuario, @password, @rol, @estado)";

            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@nombre",   u.Nombre);
                cmd.Parameters.AddWithValue("@usuario",  u.NombreUsuario);
                cmd.Parameters.AddWithValue("@password", u.Password);
                cmd.Parameters.AddWithValue("@rol",      u.Rol);
                cmd.Parameters.AddWithValue("@estado",   u.Estado ? 1 : 0);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ── ACTUALIZAR ────────────────────────────────────────────
        public bool Actualizar(Usuario u)
        {
            string sql = @"UPDATE usuarios SET
                           nombre = @nombre, rol = @rol, estado = @estado
                           WHERE id_usuario = @id";

            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@nombre", u.Nombre);
                cmd.Parameters.AddWithValue("@rol",    u.Rol);
                cmd.Parameters.AddWithValue("@estado", u.Estado ? 1 : 0);
                cmd.Parameters.AddWithValue("@id",     u.IdUsuario);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ── CAMBIAR PASSWORD ──────────────────────────────────────
        public bool CambiarPassword(int idUsuario, string nuevoHash)
        {
            string sql = "UPDATE usuarios SET password = @pwd WHERE id_usuario = @id";
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@pwd", nuevoHash);
                cmd.Parameters.AddWithValue("@id",  idUsuario);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ── MAPEO PRIVADO ─────────────────────────────────────────
        private Usuario Mapear(MySqlDataReader r) => new Usuario
        {
            IdUsuario = Convert.ToInt32(r["id_usuario"]),
            Nombre = r["nombre"].ToString(),
            NombreUsuario = r["usuario"].ToString(),
            Rol = r["rol"].ToString(),
            Estado = Convert.ToBoolean(r["estado"]),
            FechaRegistro = r["fecha_registro"] == DBNull.Value
                        ? DateTime.Now
                        : Convert.ToDateTime(r["fecha_registro"])
        };
    }
}
