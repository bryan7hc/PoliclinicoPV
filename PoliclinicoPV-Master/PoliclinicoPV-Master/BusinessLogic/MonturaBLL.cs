using PoliclinicoPV.DataAccess;
using PoliclinicoPV.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PoliclinicoPV.BusinessLogic
{
    public class MonturaBLL
    {
        private readonly MonturaDAL _dal = new MonturaDAL();

        public List<Montura> ObtenerTodos(bool soloActivos = false)
            => _dal.ObtenerTodos(soloActivos);

        public List<Montura> Buscar(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return _dal.ObtenerTodos();
            return _dal.Buscar(texto);
        }

        public void Insertar(Montura m)
        {
            Validar(m);

            // Verificar código único si se ingresó
            if (!string.IsNullOrWhiteSpace(m.Codigo) &&
                _dal.ExisteCodigo(m.Codigo))
                throw new Exception(
                    $"Ya existe una montura con el código '{m.Codigo}'.\n" +
                    "Usa un código diferente.");

            _dal.Insertar(m);
        }

        public void Actualizar(Montura m)
        {
            if (m.IdMontura <= 0)
                throw new Exception("Montura inválida.");
            Validar(m);
            _dal.Actualizar(m);
        }

        public void Eliminar(int id)
        {
            if (id <= 0)
                throw new Exception("Montura inválida.");
            _dal.Eliminar(id);
        }

        private void Validar(Montura m)
        {
            if (string.IsNullOrWhiteSpace(m.Marca))
                throw new Exception("La marca es obligatoria.");
            if (string.IsNullOrWhiteSpace(m.Descripcion))
                throw new Exception("La descripción es obligatoria.");
            if (m.Precio < 0)
                throw new Exception("El precio no puede ser negativo.");
            if (m.StockActual < 0)
                throw new Exception("El stock no puede ser negativo.");
        }
    }
}
