using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PoliclinicoPV.BusinessLogic;
using PoliclinicoPV.UI.Estilos;
using PoliclinicoPV.UI.Helpers;
using static PoliclinicoPV.UI.Helpers.FiltroFechaHelper;

namespace PoliclinicoPV.UI
{
    public partial class frmReporteVentas : Form
    {
        private readonly ReporteBLL _bll = new ReporteBLL();
        private readonly Color _colorModulo = Color.FromArgb(25, 118, 210);
        private readonly Color _colorClaro = Color.FromArgb(66, 165, 245);

        private DateTimePicker dtpDesde;
        private DateTimePicker dtpHasta;
        private DataGridView grid;
        private Label lblContador;
        private Label lblTotalGeneral;

        public frmReporteVentas()
        {
            InitializeComponent();
        }

        private void frmReporteVentas_Load(object sender, EventArgs e)
        {
            ConfigurarFormulario();
            ConstruirUI();
            Buscar();
        }

        private void ConfigurarFormulario()
        {
            this.Text = "Reporte de Ventas";
            this.Size = new Size(1100, 650);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(235, 242, 255);
            this.Font = new Font("Segoe UI", 9F);
        }

        private void ConstruirUI()
        {
            // Cabecera
            var pnlCab = ReporteBase.ConstruirCabecera(
                "📋  REPORTE DE VENTAS",
                "Consulta ventas por rango de fechas",
                _colorModulo);
            this.Controls.Add(pnlCab);

            // Panel de filtros
            var pnlFiltros = new Panel
            {
                Size = new Size(1070, 55),
                Location = new Point(15, 58),
                BackColor = Color.White
            };
            pnlFiltros.Paint += (s, e) =>
            {
                using (var pen = new Pen(
                    Color.FromArgb(210, 220, 240), 1))
                    e.Graphics.DrawRectangle(pen,
                        new Rectangle(
                            0, 0,
                            pnlFiltros.Width - 1,
                            pnlFiltros.Height - 1));
            };

            var lblDesde = new Label
            {
                Text = "DESDE:",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 100, 140),
                Location = new Point(15, 18),
                AutoSize = true
            };

            dtpDesde = new DateTimePicker
            {
                Location = new Point(65, 15),
                Size = new Size(140, 28),
                Font = new Font("Segoe UI", 9F),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today.AddDays(-30)
            };

            var lblHasta = new Label
            {
                Text = "HASTA:",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 100, 140),
                Location = new Point(220, 18),
                AutoSize = true
            };

            dtpHasta = new DateTimePicker
            {
                Location = new Point(272, 15),
                Size = new Size(140, 28),
                Font = new Font("Segoe UI", 9F),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today
            };

            var btnBuscar = new Button
            {
                Text = "🔍  Buscar",
                Size = new Size(110, 28),
                Location = new Point(425, 14),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = _colorModulo,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.Click += (s, e) => Buscar();

            var btnExcel = new Button
            {
                Text = "📥  Exportar Excel",
                Size = new Size(145, 28),
                Location = new Point(548, 14),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = _colorModulo,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnExcel.FlatAppearance.BorderSize = 0;
            btnExcel.Click += btnExcel_Click;

            lblContador = new Label
            {
                Text = "0 registros",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 100, 140),
                Location = new Point(710, 18),
                AutoSize = true
            };

            lblTotalGeneral = new Label
            {
                Text = "Total: S/ 0.00",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = _colorModulo,
                Location = new Point(900, 16),
                AutoSize = true
            };

            pnlFiltros.Controls.AddRange(new Control[]
            {
                lblDesde, dtpDesde, lblHasta, dtpHasta,
                btnBuscar, btnExcel, lblContador, lblTotalGeneral
            });
            this.Controls.Add(pnlFiltros);

            // Grid
            grid = ReporteBase.ConstruirGrid(
                new Point(15, 120),
                new Size(1070, 470),
                _colorModulo);

            grid.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn
                    { HeaderText = "Comprobante", FillWeight = 14 },
                new DataGridViewTextBoxColumn
                    { HeaderText = "Cliente",     FillWeight = 20 },
                new DataGridViewTextBoxColumn
                    { HeaderText = "DNI",         FillWeight = 10 },
                new DataGridViewTextBoxColumn
                    { HeaderText = "Producto",    FillWeight = 20 },
                new DataGridViewTextBoxColumn
                    { HeaderText = "Tipo",        FillWeight = 10 },
                new DataGridViewTextBoxColumn
                    { HeaderText = "Cant.",       FillWeight = 6 },
                new DataGridViewTextBoxColumn
                    { HeaderText = "P.Unit S/",   FillWeight = 9 },
                new DataGridViewTextBoxColumn
                    { HeaderText = "Subtotal S/", FillWeight = 9 },
                new DataGridViewTextBoxColumn
                    { HeaderText = "Pago",        FillWeight = 9 },
                new DataGridViewTextBoxColumn
                    { HeaderText = "Vendedor",    FillWeight = 12 },
                new DataGridViewTextBoxColumn
                    { HeaderText = "Fecha",       FillWeight = 12 }
            });

            this.Controls.Add(grid);

            // Botón cerrar
            var btnCerrar = ReporteBase.ConstruirBotonCerrar();
            this.Controls.Add(btnCerrar);
        }

        private void Buscar()
        {
            try
            {
                var datos = _bll.ObtenerVentasPorFecha(
                    dtpDesde.Value, dtpHasta.Value);

                grid.Rows.Clear();
                decimal total = 0;

                foreach (var v in datos)
                {
                    grid.Rows.Add(
                        v.NumeroComprobante,
                        v.Cliente,
                        v.Dni,
                        v.Producto,
                        v.TipoProducto,
                        v.Cantidad,
                        $"S/ {v.PrecioUnitario:F2}",
                        $"S/ {v.Subtotal:F2}",
                        v.FormaPago,
                        v.Vendedor,
                        v.Fecha.ToString("dd/MM/yyyy HH:mm"));
                    total += v.Subtotal;
                }

                lblContador.Text =
                    $"{datos.Count} registro{(datos.Count != 1 ? "s" : "")}";
                lblTotalGeneral.Text = $"Total: S/ {total:F2}";
                lblContador.ForeColor = datos.Count == 0
                    ? Color.FromArgb(198, 40, 40)
                    : Color.FromArgb(25, 118, 210);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            try
            {
                var datos = _bll.ObtenerVentasPorFecha(
                    dtpDesde.Value, dtpHasta.Value);

                if (datos.Count == 0)
                {
                    MessageBox.Show(
                        "No hay datos para exportar.",
                        "Aviso", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                string path = _bll.ExportarVentasExcel(
                    datos, dtpDesde.Value, dtpHasta.Value);

                var resp = MessageBox.Show(
                    $"✅ Excel generado correctamente.\n\n" +
                    $"Ruta: {path}\n\n¿Abrir ahora?",
                    "Excel listo",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (resp == DialogResult.Yes)
                    System.Diagnostics.Process.Start(path);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}