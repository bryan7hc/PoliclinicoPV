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
    public partial class frmReporteStock : Form
    {
        private readonly ReporteBLL _bll = new ReporteBLL();
        private readonly Color _colorModulo = Color.FromArgb(25, 118, 210);
        private readonly Color _colorClaro = Color.FromArgb(66, 165, 245);
        private DataGridView grid;
        private Label lblContador;

        public frmReporteStock()
        {
            InitializeComponent();
        }

        private void frmReporteStock_Load(object sender, EventArgs e)
        {
            ConfigurarFormulario();
            ConstruirUI();
            Cargar();
        }

        private void ConfigurarFormulario()
        {
            this.Text = "Reporte de Stock Bajo";
            this.Size = new Size(900, 600);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(235, 242, 255);
            this.Font = new Font("Segoe UI", 9F);
        }

        private void ConstruirUI()
        {
            var pnlCab = ReporteBase.ConstruirCabecera(
                "📦  REPORTE DE STOCK BAJO",
                "Productos con stock por debajo del mínimo",
                _colorModulo);
            this.Controls.Add(pnlCab);

            // Barra de acciones
            var pnlAcciones = new Panel
            {
                Size = new Size(870, 50),
                Location = new Point(15, 58),
                BackColor = Color.White
            };

            var btnActualizar = new Button
            {
                Text = "🔄  Actualizar",
                Size = new Size(130, 28),
                Location = new Point(15, 11),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = _colorModulo,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnActualizar.FlatAppearance.BorderSize = 0;
            btnActualizar.Click += (s, e) => Cargar();

            var btnExcel = new Button
            {
                Text = "📥  Exportar Excel",
                Size = new Size(145, 28),
                Location = new Point(160, 11),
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
                Location = new Point(330, 16),
                AutoSize = true
            };

            var lblLeyenda = new Label
            {
                Text = "🔴 Sin stock   🟠 Stock bajo",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(100, 100, 120),
                Location = new Point(570, 16),
                AutoSize = true
            };

            pnlAcciones.Controls.AddRange(new Control[]
                { btnActualizar, btnExcel, lblContador, lblLeyenda });
            this.Controls.Add(pnlAcciones);

            // Grid
            grid = ReporteBase.ConstruirGrid(
                new Point(15, 116),
                new Size(870, 420),
                _colorModulo);

            grid.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn
                    { HeaderText = "Tipo",         FillWeight = 15 },
                new DataGridViewTextBoxColumn
                    { HeaderText = "Código",       FillWeight = 12 },
                new DataGridViewTextBoxColumn
                    { HeaderText = "Producto",     FillWeight = 38 },
                new DataGridViewTextBoxColumn
                    { HeaderText = "Stock Actual", FillWeight = 15 },
                new DataGridViewTextBoxColumn
                    { HeaderText = "Stock Mínimo", FillWeight = 15 },
                new DataGridViewTextBoxColumn
                    { HeaderText = "Faltante",     FillWeight = 12 }
            });

            grid.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var fila = grid.Rows[e.RowIndex];
                if (!int.TryParse(
                    fila.Cells[3].Value?.ToString(),
                    out int stock)) return;

                if (stock == 0)
                {
                    fila.DefaultCellStyle.BackColor =
                        Color.FromArgb(255, 205, 210);
                    fila.DefaultCellStyle.ForeColor =
                        Color.FromArgb(183, 28, 28);
                }
                else
                {
                    fila.DefaultCellStyle.BackColor =
                        Color.FromArgb(255, 224, 178);
                    fila.DefaultCellStyle.ForeColor =
                        Color.FromArgb(230, 81, 0);
                }
            };

            this.Controls.Add(grid);

            var btnCerrar = ReporteBase.ConstruirBotonCerrar();
            btnCerrar.Location = new Point((900 - 160) / 2, 548);
            this.Controls.Add(btnCerrar);
        }

        private void Cargar()
        {
            try
            {
                var datos = _bll.ObtenerStockBajo();
                grid.Rows.Clear();
                int sinStock = 0;

                foreach (var d in datos)
                {
                    grid.Rows.Add(
                        d.TipoProducto,
                        d.Codigo,
                        d.Nombre,
                        d.StockActual,
                        d.StockMinimo,
                        d.Diferencia);
                    if (d.StockActual == 0) sinStock++;
                }

                lblContador.Text =
                    $"{datos.Count} producto{(datos.Count != 1 ? "s" : "")} " +
                    $"con stock bajo  •  {sinStock} sin stock";
                lblContador.ForeColor = datos.Count == 0
                    ? Color.FromArgb(198, 40, 40) : _colorModulo;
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
                var datos = _bll.ObtenerStockBajo();
                if (datos.Count == 0)
                {
                    MessageBox.Show(
                        "No hay productos con stock bajo.",
                        "Aviso", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }
                string path = _bll.ExportarStockBajoExcel(datos);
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