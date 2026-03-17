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
    public partial class frmReporteMedicamentosVencer : Form
    {
        private readonly ReporteBLL _bll = new ReporteBLL();
        private readonly Color _colorModulo = Color.FromArgb(25, 118, 210);
        private readonly Color _colorClaro = Color.FromArgb(66, 165, 245);
        private DataGridView grid;
        private Label lblContador;
        private ComboBox cmboxDias;

        public frmReporteMedicamentosVencer()
        {
            InitializeComponent();
        }

        private void frmReporteMedicamentosVencer_Load(
            object sender, EventArgs e)
        {
            ConfigurarFormulario();
            ConstruirUI();
            Cargar();
        }

        private void ConfigurarFormulario()
        {
            this.Text = "Medicamentos por Vencer";
            this.Size = new Size(1000, 620);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(235, 242, 255);
            this.Font = new Font("Segoe UI", 9F);
        }

        private void ConstruirUI()
        {
            var pnlCab = ReporteBase.ConstruirCabecera(
                "💊  MEDICAMENTOS POR VENCER",
                "Medicamentos próximos a vencer o ya vencidos",
                _colorModulo);
            this.Controls.Add(pnlCab);

            var pnlAcciones = new Panel
            {
                Size = new Size(970, 50),
                Location = new Point(15, 58),
                BackColor = Color.White
            };

            var lblDias = new Label
            {
                Text = "MOSTRAR VENCIMIENTOS EN:",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 100, 140),
                Location = new Point(15, 17),
                AutoSize = true
            };

            cmboxDias = new ComboBox
            {
                Location = new Point(220, 14),
                Size = new Size(130, 28),
                Font = new Font("Segoe UI", 9F),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmboxDias.Items.AddRange(new object[]
            {
                "30 días",
                "60 días",
                "90 días",
                "180 días",
                "Todos"
            });
            cmboxDias.SelectedIndex = 1; // 60 días por defecto

            var btnBuscar = new Button
            {
                Text = "🔍  Buscar",
                Size = new Size(110, 28),
                Location = new Point(365, 13),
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
                Location = new Point(490, 13),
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
                Text = "0 medicamentos",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = _colorModulo,
                Location = new Point(600, 16),
                AutoSize = true
            };

            pnlAcciones.Controls.AddRange(new Control[]
            {
                lblDias, cmboxDias, btnBuscar,
                btnExcel, lblContador
            });
            this.Controls.Add(pnlAcciones);

            // Grid
            grid = ReporteBase.ConstruirGrid(
                new Point(15, 116),
                new Size(970, 440),
                _colorModulo);

            grid.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn
                    { HeaderText = "Producto",     FillWeight = 20 },
                new DataGridViewTextBoxColumn
                    { HeaderText = "Categoría",    FillWeight = 15 },
                new DataGridViewTextBoxColumn
                    { HeaderText = "Contenido",    FillWeight = 25 },
                new DataGridViewTextBoxColumn
                    { HeaderText = "Stock",        FillWeight = 8 },
                new DataGridViewTextBoxColumn
                    { HeaderText = "Vencimiento",  FillWeight = 13 },
                new DataGridViewTextBoxColumn
                    { HeaderText = "Días Rest.",   FillWeight = 10 },
                new DataGridViewTextBoxColumn
                    { HeaderText = "Estado",       FillWeight = 10 }
            });

            grid.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var fila = grid.Rows[e.RowIndex];
                if (!int.TryParse(
                    fila.Cells[5].Value?.ToString(),
                    out int dias)) return;

                if (dias < 0)
                {
                    fila.DefaultCellStyle.BackColor =
                        Color.FromArgb(255, 205, 210);
                    fila.DefaultCellStyle.ForeColor =
                        Color.FromArgb(183, 28, 28);
                }
                else if (dias <= 30)
                {
                    fila.DefaultCellStyle.BackColor =
                        Color.FromArgb(255, 224, 178);
                    fila.DefaultCellStyle.ForeColor =
                        Color.FromArgb(230, 81, 0);
                }
                else
                {
                    fila.DefaultCellStyle.BackColor =
                        Color.FromArgb(255, 255, 200);
                    fila.DefaultCellStyle.ForeColor =
                        Color.FromArgb(100, 100, 0);
                }
            };

            this.Controls.Add(grid);

            var lblLeyenda = new Label
            {
                Text = "🔴 Vencido   🟠 Vence en ≤30 días   🟡 Próximo a vencer",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(80, 100, 90),
                Location = new Point(15, 562),
                AutoSize = true
            };
            this.Controls.Add(lblLeyenda);

            var btnCerrar = ReporteBase.ConstruirBotonCerrar();
            btnCerrar.Location = new Point(830, 558);
            this.Controls.Add(btnCerrar);
        }

        private void Cargar()
        {
            try
            {
                int dias;
                switch (cmboxDias.SelectedIndex)
                {
                    case 0: dias = 30; break;
                    case 1: dias = 60; break;
                    case 2: dias = 90; break;
                    case 3: dias = 180; break;
                    default: dias = 9999; break;
                }

                var datos = _bll.ObtenerMedicamentosPorVencer(dias);
                grid.Rows.Clear();
                int vencidos = 0;

                foreach (var d in datos)
                {
                    grid.Rows.Add(
                        d.Nombre,
                        d.Categoria,
                        d.Contenido,
                        d.StockActual,
                        d.FechaVencimiento.ToString("dd/MM/yyyy"),
                        d.DiasRestantes,
                        d.Estado);
                    if (d.DiasRestantes < 0) vencidos++;
                }

                lblContador.Text =
                    $"{datos.Count} medicamento{(datos.Count != 1 ? "s" : "")}" +
                    $"  •  🔴 {vencidos} vencido{(vencidos != 1 ? "s" : "")}";
                lblContador.ForeColor = vencidos > 0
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
                int dias;
                switch (cmboxDias.SelectedIndex)
                {
                    case 0: dias = 30; break;
                    case 1: dias = 60; break;
                    case 2: dias = 90; break;
                    case 3: dias = 180; break;
                    default: dias = 9999; break;
                }
                var datos = _bll.ObtenerMedicamentosPorVencer(dias);
                string path =
                    _bll.ExportarMedicamentosVencerExcel(datos, dias);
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