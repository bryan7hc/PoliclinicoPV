using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using PoliclinicoPV.Models;

namespace PoliclinicoPV.DataAccess
{
    public class PacienteDAL
    {
        public List<Paciente> ObtenerTodos()
        {
            var lista = new List<Paciente>();
            string sql = "SELECT * FROM pacientes ORDER BY apellidos, nombres";
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read()) lista.Add(Mapear(r));
            }
            return lista;
        }

        public Paciente BuscarPorId(int id)
        {
            Paciente p = null;
            string sql = "SELECT * FROM pacientes WHERE id_paciente = @id";
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                using (var r = cmd.ExecuteReader())
                    if (r.Read()) p = Mapear(r);
            }
            return p;
        }

        public Paciente BuscarPorDni(string dni)
        {
            Paciente p = null;
            string sql = "SELECT * FROM pacientes WHERE dni = @dni";
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@dni", dni);
                using (var r = cmd.ExecuteReader())
                    if (r.Read()) p = Mapear(r);
            }
            return p;
        }

        // Búsqueda por nombre o apellido (para el buscador en ventas)
        public List<Paciente> Buscar(string texto)
        {
            var lista = new List<Paciente>();
            string sql = @"SELECT * FROM pacientes
                           WHERE apellidos LIKE @texto OR nombres LIKE @texto
                              OR dni LIKE @texto
                           ORDER BY apellidos LIMIT 50";
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@texto", $"%{texto}%");
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) lista.Add(Mapear(r));
            }
            return lista;
        }

        public int Insertar(Paciente p)
        {
            string sql = @"INSERT INTO pacientes
                   (apellidos, nombres, sexo, dni, telefono, direccion)
                   VALUES (@apellidos, @nombres, @sexo,
                           @dni, @telefono, @direccion);
                   SELECT LAST_INSERT_ID();";

            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@apellidos", p.Apellidos);
                cmd.Parameters.AddWithValue("@nombres", p.Nombres);
                cmd.Parameters.AddWithValue("@sexo", p.Sexo);
                cmd.Parameters.AddWithValue("@dni", (object)p.Dni ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@telefono", (object)p.Telefono ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@direccion", (object)p.Direccion ?? DBNull.Value);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public bool Actualizar(Paciente p)
        {
            string sql = @"UPDATE pacientes SET
                           apellidos = @apellidos, nombres = @nombres, sexo = @sexo,
                           dni = @dni, telefono = @telefono, direccion = @direccion
                           WHERE id_paciente = @id";
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@apellidos", p.Apellidos);
                cmd.Parameters.AddWithValue("@nombres", p.Nombres);
                cmd.Parameters.AddWithValue("@sexo", p.Sexo);
                cmd.Parameters.AddWithValue("@dni", (object)p.Dni ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@telefono", (object)p.Telefono ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@direccion", (object)p.Direccion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@id", p.IdPaciente);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Eliminar(int id)
        {
            string sql = "DELETE FROM pacientes WHERE id_paciente = @id";
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private Paciente Mapear(MySqlDataReader r) => new Paciente
        {
            IdPaciente = Convert.ToInt32(r["id_paciente"]),
            Apellidos = r["apellidos"].ToString(),
            Nombres = r["nombres"].ToString(),
            Sexo = r["sexo"].ToString(),
            Dni = r["dni"] == DBNull.Value ? null : r["dni"].ToString(),
            Telefono = r["telefono"] == DBNull.Value ? null : r["telefono"].ToString(),
            Direccion = r["direccion"] == DBNull.Value ? null : r["direccion"].ToString(),
            FechaRegistro = Convert.ToDateTime(r["fecha_registro"])
        };
    }
}
