using System;
using System.Drawing;
using System.Windows.Forms;
using PoliclinicoPV.BusinessLogic;
using PoliclinicoPV.Models;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PoliclinicoPV.UI.Estilos;

namespace PoliclinicoPV.UI
{
    public partial class frmReporteProductosVendidos : Form
    {
        private readonly ReporteBLL _bll = new ReporteBLL();
        private readonly Color _colorModulo = Color.FromArgb(25, 118, 210);
        private readonly Color _colorClaro = Color.FromArgb(66, 165, 245);
        private DataGridView grid;
        private Label lblContador;
        private DateTimePicker dtpDesde;
        private DateTimePicker dtpHasta;

        public frmReporteProductosVendidos()
        {
            InitializeComponent();
        }

        private void frmReporteProductosVendidos_Load(
            object sender, EventArgs e)
        {
            ConfigurarFormulario();
            ConstruirUI();
            Cargar();
        }

        private void ConfigurarFormulario()
        {
            this.Text = "Productos Más Vendidos";
            this.Size = new Size(900, 620);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(235, 242, 255);
            this.Font = new Font("Segoe UI", 9F);
        }

        private void ConstruirUI()
        {
            var pnlCab = ReporteBase.ConstruirCabecera(
                "🏆  PRODUCTOS MÁS VENDIDOS",
                "Ranking de productos con mayor volumen de ventas",
                _colorModulo);
            this.Controls.Add(pnlCab);

            var pnlAcciones = new Panel
            {
                Size = new Size(870, 50),
                Location = new Point(15, 58),
                BackColor = Color.White
            };

            var lblDesde = new Label
            {
                Text = "DESDE:",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 100, 140),
                Location = new Point(15, 17),
                AutoSize = true
            };

            dtpDesde = new DateTimePicker
            {
                Location = new Point(65, 13),
                Size = new Size(130, 28),
                Font = new Font("Segoe UI", 9F),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today.AddDays(-30)
            };

            var lblHasta = new Label
            {
                Text = "HASTA:",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 100, 140),
                Location = new Point(208, 17),
                AutoSize = true
            };

            dtpHasta = new DateTimePicker
            {
                Location = new Point(258, 13),
                Size = new Size(130, 28),
                Font = new Font("Segoe UI", 9F),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today
            };

            var btnBuscar = new Button
            {
                Text = "🔍  Buscar",
                Size = new Size(110, 28),
                Location = new Point(400, 13),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = _colorModulo,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.Click += (s, e) => Cargar();

            var btnExcel = new Button
            {
                Text = "📥  Excel",
                Size = new Size(90, 28),
                Location = new Point(525, 13),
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
                Text = "0 productos",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = _colorModulo,
                Location = new Point(635, 16),
                AutoSize = true
            };

            pnlAcciones.Controls.AddRange(new Control[]
            {
                lblDesde, dtpDesde, lblHasta, dtpHasta,
                btnBuscar, btnExcel, lblContador
            });
            this.Controls.Add(pnlAcciones);

            // Grid
            grid = ReporteBase.ConstruirGrid(
                new Point(15, 116),
                new Size(870, 440),
                _colorModulo);

            grid.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn
                    { HeaderText = "#",              FillWeight = 6 },
                new DataGridViewTextBoxColumn
                    { HeaderText = "Tipo",           FillWeight = 13 },
                new DataGridViewTextBoxColumn
                    { HeaderText = "Producto",       FillWeight = 38 },
                new DataGridViewTextBoxColumn
                    { HeaderText = "Unid. Vendidas", FillWeight = 15 },
                new DataGridViewTextBoxColumn
                    { HeaderText = "Nro. Ventas",    FillWeight = 13 },
                new DataGridViewTextBoxColumn
                    { HeaderText = "Ingreso S/",     FillWeight = 15 }
            });

            // Colorear top 3
            grid.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var fila = grid.Rows[e.RowIndex];

                if (e.RowIndex == 0)
                {
                    fila.DefaultCellStyle.BackColor =
                        Color.FromArgb(255, 215, 0);   // oro
                    fila.DefaultCellStyle.ForeColor =
                        Color.FromArgb(80, 60, 0);
                    fila.DefaultCellStyle.Font =
                        new Font("Segoe UI", 9F, FontStyle.Bold);
                }
                else if (e.RowIndex == 1)
                {
                    fila.DefaultCellStyle.BackColor =
                        Color.FromArgb(220, 220, 220); // plata
                    fila.DefaultCellStyle.ForeColor =
                        Color.FromArgb(60, 60, 60);
                }
                else if (e.RowIndex == 2)
                {
                    fila.DefaultCellStyle.BackColor =
                        Color.FromArgb(205, 127, 50);  // bronce
                    fila.DefaultCellStyle.ForeColor =
                        Color.White;
                }
            };

            this.Controls.Add(grid);

            var btnCerrar = ReporteBase.ConstruirBotonCerrar();
            btnCerrar.Location = new Point((900 - 160) / 2, 568);
            this.Controls.Add(btnCerrar);
        }

        private void Cargar()
        {
            try
            {
                var datos = _bll.ObtenerProductosMasVendidos(
                    dtpDesde.Value, dtpHasta.Value);

                grid.Rows.Clear();
                int rank = 1;

                foreach (var d in datos)
                {
                    string medallon = rank == 1 ? "🥇" :
                                      rank == 2 ? "🥈" :
                                      rank == 3 ? "🥉" :
                                      rank.ToString();
                    grid.Rows.Add(
                        medallon,
                        d.TipoProducto,
                        d.Producto,
                        d.TotalVendido,
                        d.NumeroVentas,
                        $"S/ {d.IngresoTotal:F2}");
                    rank++;
                }

                lblContador.Text =
                    $"{datos.Count} producto{(datos.Count != 1 ? "s" : "")}";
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
                var datos = _bll.ObtenerProductosMasVendidos(
                    dtpDesde.Value, dtpHasta.Value);
                string path = _bll.ExportarProductosVendidosExcel(
                    datos, dtpDesde.Value, dtpHasta.Value);
                var resp = MessageBox.Show(
                    $"✅ Excel generado.\n\n¿Abrir ahora?",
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