using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PoliclinicoPV.DataAccess;
using PoliclinicoPV.Models;

namespace PoliclinicoPV.BusinessLogic
{
    public class UsuarioBLL
    {
        private readonly UsuarioDAL _dal = new UsuarioDAL();

        public Usuario Login(string usuario, string password)
        {
            if (string.IsNullOrWhiteSpace(usuario))
                throw new Exception("Ingresa tu usuario.");
            if (string.IsNullOrWhiteSpace(password))
                throw new Exception("Ingresa tu contraseña.");

            string hash = Utilidades.HashSHA256(password);
            var u = _dal.Login(usuario, hash);

            if (u == null)
                throw new Exception("Usuario o contraseña incorrectos.");
            return u;
        }

        public void Insertar(Usuario u, string passwordPlano)
        {
            if (string.IsNullOrWhiteSpace(u.Nombre))
                throw new Exception("El nombre es obligatorio.");
            if (string.IsNullOrWhiteSpace(u.NombreUsuario))
                throw new Exception("El usuario es obligatorio.");
            if (string.IsNullOrWhiteSpace(passwordPlano) || passwordPlano.Length < 6)
                throw new Exception("La contraseña debe tener al menos 6 caracteres.");

            u.Password = Utilidades.HashSHA256(passwordPlano);
            _dal.Insertar(u);
        }

        public void CambiarPassword(int idUsuario, string actual, string nueva)
        {
            if (nueva.Length < 6)
                throw new Exception("La nueva contraseña debe tener al menos 6 caracteres.");

            _dal.CambiarPassword(idUsuario, Utilidades.HashSHA256(nueva));
        }
    }
}
