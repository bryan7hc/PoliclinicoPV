using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PoliclinicoPV.DataAccess;
using PoliclinicoPV.Models;

namespace PoliclinicoPV.BusinessLogic
{
    public class VentaBLL
    {

        // Agrega este campo al inicio de la clase VentaBLL:
        private readonly TicketService _ticket = new TicketService();
        private readonly ConfiguracionDAL _configDal = new ConfiguracionDAL();

        private readonly VentaDAL _dal = new VentaDAL();
        private readonly MonturaDAL _mDal = new MonturaDAL();
        private readonly MedicamentoDAL _medDal = new MedicamentoDAL();

        private const decimal IGV = 0.18m;

        public List<Venta> ObtenerPorFecha(DateTime desde, DateTime hasta)
            => _dal.ObtenerPorFecha(desde, hasta);

        public List<DetalleVenta> ObtenerDetalle(int idVenta)
            => _dal.ObtenerDetalle(idVenta);

        public int RegistrarVenta(Venta venta)
        {
            // ── Validaciones ───────────────────────────────────────
            if (venta.Detalles == null || venta.Detalles.Count == 0)
                throw new Exception("La venta debe tener al menos un producto.");
            if (venta.IdPaciente <= 0)
                throw new Exception("Debes seleccionar un paciente.");

            // ── Verificar stock disponible ─────────────────────────
            foreach (var det in venta.Detalles)
            {
                if (det.TipoItem == "MONTURA")
                {
                    var m = _mDal.ObtenerTodos(true)
                                 .Find(x => x.IdMontura == det.IdItem);
                    if (m == null)
                        throw new Exception($"Montura no encontrada.");
                    if (m.StockActual < det.Cantidad)
                        throw new Exception(
                            $"Stock insuficiente para '{m.NombreCompleto}'. " +
                            $"Disponible: {m.StockActual}");
                }
                else if (det.TipoItem == "MEDICAMENTO")
                {
                    var med = _medDal.ObtenerTodos(true)
                                     .Find(x => x.IdMedicamento == det.IdItem);
                    if (med == null)
                        throw new Exception($"Medicamento no encontrado.");
                    if (med.StockActual < det.Cantidad)
                        throw new Exception(
                            $"Stock insuficiente para '{med.Nombre}'. " +
                            $"Disponible: {med.StockActual}");
                }
            }

            // ── Calcular totales automáticamente ───────────────────
            decimal subtotalBruto = 0;
            foreach (var det in venta.Detalles)
            {
                det.Subtotal = (det.PrecioUnitario * det.Cantidad) - det.DescuentoLinea;
                subtotalBruto += det.Subtotal;
            }

            // Fórmula peruana: precio incluye IGV
            // Monto imponible = Total / 1.18
            venta.ImporteTotal = subtotalBruto - venta.Descuento;
            venta.MontoImponible = Math.Round(venta.ImporteTotal / (1 + IGV), 2);
            venta.Igv = Math.Round(venta.ImporteTotal - venta.MontoImponible, 2);
            venta.Fecha = DateTime.Now;

            return _dal.RegistrarVenta(venta);
        }

        public void Anular(int idVenta, int idUsuario)
        {
            if (idVenta <= 0) throw new Exception("Venta inválida.");
            _dal.Anular(idVenta, idUsuario);
        }

        // Agrega este método:
        public void ImprimirTicket(int idVenta)
        {
            // Obtener la venta con su detalle
            var ventas = _dal.ObtenerPorFecha(
                DateTime.Today.AddYears(-1), DateTime.Today);
            var venta = ventas.Find(v => v.IdVenta == idVenta);

            if (venta == null)
                throw new Exception("Venta no encontrada.");

            venta.Detalles = _dal.ObtenerDetalle(idVenta);

            var config = _configDal.Obtener();
            _ticket.ImprimirTicket(venta, config);
        }


    }
}
