using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace PoliclinicoPV.DataAccess
{
    public class ReporteVenta
    {
        public string NumeroComprobante { get; set; }
        public string Cliente { get; set; }
        public string Dni { get; set; }
        public string Producto { get; set; }
        public string TipoProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
        public decimal ImporteTotal { get; set; }
        public string FormaPago { get; set; }
        public string Vendedor { get; set; }
        public DateTime Fecha { get; set; }
    }

    public class ReporteStock
    {
        public string TipoProducto { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public int StockActual { get; set; }
        public int StockMinimo { get; set; }
        public int Diferencia { get; set; }
    }

    public class ReporteMedicamentoVencer
    {
        public string Nombre { get; set; }
        public string Categoria { get; set; }
        public string Contenido { get; set; }
        public int StockActual { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public int DiasRestantes { get; set; }
        public string Estado { get; set; }
    }

    public class ReporteProductoVendido
    {
        public string TipoProducto { get; set; }
        public string Producto { get; set; }
        public int TotalVendido { get; set; }
        public decimal IngresoTotal { get; set; }
        public int NumeroVentas { get; set; }
    }

    public class ResumenDia
    {
        public int TotalBoletas { get; set; }
        public decimal TotalEfectivo { get; set; }
        public decimal TotalYape { get; set; }
        public decimal TotalPlin { get; set; }
        public decimal TotalGeneral { get; set; }
        public decimal TotalIgv { get; set; }
        public decimal TotalImponible { get; set; }
        public string FechaReporte { get; set; }
    }

    public class ReporteDAL
    {
        // ── 1. VENTAS POR RANGO DE FECHAS ────────────────────────
        public List<ReporteVenta> ObtenerVentasPorFecha(
            DateTime desde, DateTime hasta)
        {
            var lista = new List<ReporteVenta>();
            string sql = @"
                SELECT
                    CONCAT(v.serie,'-',LPAD(v.correlativo,8,'0')) AS comprobante,
                    CONCAT(p.apellidos,', ',p.nombres)            AS cliente,
                    p.dni,
                    dv.descripcion                                AS producto,
                    dv.tipo_item                                  AS tipo_producto,
                    dv.cantidad,
                    dv.precio_unitario,
                    dv.subtotal,
                    v.importe_total,
                    v.forma_pago,
                    u.nombre                                      AS vendedor,
                    v.fecha
                FROM ventas v
                INNER JOIN pacientes      p  ON v.id_paciente = p.id_paciente
                INNER JOIN usuarios       u  ON v.id_usuario  = u.id_usuario
                INNER JOIN detalle_ventas dv ON v.id_venta    = dv.id_venta
                WHERE DATE(v.fecha) BETWEEN @desde AND @hasta
                  AND v.estado <> 'ANULADA'
                ORDER BY v.fecha DESC";

            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@desde", desde.Date);
                cmd.Parameters.AddWithValue("@hasta", hasta.Date);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        lista.Add(new ReporteVenta
                        {
                            NumeroComprobante = r["comprobante"].ToString(),
                            Cliente = r["cliente"].ToString(),
                            Dni = r["dni"].ToString(),
                            Producto = r["producto"].ToString(),
                            TipoProducto = r["tipo_producto"].ToString(),
                            Cantidad = Convert.ToInt32(r["cantidad"]),
                            PrecioUnitario = Convert.ToDecimal(r["precio_unitario"]),
                            Subtotal = Convert.ToDecimal(r["subtotal"]),
                            ImporteTotal = Convert.ToDecimal(r["importe_total"]),
                            FormaPago = r["forma_pago"].ToString(),
                            Vendedor = r["vendedor"].ToString(),
                            Fecha = Convert.ToDateTime(r["fecha"])
                        });
            }
            return lista;
        }

        // ── 2. STOCK BAJO ─────────────────────────────────────────
        public List<ReporteStock> ObtenerStockBajo()
        {
            var lista = new List<ReporteStock>();

            string sqlMonturas = @"
                SELECT 'MONTURA' AS tipo, codigo, descripcion AS nombre,
                       stock_actual, stock_minimo,
                       (stock_minimo - stock_actual) AS diferencia
                FROM monturas
                WHERE stock_actual <= stock_minimo
                  AND estado = 'ACTIVO'
                ORDER BY diferencia DESC";

            string sqlMedic = @"
                SELECT 'MEDICAMENTO' AS tipo, '' AS codigo, nombre,
                       stock_actual, stock_minimo,
                       (stock_minimo - stock_actual) AS diferencia
                FROM medicamentos
                WHERE stock_actual <= stock_minimo
                  AND estado = 'VIGENTE'
                ORDER BY diferencia DESC";

            using (var conn = Conexion.ObtenerConexion())
                foreach (string sql in new[] { sqlMonturas, sqlMedic })
                    using (var cmd = new MySqlCommand(sql, conn))
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            lista.Add(new ReporteStock
                            {
                                TipoProducto = r["tipo"].ToString(),
                                Codigo = r["codigo"].ToString(),
                                Nombre = r["nombre"].ToString(),
                                StockActual = Convert.ToInt32(r["stock_actual"]),
                                StockMinimo = Convert.ToInt32(r["stock_minimo"]),
                                Diferencia = Convert.ToInt32(r["diferencia"])
                            });

            return lista;
        }

        // ── 3. MEDICAMENTOS POR VENCER ────────────────────────────
        public List<ReporteMedicamentoVencer> ObtenerMedicamentosPorVencer(
            int diasLimite = 90)
        {
            var lista = new List<ReporteMedicamentoVencer>();
            string sql = @"
                SELECT nombre, categoria, contenido,
                       stock_actual, fecha_vencimiento, estado,
                       DATEDIFF(fecha_vencimiento, CURDATE()) AS dias_restantes
                FROM medicamentos
                WHERE fecha_vencimiento IS NOT NULL
                  AND DATEDIFF(fecha_vencimiento, CURDATE()) <= @dias
                ORDER BY dias_restantes ASC";

            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@dias", diasLimite);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        lista.Add(new ReporteMedicamentoVencer
                        {
                            Nombre = r["nombre"].ToString(),
                            Categoria = r["categoria"].ToString(),
                            Contenido = r["contenido"].ToString(),
                            StockActual = Convert.ToInt32(r["stock_actual"]),
                            FechaVencimiento = Convert.ToDateTime(r["fecha_vencimiento"]),
                            DiasRestantes = Convert.ToInt32(r["dias_restantes"]),
                            Estado = r["estado"].ToString()
                        });
            }
            return lista;
        }

        // ── 4. PRODUCTOS MÁS VENDIDOS ─────────────────────────────
        public List<ReporteProductoVendido> ObtenerProductosMasVendidos(
            DateTime desde, DateTime hasta, int top = 20)
        {
            var lista = new List<ReporteProductoVendido>();
            string sql = @"
                SELECT
                    dv.tipo_item               AS tipo_producto,
                    dv.descripcion             AS producto,
                    SUM(dv.cantidad)           AS total_vendido,
                    SUM(dv.subtotal)           AS ingreso_total,
                    COUNT(DISTINCT v.id_venta) AS numero_ventas
                FROM detalle_ventas dv
                INNER JOIN ventas v ON dv.id_venta = v.id_venta
                WHERE DATE(v.fecha) BETWEEN @desde AND @hasta
                  AND v.estado <> 'ANULADA'
                GROUP BY dv.tipo_item, dv.descripcion
                ORDER BY total_vendido DESC
                LIMIT @top";

            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@desde", desde.Date);
                cmd.Parameters.AddWithValue("@hasta", hasta.Date);
                cmd.Parameters.AddWithValue("@top", top);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        lista.Add(new ReporteProductoVendido
                        {
                            TipoProducto = r["tipo_producto"].ToString(),
                            Producto = r["producto"].ToString(),
                            TotalVendido = Convert.ToInt32(r["total_vendido"]),
                            IngresoTotal = Convert.ToDecimal(r["ingreso_total"]),
                            NumeroVentas = Convert.ToInt32(r["numero_ventas"])
                        });
            }
            return lista;
        }

        // ── 5. RESUMEN DEL DÍA ────────────────────────────────────
        public ResumenDia ObtenerResumenDia(DateTime fecha)
        {
            string sql = @"
                SELECT
                    COUNT(*)                                        AS total_boletas,
                    SUM(importe_total)                              AS total_general,
                    SUM(igv)                                        AS total_igv,
                    SUM(monto_imponible)                            AS total_imponible,
                    SUM(CASE WHEN forma_pago='CONTADO'
                             THEN importe_total ELSE 0 END)         AS total_efectivo,
                    SUM(CASE WHEN forma_pago='YAPE'
                             THEN importe_total ELSE 0 END)         AS total_yape,
                    SUM(CASE WHEN forma_pago='PLIN'
                             THEN importe_total ELSE 0 END)         AS total_plin
                FROM ventas
                WHERE DATE(fecha) = @fecha
                  AND estado <> 'ANULADA'";

            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@fecha", fecha.Date);
                using (var r = cmd.ExecuteReader())
                    if (r.Read())
                        return new ResumenDia
                        {
                            FechaReporte = fecha.ToString("dd/MM/yyyy"),
                            TotalBoletas = Convert.ToInt32(r["total_boletas"]),
                            TotalGeneral = r["total_general"] == DBNull.Value ? 0
                                            : Convert.ToDecimal(r["total_general"]),
                            TotalIgv = r["total_igv"] == DBNull.Value ? 0
                                            : Convert.ToDecimal(r["total_igv"]),
                            TotalImponible = r["total_imponible"] == DBNull.Value ? 0
                                            : Convert.ToDecimal(r["total_imponible"]),
                            TotalEfectivo = r["total_efectivo"] == DBNull.Value ? 0
                                            : Convert.ToDecimal(r["total_efectivo"]),
                            TotalYape = r["total_yape"] == DBNull.Value ? 0
                                            : Convert.ToDecimal(r["total_yape"]),
                            TotalPlin = r["total_plin"] == DBNull.Value ? 0
                                            : Convert.ToDecimal(r["total_plin"])
                        };
            }
            return new ResumenDia { FechaReporte = fecha.ToString("dd/MM/yyyy") };
        }
    }
}