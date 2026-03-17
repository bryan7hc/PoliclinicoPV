using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PoliclinicoPV.DataAccess;
using PoliclinicoPV.Models;

namespace PoliclinicoPV.BusinessLogic
{
    public class PacienteBLL
    {
        private readonly PacienteDAL _dal = new PacienteDAL();

        public List<Paciente> ObtenerTodos() => _dal.ObtenerTodos();
        public List<Paciente> Buscar(string t) => _dal.Buscar(t);
        public Paciente BuscarPorDni(string d) => _dal.BuscarPorDni(d);

        public int Insertar(Paciente p)
        {
            Validar(p);
            if (p.Dni != null && _dal.BuscarPorDni(p.Dni) != null)
                throw new Exception($"Ya existe un paciente con DNI {p.Dni}.");
            return _dal.Insertar(p);
        }

        public void Actualizar(Paciente p)
        {
            Validar(p);
            _dal.Actualizar(p);
        }

        public void Eliminar(int id) => _dal.Eliminar(id);

        private void Validar(Paciente p)
        {
            if (string.IsNullOrWhiteSpace(p.Apellidos))
                throw new Exception("Los apellidos son obligatorios.");
            if (string.IsNullOrWhiteSpace(p.Nombres))
                throw new Exception("El nombre es obligatorio.");
        }
    }
}
