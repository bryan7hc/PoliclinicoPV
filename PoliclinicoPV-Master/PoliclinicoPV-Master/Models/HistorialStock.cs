using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PoliclinicoPV.Models
{
    public class HistorialStock
    {
        public int IdMovimiento { get; set; }
        public string TipoProducto { get; set; }    // MONTURA / MEDICAMENTO
        public int IdItem { get; set; }
        public int IdUsuario { get; set; }
        public string TipoMovimiento { get; set; }  // ENTRADA / SALIDA / AJUSTE
        public int Cantidad { get; set; }
        public int StockAnterior { get; set; }
        public int StockNuevo { get; set; }
        public string Motivo { get; set; }
        public DateTime Fecha { get; set; }

        // Para reportes
        public string NombreProducto { get; set; }
        public string NombreUsuario { get; set; }

    }
}
