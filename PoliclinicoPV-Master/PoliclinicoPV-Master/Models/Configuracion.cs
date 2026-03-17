using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PoliclinicoPV.Models
{
    public class Configuracion
    {
        public int IdConfig { get; set; }
        public string NombreClinica { get; set; }
        public string RazonSocial { get; set; }
        public string Ruc { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public decimal IgvPorcentaje { get; set; }
        public string SerieBoleta { get; set; }
        public string SerieFactura { get; set; }
        public string LogoPath { get; set; }
    }
}
