using MySql.Data.MySqlClient;
using PoliclinicoPV.DataAccess;
using PoliclinicoPV.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PoliclinicoPV.BusinessLogic
{
    public class MedicamentoBLL
    {
        private readonly MedicamentoDAL _dal = new MedicamentoDAL();

        // ── OBTENER TODOS ─────────────────────────────────────────
        public List<Medicamento> ObtenerTodos(bool soloActivos = false)
            => _dal.ObtenerTodos(soloActivos);

        // ── BUSCAR ────────────────────────────────────────────────
        public List<Medicamento> Buscar(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return _dal.ObtenerTodos();

            return _dal.Buscar(texto);
        }

        // ── INSERTAR ──────────────────────────────────────────────
        public void Insertar(Medicamento m)
        {
            Validar(m);
            _dal.Insertar(m);
        }

        // ── ACTUALIZAR ────────────────────────────────────────────
        public void Actualizar(Medicamento m)
        {
            if (m.IdMedicamento <= 0)
                throw new Exception("Medicamento inválido.");

            Validar(m);
            _dal.Actualizar(m);
        }

        // ── ELIMINAR ──────────────────────────────────────────────
        public void Eliminar(int id)
        {
            if (id <= 0)
                throw new Exception("Medicamento inválido.");

            _dal.Eliminar(id);
        }

        // ── VALIDACIONES CENTRALIZADAS ────────────────────────────
        private void Validar(Medicamento m)
        {
            if (string.IsNullOrWhiteSpace(m.Nombre))
                throw new Exception("El nombre del producto es obligatorio.");

            if (string.IsNullOrWhiteSpace(m.Categoria))
                throw new Exception("La categoría es obligatoria.");

            if (m.StockActual < 0)
                throw new Exception("El stock no puede ser negativo.");

            if (m.FechaVencimiento.HasValue &&
                m.FechaVencimiento.Value.Year < 2000)
                throw new Exception("La fecha de caducidad no es válida.");
        }

        
    }
}