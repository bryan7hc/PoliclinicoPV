using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using PoliclinicoPV.BusinessLogic;
using PoliclinicoPV.DataAccess;
using PoliclinicoPV.Models;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PoliclinicoPV.UI.Estilos;

namespace PoliclinicoPV.UI
{
    public partial class frmResumenDia : Form
    {
        private readonly ReporteBLL _bll = new ReporteBLL();
        private readonly Color _colorModulo = Color.FromArgb(25, 118, 210);
        private readonly Color _colorClaro = Color.FromArgb(66, 165, 245);
        private DateTimePicker dtpFecha;

        public frmResumenDia()
        {
            InitializeComponent();
        }

        private void frmResumenDia_Load(object sender, EventArgs e)
        {
            ConfigurarFormulario();
            ConstruirUI();
        }

        private void ConfigurarFormulario()
        {
            this.Text = "Resumen del Día — Cierre de Caja";
            this.Size = new Size(900, 680);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 245, 250);
            this.Font = new Font("Segoe UI", 9F);
        }

        private void ConstruirUI()
        {
            var pnlCab = ReporteBase.ConstruirCabecera(
                "💰  RESUMEN DEL DÍA",
                "Cierre de caja diario",
                _colorModulo);
            this.Controls.Add(pnlCab);

            // Selector de fecha
            var pnlFecha = new Panel
            {
                Size = new Size(770, 55),
                Location = new Point(15, 58),
                BackColor = Color.White
            };
            pnlFecha.Paint += (s, e) =>
            {
                using (var pen = new Pen(
                    Color.FromArgb(210, 220, 240), 1))
                    e.Graphics.DrawRectangle(pen,
                        new Rectangle(
                            0, 0,
                            pnlFecha.Width - 1,
                            pnlFecha.Height - 1));
            };

            var lblFecha = new Label
            {
                Text = "FECHA:",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 118, 210),
                Location = new Point(20, 17),
                AutoSize = true
            };

            dtpFecha = new DateTimePicker
            {
                Location = new Point(75, 14),
                Size = new Size(150, 28),
                Font = new Font("Segoe UI", 9F),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today
            };

            var btnBuscar = new Button
            {
                Text = "🔍  Ver Resumen",
                Size = new Size(140, 28),
                Location = new Point(240, 13),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = _colorModulo,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.FlatAppearance.MouseOverBackColor = _colorClaro;
            btnBuscar.Click += (s, e) => Cargar();

            var btnExcel = new Button
            {
                Text = "📥  Excel",
                Size = new Size(100, 28),
                Location = new Point(395, 13),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = _colorModulo,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnExcel.FlatAppearance.BorderSize = 0;
            btnExcel.FlatAppearance.MouseOverBackColor = _colorClaro;
            btnExcel.Click += btnExcel_Click;

            pnlFecha.Controls.AddRange(
                new Control[] { lblFecha, dtpFecha, btnBuscar, btnExcel });
            this.Controls.Add(pnlFecha);

            Cargar();

            // Botón cerrar
            var btnCerrar = ReporteBase.ConstruirBotonCerrar();
            btnCerrar.Location = new Point((800 - 160) / 2, 630);
            this.Controls.Add(btnCerrar);
        }

        private Panel _pnlResumen;

        private void Cargar()
        {
            try
            {
                if (_pnlResumen != null)
                {
                    this.Controls.Remove(_pnlResumen);
                    _pnlResumen.Dispose();
                }

                var r = _bll.ObtenerResumenDia(dtpFecha.Value);

                _pnlResumen = new Panel
                {
                    Size = new Size(770, 500),
                    Location = new Point(15, 125),
                    BackColor = Color.White
                };

                _pnlResumen.Paint += (s, e) =>
                {
                    using (var pen = new Pen(
                        Color.FromArgb(210, 220, 240), 1))
                        e.Graphics.DrawRectangle(pen,
                            new Rectangle(
                                0, 0,
                                _pnlResumen.Width - 1,
                                _pnlResumen.Height - 1));
                    using (var brush = new SolidBrush(_colorModulo))
                        e.Graphics.FillRectangle(brush,
                            new Rectangle(
                                0, 0, _pnlResumen.Width, 4));
                };

                // Título
                var lblTit = new Label
                {
                    Text = $"RESUMEN DEL {r.FechaReporte}",
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = _colorModulo,
                    Location = new Point(20, 15),
                    AutoSize = true
                };
                _pnlResumen.Controls.Add(lblTit);

                // Filas de datos
                int y = 50;
                AgregarFila(_pnlResumen, "Total Boletas Emitidas",
                    r.TotalBoletas.ToString(), y, false);
                y += 45;

                AgregarFila(_pnlResumen, "💵  Ventas en Efectivo (Contado)",
                    $"S/ {r.TotalEfectivo:F2}", y, false);
                y += 45;

                AgregarFila(_pnlResumen, "📱  Ventas Yape",
                    $"S/ {r.TotalYape:F2}", y, false);
                y += 45;

                AgregarFila(_pnlResumen, "📱  Ventas Plin",
                    $"S/ {r.TotalPlin:F2}", y, false);
                y += 45;

                // Separador
                var sep = new Panel
                {
                    Size = new Size(730, 1),
                    Location = new Point(20, y),
                    BackColor = Color.FromArgb(210, 220, 240)
                };
                _pnlResumen.Controls.Add(sep);
                y += 15;

                AgregarFila(_pnlResumen, "Monto Imponible",
                    $"S/ {r.TotalImponible:F2}", y, false);
                y += 45;

                AgregarFila(_pnlResumen, "IGV (18%)",
                    $"S/ {r.TotalIgv:F2}", y, false);
                y += 45;

                // Total destacado
                var pnlTotal = new Panel
                {
                    Size = new Size(730, 60),
                    Location = new Point(20, y),
                    BackColor = Color.FromArgb(235, 242, 255)
                };

                var lblTotalTit = new Label
                {
                    Text = "IMPORTE TOTAL DEL DÍA",
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = _colorModulo,
                    Location = new Point(20, 15),
                    AutoSize = true
                };

                var lblTotalVal = new Label
                {
                    Text = $"S/ {r.TotalGeneral:F2}",
                    Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                    ForeColor = _colorModulo,
                    Location = new Point(550, 10),
                    AutoSize = true
                };

                pnlTotal.Controls.AddRange(
                    new Control[] { lblTotalTit, lblTotalVal });
                _pnlResumen.Controls.Add(pnlTotal);

                this.Controls.Add(_pnlResumen);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AgregarFila(Panel parent, string concepto,
            string valor, int y, bool destacado)
        {
            var lblCon = new Label
            {
                Text = concepto,
                Font = new Font("Segoe UI",
                    destacado ? 10F : 9F,
                    destacado ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = Color.FromArgb(70, 80, 120),
                Location = new Point(30, y),
                AutoSize = true
            };

            var lblVal = new Label
            {
                Text = valor,
                Font = new Font("Segoe UI",
                    destacado ? 11F : 9.5F, FontStyle.Bold),
                ForeColor = destacado
                    ? _colorModulo : Color.FromArgb(33, 33, 33),
                Location = new Point(600, y - 2),
                AutoSize = true
            };

            parent.Controls.AddRange(
                new Control[] { lblCon, lblVal });
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            try
            {
                var r = _bll.ObtenerResumenDia(dtpFecha.Value);
                string path = _bll.ExportarResumenDiaExcel(r);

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