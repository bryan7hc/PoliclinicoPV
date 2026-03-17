using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using PoliclinicoPV.Models;

namespace PoliclinicoPV.DataAccess
{
    public class ConfiguracionDAL
    {
        public Configuracion Obtener()
        {
            Configuracion c = null;
            string sql = "SELECT * FROM configuracion LIMIT 1";

            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            using (var r = cmd.ExecuteReader())
            {
                if (r.Read())
                    c = new Configuracion
                    {
                        IdConfig = Convert.ToInt32(r["id_config"]),
                        NombreClinica = r["nombre_clinica"].ToString(),
                        RazonSocial = r["razon_social"].ToString(),
                        Ruc = r["ruc"].ToString(),
                        Direccion = r["direccion"].ToString(),
                        Telefono = r["telefono"] == DBNull.Value ? null : r["telefono"].ToString(),
                        Correo = r["correo"] == DBNull.Value ? null : r["correo"].ToString(),
                        IgvPorcentaje = Convert.ToDecimal(r["igv_porcentaje"]),
                        SerieBoleta = r["serie_boleta"].ToString(),
                        LogoPath = r["logo_path"] == DBNull.Value ? null : r["logo_path"].ToString()
                    };
            }
            return c;
        }

        public bool Actualizar(Configuracion c)
        {
            string sql = @"UPDATE configuracion SET
                nombre_clinica = @nombre, razon_social = @razon,
                ruc = @ruc, direccion = @dir, telefono = @tel,
                correo = @correo, igv_porcentaje = @igv
                WHERE id_config = @id";

            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@nombre", c.NombreClinica);
                cmd.Parameters.AddWithValue("@razon", c.RazonSocial);
                cmd.Parameters.AddWithValue("@ruc", c.Ruc);
                cmd.Parameters.AddWithValue("@dir", c.Direccion);
                cmd.Parameters.AddWithValue("@tel", (object)c.Telefono ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@correo", (object)c.Correo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@igv", c.IgvPorcentaje);
                cmd.Parameters.AddWithValue("@id", c.IdConfig);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}