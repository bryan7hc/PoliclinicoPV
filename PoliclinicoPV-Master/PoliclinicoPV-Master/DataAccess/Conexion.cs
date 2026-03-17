using MySql.Data.MySqlClient;
using System;
using System.IO;
using System.Runtime.Remoting.Lifetime;
using System.Windows.Media;
using static Org.BouncyCastle.Math.EC.ECCurve;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;


namespace PoliclinicoPV.DataAccess
{
    public class Conexion
    {
        private static string _connectionString;

        static Conexion()
        {
            try
            {
                string ruta = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "config.json");

                if (File.Exists(ruta))
                {
                    string server = "localhost";
                    string port = "3306";
                    string database = "policlinico_pv";
                    string user = "policlinico_app";
                    string password = "Psswrd7845";

                    // Leer línea por línea — más robusto
                    string[] lineas = File.ReadAllLines(ruta);
                    foreach (string linea in lineas)
                    {
                        string l = linea.Trim();
                        if (l.Contains("\"server\""))
                            server = ExtraerValor(l);
                        else if (l.Contains("\"port\""))
                            port = ExtraerValor(l);
                        else if (l.Contains("\"database\""))
                            database = ExtraerValor(l);
                        else if (l.Contains("\"user\""))
                            user = ExtraerValor(l);
                        else if (l.Contains("\"password\""))
                            password = ExtraerValor(l);
                    }

                    _connectionString =
                        $"Server={server};" +
                        $"Port={port};" +
                        $"Database={database};" +
                        $"Uid={user};" +
                        $"Pwd={password};" +
                        $"CharSet=utf8mb4;" +
                        $"SslMode=disabled;" +
                        $"ConnectionTimeout=30;";
                }
                else
                {
                    // Sin config.json — valores por defecto
                    _connectionString =
                        "Server=localhost;Port=3306;" +
                        "Database=policlinico_pv;" +
                        "Uid=policlinico_app;" +
                        "Pwd=Psswrd7845;" +
                        "CharSet=utf8mb4;" +
                        "SslMode=disabled;" +
                        "ConnectionTimeout=30;";
                }
            }
            catch
            {
                _connectionString =
                    "Server=localhost;Port=3306;" +
                    "Database=policlinico_pv;" +
                    "Uid=policlinico_app;" +
                    "Pwd=Psswrd7845;" +
                    "CharSet=utf8mb4;" +
                    "SslMode=disabled;" +
                    "ConnectionTimeout=30;";
            }
        }

        public static MySqlConnection ObtenerConexion()
        {
            var conn = new MySqlConnection(_connectionString);
            conn.Open();
            return conn;
        }

        // Extrae el valor entre comillas de una línea JSON
        // Ejemplo: "server": "192.168.1.100"  →  192.168.1.100
        private static string ExtraerValor(string linea)
        {
            try
            {
                // Buscar los dos puntos
                int dospuntos = linea.IndexOf(':');
                if (dospuntos < 0) return "";

                string resto = linea.Substring(dospuntos + 1).Trim();

                // Quitar coma final si existe
                resto = resto.TrimEnd(',').Trim();

                // Si está entre comillas, extraer contenido
                if (resto.StartsWith("\""))
                {
                    int inicio = resto.IndexOf('"') + 1;
                    int fin = resto.IndexOf('"', inicio);
                    if (inicio > 0 && fin > inicio)
                        return resto.Substring(inicio, fin - inicio);
                }

                // Si es número sin comillas
                return resto.Trim('"');
            }
            catch
            {
                return "";
            }
        }
    }
}
