using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PoliclinicoPV.Models
{
    public class Venta
    {
        public int IdVenta { get; set; }
        public string Serie { get; set; }
        public int Correlativo { get; set; }
        public int IdPaciente { get; set; }
        public int IdUsuario { get; set; }
        public DateTime Fecha { get; set; }
        public string FormaPago { get; set; }
        public decimal MontoImponible { get; set; }
        public decimal Descuento { get; set; }
        public decimal Igv  { get; set; }
        public decimal ImporteTotal { get; set; }
        public decimal Cuenta { get; set; }  // Monto pagado a cuenta
        public decimal Saldo { get; set; }   // Monto pendiente de pago
        public string Estado { get; set; }
        public string Observacion { get; set; }

        //Navegacion - se llenan en consultas JOIN
        public string NombrePaciente { get; set; }
        public string NombreUsuario { get; set; }

        //Numero de comprobante completo: B001-00004322
        public string NumeroComprobante => $"{Serie}-{Correlativo.ToString("D8")}";

        // Detalle de la venta
        public List<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();
    }
}
