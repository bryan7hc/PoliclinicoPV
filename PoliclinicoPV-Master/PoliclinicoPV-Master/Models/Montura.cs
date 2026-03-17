using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PoliclinicoPV.Models
{
    public class Montura
    {
        public int IdMontura { get; set; }
        public string Codigo { get; set; }
        public string Marca { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int StockActual { get; set; }
        public int StockMinimo { get; set; }
        public string Estado { get; set; }   // ACTIVO o INACTIVO
        public DateTime FechaRegistro { get; set; }

        // Mostrar en grillas
        public string NombreCompleto => $"{Marca} - {Descripcion}";
    }
}
