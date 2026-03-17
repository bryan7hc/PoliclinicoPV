using OfficeOpenXml;
using OfficeOpenXml.Style;
using PoliclinicoPV.DataAccess;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PoliclinicoPV.BusinessLogic
{
    public class ReporteBLL
    {
        private readonly ReporteDAL _dal = new ReporteDAL();

        public List<ReporteVenta> ObtenerVentasPorFecha(
            DateTime desde, DateTime hasta)
            => _dal.ObtenerVentasPorFecha(desde, hasta);

        public List<ReporteStock> ObtenerStockBajo()
            => _dal.ObtenerStockBajo();

        public List<ReporteMedicamentoVencer> ObtenerMedicamentosPorVencer(
            int diasLimite)
            => _dal.ObtenerMedicamentosPorVencer(diasLimite);

        public List<ReporteProductoVendido> ObtenerProductosMasVendidos(
            DateTime desde, DateTime hasta)
            => _dal.ObtenerProductosMasVendidos(desde, hasta);

        public ResumenDia ObtenerResumenDia(DateTime fecha)
            => _dal.ObtenerResumenDia(fecha);

        /// <summary>
        /// Obtiene medicamentos próximos a vencer en el rango de fechas especificado
        /// </summary>
        public List<ReporteMedicamentoVencer> ObtenerMedicamentosVencer(
            DateTime desde, DateTime hasta)
        {
            try
            {
                // Obtener todos los medicamentos próximos a vencer
                var medicamentos = _dal.ObtenerMedicamentosPorVencer(30);

                // Filtrar por rango de fecha de vencimiento
                return medicamentos
                    .Where(m => m.FechaVencimiento >= desde && 
                                m.FechaVencimiento <= hasta)
                    .ToList();
            }
            catch
            {
                return new List<ReporteMedicamentoVencer>();
            }
        }

        /// <summary>
        /// Obtiene productos vendidos en el rango de fechas especificado
        /// </summary>
        public List<ReporteProductoVendido> ObtenerProductosVendidos(
            DateTime desde, DateTime hasta)
        {
            try
            {
                return _dal.ObtenerProductosMasVendidos(desde, hasta);
            }
            catch
            {
                return new List<ReporteProductoVendido>();
            }
        }

        // ── EXPORTAR A EXCEL ──────────────────────────────────────
        public string ExportarVentasExcel(
            List<ReporteVenta> datos, DateTime desde, DateTime hasta)
        {
            string path = ObtenerRutaExcel($"Ventas_{desde:yyyyMMdd}_{hasta:yyyyMMdd}");

            using (var pkg = new ExcelPackage())
            {
                var ws = pkg.Workbook.Worksheets.Add("Ventas");

                // Título
                ws.Cells["A1"].Value = "REPORTE DE VENTAS";
                ws.Cells["A1"].Style.Font.Bold = true;
                ws.Cells["A1"].Style.Font.Size = 14;
                ws.Cells["A2"].Value =
                    $"Período: {desde:dd/MM/yyyy} al {hasta:dd/MM/yyyy}";
                ws.Cells["A3"].Value =
                    $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm}";

                // Encabezados
                string[] headers = {
                    "Comprobante","Cliente","DNI","Producto","Tipo",
                    "Cantidad","Precio Unit.","Subtotal","Total Venta",
                    "Forma Pago","Vendedor","Fecha"
                };
                for (int i = 0; i < headers.Length; i++)
                {
                    ws.Cells[5, i + 1].Value = headers[i];
                    ws.Cells[5, i + 1].Style.Font.Bold = true;
                    ws.Cells[5, i + 1].Style.Fill.PatternType =
                        ExcelFillStyle.Solid;
                    ws.Cells[5, i + 1].Style.Fill.BackgroundColor
                        .SetColor(System.Drawing.Color.FromArgb(0, 112, 192));
                    ws.Cells[5, i + 1].Style.Font.Color
                        .SetColor(System.Drawing.Color.White);
                }

                // Datos
                int row = 6;
                decimal sumaTotal = 0;
                foreach (var d in datos)
                {
                    ws.Cells[row, 1].Value = d.NumeroComprobante;
                    ws.Cells[row, 2].Value = d.Cliente;
                    ws.Cells[row, 3].Value = d.Dni;
                    ws.Cells[row, 4].Value = d.Producto;
                    ws.Cells[row, 5].Value = d.TipoProducto;
                    ws.Cells[row, 6].Value = d.Cantidad;
                    ws.Cells[row, 7].Value = d.PrecioUnitario;
                    ws.Cells[row, 8].Value = d.Subtotal;
                    ws.Cells[row, 9].Value = d.ImporteTotal;
                    ws.Cells[row, 10].Value = d.FormaPago;
                    ws.Cells[row, 11].Value = d.Vendedor;
                    ws.Cells[row, 12].Value = d.Fecha.ToString("dd/MM/yyyy HH:mm");

                    // Formato moneda
                    ws.Cells[row, 7, row, 9].Style.Numberformat.Format = "#,##0.00";

                    // Alternar color de filas
                    if (row % 2 == 0)
                    {
                        ws.Cells[row, 1, row, 12].Style.Fill.PatternType =
                            ExcelFillStyle.Solid;
                        ws.Cells[row, 1, row, 12].Style.Fill.BackgroundColor
                            .SetColor(System.Drawing.Color.FromArgb(235, 241, 250));
                    }

                    sumaTotal += d.Subtotal;
                    row++;
                }

                // Fila de totales
                ws.Cells[row, 7].Value = "TOTAL:";
                ws.Cells[row, 7].Style.Font.Bold = true;
                ws.Cells[row, 8].Value = sumaTotal;
                ws.Cells[row, 8].Style.Font.Bold = true;
                ws.Cells[row, 8].Style.Numberformat.Format = "#,##0.00";

                ws.Cells[ws.Dimension.Address].AutoFitColumns();
                pkg.SaveAs(new FileInfo(path));
            }

            return path;
        }

        public string ExportarStockBajoExcel(List<ReporteStock> datos)
        {
            string path = ObtenerRutaExcel("StockBajo");

            using (var pkg = new ExcelPackage())
            {
                var ws = pkg.Workbook.Worksheets.Add("Stock Bajo");

                ws.Cells["A1"].Value = "REPORTE DE STOCK BAJO";
                ws.Cells["A1"].Style.Font.Bold = true;
                ws.Cells["A1"].Style.Font.Size = 14;
                ws.Cells["A2"].Value =
                    $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm}";

                string[] headers = {
                    "Tipo","Código","Producto",
                    "Stock Actual","Stock Mínimo","Faltante"
                };
                for (int i = 0; i < headers.Length; i++)
                {
                    ws.Cells[4, i + 1].Value = headers[i];
                    ws.Cells[4, i + 1].Style.Font.Bold = true;
                    ws.Cells[4, i + 1].Style.Fill.PatternType =
                        ExcelFillStyle.Solid;
                    ws.Cells[4, i + 1].Style.Fill.BackgroundColor
                        .SetColor(System.Drawing.Color.FromArgb(197, 90, 17));
                    ws.Cells[4, i + 1].Style.Font.Color
                        .SetColor(System.Drawing.Color.White);
                }

                int row = 5;
                foreach (var d in datos)
                {
                    ws.Cells[row, 1].Value = d.TipoProducto;
                    ws.Cells[row, 2].Value = d.Codigo;
                    ws.Cells[row, 3].Value = d.Nombre;
                    ws.Cells[row, 4].Value = d.StockActual;
                    ws.Cells[row, 5].Value = d.StockMinimo;
                    ws.Cells[row, 6].Value = d.Diferencia;

                    // Rojo si stock = 0
                    if (d.StockActual == 0)
                    {
                        ws.Cells[row, 1, row, 6].Style.Fill.PatternType =
                            ExcelFillStyle.Solid;
                        ws.Cells[row, 1, row, 6].Style.Fill.BackgroundColor
                            .SetColor(System.Drawing.Color.FromArgb(255, 200, 200));
                    }
                    row++;
                }

                ws.Cells[ws.Dimension.Address].AutoFitColumns();
                pkg.SaveAs(new FileInfo(path));
            }

            return path;
        }

        public string ExportarMedicamentosVencerExcel(
            List<ReporteMedicamentoVencer> datos, int diasLimite)
        {
            string path = ObtenerRutaExcel($"MedicamentosVencer_{diasLimite}dias");

            using (var pkg = new ExcelPackage())
            {
                var ws = pkg.Workbook.Worksheets.Add("Por Vencer");

                ws.Cells["A1"].Value =
                    $"MEDICAMENTOS QUE VENCEN EN {diasLimite} DÍAS";
                ws.Cells["A1"].Style.Font.Bold = true;
                ws.Cells["A1"].Style.Font.Size = 14;
                ws.Cells["A2"].Value =
                    $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm}";

                string[] headers = {
                    "Producto","Categoría","Contenido",
                    "Stock","Fecha Vencimiento","Días Restantes","Estado"
                };
                for (int i = 0; i < headers.Length; i++)
                {
                    ws.Cells[4, i + 1].Value = headers[i];
                    ws.Cells[4, i + 1].Style.Font.Bold = true;
                    ws.Cells[4, i + 1].Style.Fill.PatternType =
                        ExcelFillStyle.Solid;
                    ws.Cells[4, i + 1].Style.Fill.BackgroundColor
                        .SetColor(System.Drawing.Color.FromArgb(112, 48, 160));
                    ws.Cells[4, i + 1].Style.Font.Color
                        .SetColor(System.Drawing.Color.White);
                }

                int row = 5;
                foreach (var d in datos)
                {
                    ws.Cells[row, 1].Value = d.Nombre;
                    ws.Cells[row, 2].Value = d.Categoria;
                    ws.Cells[row, 3].Value = d.Contenido;
                    ws.Cells[row, 4].Value = d.StockActual;
                    ws.Cells[row, 5].Value =
                        d.FechaVencimiento.ToString("dd/MM/yyyy");
                    ws.Cells[row, 6].Value = d.DiasRestantes;
                    ws.Cells[row, 7].Value = d.Estado;

                    // Color según urgencia
                    System.Drawing.Color color;
                    if (d.DiasRestantes < 0)
                        color = System.Drawing.Color.FromArgb(255, 200, 200);
                    else if (d.DiasRestantes <= 30)
                        color = System.Drawing.Color.FromArgb(255, 220, 150);
                    else
                        color = System.Drawing.Color.FromArgb(255, 255, 200);

                    ws.Cells[row, 1, row, 7].Style.Fill.PatternType =
                        ExcelFillStyle.Solid;
                    ws.Cells[row, 1, row, 7].Style.Fill.BackgroundColor
                        .SetColor(color);
                    row++;
                }

                ws.Cells[ws.Dimension.Address].AutoFitColumns();
                pkg.SaveAs(new FileInfo(path));
            }

            return path;
        }

        public string ExportarProductosVendidosExcel(
            List<ReporteProductoVendido> datos,
            DateTime desde, DateTime hasta)
        {
            string path = ObtenerRutaExcel(
                $"ProductosMasVendidos_{desde:yyyyMMdd}_{hasta:yyyyMMdd}");

            using (var pkg = new ExcelPackage())
            {
                var ws = pkg.Workbook.Worksheets.Add("Más Vendidos");

                ws.Cells["A1"].Value = "PRODUCTOS MÁS VENDIDOS";
                ws.Cells["A1"].Style.Font.Bold = true;
                ws.Cells["A1"].Style.Font.Size = 14;
                ws.Cells["A2"].Value =
                    $"Período: {desde:dd/MM/yyyy} al {hasta:dd/MM/yyyy}";

                string[] headers = {
                    "Tipo","Producto","Unidades Vendidas",
                    "Nro. Ventas","Ingreso Total S/"
                };
                for (int i = 0; i < headers.Length; i++)
                {
                    ws.Cells[4, i + 1].Value = headers[i];
                    ws.Cells[4, i + 1].Style.Font.Bold = true;
                    ws.Cells[4, i + 1].Style.Fill.PatternType =
                        ExcelFillStyle.Solid;
                    ws.Cells[4, i + 1].Style.Fill.BackgroundColor
                        .SetColor(System.Drawing.Color.FromArgb(0, 176, 80));
                    ws.Cells[4, i + 1].Style.Font.Color
                        .SetColor(System.Drawing.Color.White);
                }

                int row = 5;
                foreach (var d in datos)
                {
                    ws.Cells[row, 1].Value = d.TipoProducto;
                    ws.Cells[row, 2].Value = d.Producto;
                    ws.Cells[row, 3].Value = d.TotalVendido;
                    ws.Cells[row, 4].Value = d.NumeroVentas;
                    ws.Cells[row, 5].Value = d.IngresoTotal;
                    ws.Cells[row, 5].Style.Numberformat.Format = "#,##0.00";
                    row++;
                }

                ws.Cells[ws.Dimension.Address].AutoFitColumns();
                pkg.SaveAs(new FileInfo(path));
            }

            return path;
        }

        public string ExportarResumenDiaExcel(ResumenDia resumen)
        {
            string path = ObtenerRutaExcel(
                $"ResumenDia_{resumen.FechaReporte.Replace("/", "")}");

            using (var pkg = new ExcelPackage())
            {
                var ws = pkg.Workbook.Worksheets.Add("Resumen del Día");

                ws.Cells["A1"].Value = "RESUMEN DEL DÍA - CIERRE DE CAJA";
                ws.Cells["A1"].Style.Font.Bold = true;
                ws.Cells["A1"].Style.Font.Size = 14;
                ws.Cells["A2"].Value =
                    $"Fecha: {resumen.FechaReporte}";
                ws.Cells["A3"].Value =
                    $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm}";

                int row = 5;
                void AgregarFila(string concepto, string valor,
                    bool negrita = false,
                    System.Drawing.Color? color = null)
                {
                    ws.Cells[row, 1].Value = concepto;
                    ws.Cells[row, 2].Value = valor;
                    if (negrita)
                    {
                        ws.Cells[row, 1].Style.Font.Bold = true;
                        ws.Cells[row, 2].Style.Font.Bold = true;
                    }
                    if (color.HasValue)
                    {
                        ws.Cells[row, 1, row, 2].Style.Fill.PatternType =
                            ExcelFillStyle.Solid;
                        ws.Cells[row, 1, row, 2].Style.Fill.BackgroundColor
                            .SetColor(color.Value);
                    }
                    row++;
                }

                AgregarFila("CONCEPTO", "MONTO", true,
                    System.Drawing.Color.FromArgb(0, 112, 192));

                AgregarFila("Total Boletas Emitidas",
                    resumen.TotalBoletas.ToString());
                AgregarFila("Ventas en Efectivo (Contado)",
                    $"S/ {resumen.TotalEfectivo:F2}");
                AgregarFila("Ventas Yape",
                    $"S/ {resumen.TotalYape:F2}");
                AgregarFila("Ventas Plin",
                    $"S/ {resumen.TotalPlin:F2}");
                AgregarFila("Monto Imponible",
                    $"S/ {resumen.TotalImponible:F2}");
                AgregarFila("IGV (18%)",
                    $"S/ {resumen.TotalIgv:F2}");
                AgregarFila("TOTAL GENERAL",
                    $"S/ {resumen.TotalGeneral:F2}", true,
                    System.Drawing.Color.FromArgb(200, 255, 200));

                ws.Column(1).Width = 35;
                ws.Column(2).Width = 20;
                pkg.SaveAs(new FileInfo(path));
            }

            return path;
        }

        /// <summary>
        /// Exporta medicamentos próximos a vencer a Excel
        /// </summary>
        public string ExportarMedicamentosVencer(
            List<ReporteMedicamentoVencer> datos, DateTime desde, DateTime hasta)
        {
            string path = ObtenerRutaExcel(
                $"MedicamentosVencer_{desde:yyyyMMdd}_{hasta:yyyyMMdd}");

            try
            {
                using (var pkg = new ExcelPackage())
                {
                    var ws = pkg.Workbook.Worksheets.Add("Medicamentos");

                    ws.Cells["A1"].Value = "MEDICAMENTOS PRÓXIMOS A VENCER";
                    ws.Cells["A1"].Style.Font.Bold = true;
                    ws.Cells["A1"].Style.Font.Size = 14;
                    ws.Cells["A2"].Value =
                        $"Período: {desde:dd/MM/yyyy} al {hasta:dd/MM/yyyy}";
                    ws.Cells["A3"].Value =
                        $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm}";

                    string[] headers = {
                        "Producto","Categoría","Contenido",
                        "Stock","Fecha Vencimiento","Días Restantes"
                    };
                    for (int i = 0; i < headers.Length; i++)
                    {
                        ws.Cells[5, i + 1].Value = headers[i];
                        ws.Cells[5, i + 1].Style.Font.Bold = true;
                        ws.Cells[5, i + 1].Style.Fill.PatternType =
                            ExcelFillStyle.Solid;
                        ws.Cells[5, i + 1].Style.Fill.BackgroundColor
                            .SetColor(System.Drawing.Color.FromArgb(192, 0, 0));
                        ws.Cells[5, i + 1].Style.Font.Color
                            .SetColor(System.Drawing.Color.White);
                    }

                    int row = 6;
                    foreach (var d in datos)
                    {
                        ws.Cells[row, 1].Value = d.Nombre;
                        ws.Cells[row, 2].Value = d.Categoria;
                        ws.Cells[row, 3].Value = d.Contenido;
                        ws.Cells[row, 4].Value = d.StockActual;
                        ws.Cells[row, 5].Value = d.FechaVencimiento.ToString("dd/MM/yyyy");
                        ws.Cells[row, 6].Value = (d.FechaVencimiento - DateTime.Today).Days;
                        row++;
                    }

                    ws.Cells[ws.Dimension.Address].AutoFitColumns();
                    pkg.SaveAs(new FileInfo(path));
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error exportando a Excel: {ex.Message}");
            }

            return path;
        }

        /// <summary>
        /// Exporta productos vendidos a Excel
        /// </summary>
        public string ExportarProductosVendidos(
            List<ReporteProductoVendido> datos, DateTime desde, DateTime hasta)
        {
            string path = ObtenerRutaExcel(
                $"ProductosVendidos_{desde:yyyyMMdd}_{hasta:yyyyMMdd}");

            try
            {
                using (var pkg = new ExcelPackage())
                {
                    var ws = pkg.Workbook.Worksheets.Add("Productos");

                    ws.Cells["A1"].Value = "PRODUCTOS VENDIDOS";
                    ws.Cells["A1"].Style.Font.Bold = true;
                    ws.Cells["A1"].Style.Font.Size = 14;
                    ws.Cells["A2"].Value =
                        $"Período: {desde:dd/MM/yyyy} al {hasta:dd/MM/yyyy}";
                    ws.Cells["A3"].Value =
                        $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm}";

                    string[] headers = {
                        "Tipo","Producto","Unidades Vendidas",
                        "Nro. Ventas","Ingreso Total S/"
                    };
                    for (int i = 0; i < headers.Length; i++)
                    {
                        ws.Cells[5, i + 1].Value = headers[i];
                        ws.Cells[5, i + 1].Style.Font.Bold = true;
                        ws.Cells[5, i + 1].Style.Fill.PatternType =
                            ExcelFillStyle.Solid;
                        ws.Cells[5, i + 1].Style.Fill.BackgroundColor
                            .SetColor(System.Drawing.Color.FromArgb(0, 112, 192));
                        ws.Cells[5, i + 1].Style.Font.Color
                            .SetColor(System.Drawing.Color.White);
                    }

                    int row = 6;
                    decimal totalIngreso = 0;
                    foreach (var d in datos)
                    {
                        ws.Cells[row, 1].Value = d.TipoProducto;
                        ws.Cells[row, 2].Value = d.Producto;
                        ws.Cells[row, 3].Value = d.TotalVendido;
                        ws.Cells[row, 4].Value = d.NumeroVentas;
                        ws.Cells[row, 5].Value = d.IngresoTotal;
                        ws.Cells[row, 5].Style.Numberformat.Format = "#,##0.00";
                        totalIngreso += d.IngresoTotal;
                        row++;
                    }

                    // Fila de totales
                    ws.Cells[row, 4].Value = "TOTAL:";
                    ws.Cells[row, 4].Style.Font.Bold = true;
                    ws.Cells[row, 5].Value = totalIngreso;
                    ws.Cells[row, 5].Style.Font.Bold = true;
                    ws.Cells[row, 5].Style.Numberformat.Format = "#,##0.00";

                    ws.Cells[ws.Dimension.Address].AutoFitColumns();
                    pkg.SaveAs(new FileInfo(path));
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error exportando a Excel: {ex.Message}");
            }

            return path;
        }

        // ── Helper: ruta de guardado ──────────────────────────────
        private string ObtenerRutaExcel(string nombre)
        {
            string carpeta = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.MyDocuments),
                "PoliclinicoPV", "Reportes");

            Directory.CreateDirectory(carpeta);
            return Path.Combine(carpeta,
                $"{nombre}_{DateTime.Now:HHmmss}.xlsx");
        }
    }
}