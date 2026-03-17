using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PoliclinicoPV.UI.Estilos;

namespace PoliclinicoPV.UI
{
    public partial class frmPanelReportes : Form
    {
        private readonly Color _colorModulo =
            Color.FromArgb(25, 118, 210);
        private readonly Color _colorClaro =
            Color.FromArgb(66, 165, 245);

        public frmPanelReportes()
        {
            InitializeComponent();
        }

        private void frmPanelReportes_Load(object sender, EventArgs e)
        {
            ConfigurarFormulario();
            ConstruirUI();
        }

        private void ConfigurarFormulario()
        {
            this.Text = "Panel de Reportes";
            this.Size = new Size(950, 620);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(235, 242, 255);
            this.Font = new Font("Segoe UI", 9F);
        }

        private void ConstruirUI()
        {
            // ── CABECERA ──────────────────────────────────────────
            var pnlCabecera = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.Transparent
            };

            pnlCabecera.Paint += (s, e) =>
            {
                var rect = new Rectangle(
                    0, 0,
                    pnlCabecera.Width,
                    pnlCabecera.Height);
                using (var brush = new LinearGradientBrush(
                    rect, _colorModulo, _colorClaro,
                    LinearGradientMode.Horizontal))
                    e.Graphics.FillRectangle(brush, rect);

                using (var pen = new Pen(
                    Color.FromArgb(150, 150, 150), 3))
                    e.Graphics.DrawLine(pen,
                        0, pnlCabecera.Height - 1,
                        pnlCabecera.Width,
                        pnlCabecera.Height - 1);
            };

            var lblTitulo = new Label
            {
                Text = "📊  PANEL DE REPORTES",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(15, 12),
                BackColor = Color.Transparent
            };

            var lblSub = new Label
            {
                Text = "Consulta y exporta reportes del sistema",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(200, 200, 200),
                AutoSize = true,
                Location = new Point(215, 16),
                BackColor = Color.Transparent
            };

            pnlCabecera.Controls.AddRange(
                new Control[] { lblTitulo, lblSub });
            this.Controls.Add(pnlCabecera);

            // ── TÍTULO SECCIÓN ────────────────────────────────────
            var lblSeccion = new Label
            {
                Text = "¿Qué reporte deseas generar?",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 118, 210),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 60),
                Size = new Size(950, 35),
                BackColor = Color.Transparent
            };
            this.Controls.Add(lblSeccion);

            // ── TARJETAS DE REPORTES ──────────────────────────────
            var reportes = new (string titulo, string icono,
                string descripcion, Color color, string tag)[]
            {
                (
                    "Ventas por\nFecha",
                    "📋",
                    "Consulta todas las ventas\nen un rango de fechas",
                    Color.FromArgb(25, 118, 210),
                    "ventas"
                ),
                (
                    "Resumen\ndel Día",
                    "💰",
                    "Cierre de caja diario\ncon totales por método de pago",
                    Color.FromArgb(25, 118, 210),
                    "resumen"
                ),
                (
                    "Stock\nBajo",
                    "📦",
                    "Productos con stock\npor debajo del mínimo",
                    Color.FromArgb(25, 118, 210),
                    "stock"
                ),
                (
                    "Medicamentos\npor Vencer",
                    "💊",
                    "Medicamentos próximos\na vencer o ya vencidos",
                    Color.FromArgb(25, 118, 210),
                    "medicamentos"
                ),
                (
                    "Productos\nMás Vendidos",
                    "🏆",
                    "Ranking de productos\ncon mayor volumen de ventas",
                    Color.FromArgb(25, 118, 210),
                    "productos"
                )
            };

            int cardW = 165;
            int cardH = 195;
            int espacio = 20;
            int totalW = reportes.Length * cardW +
                          (reportes.Length - 1) * espacio;
            int startX = (950 - totalW) / 2;
            int startY = 110;

            for (int i = 0; i < reportes.Length; i++)
            {
                int x = startX + i * (cardW + espacio);
                var card = CrearTarjeta(
                    reportes[i].titulo,
                    reportes[i].icono,
                    reportes[i].descripcion,
                    reportes[i].color,
                    reportes[i].tag,
                    x, startY, cardW, cardH);
                this.Controls.Add(card);
            }

            // ── NOTA EXCEL ────────────────────────────────────────
            var lblNota = new Label
            {
                Text = "📥  Todos los reportes pueden exportarse a Excel",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
                ForeColor = Color.FromArgb(100, 120, 140),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 330),
                Size = new Size(950, 25),
                BackColor = Color.Transparent
            };
            this.Controls.Add(lblNota);

            // ── BOTÓN REGRESAR ────────────────────────────────────
            var btnRegresar = new Button
            {
                Text = "⬅  REGRESAR",
                Size = new Size(160, 38),
                Location = new Point((950 - 160) / 2, 375),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(25, 118, 210),
                Cursor = Cursors.Hand
            };
            btnRegresar.FlatAppearance.BorderSize = 2;
            btnRegresar.FlatAppearance.BorderColor =
                Color.FromArgb(25, 118, 210);
            btnRegresar.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(235, 242, 255);
            btnRegresar.Click += (s, e) => this.Close();
            this.Controls.Add(btnRegresar);
        }

        // ─────────────────────────────────────────────────────────
        // CREAR TARJETA
        // ─────────────────────────────────────────────────────────
        private Panel CrearTarjeta(
            string titulo, string icono, string descripcion,
            Color color, string tag,
            int x, int y, int w, int h)
        {
            var card = new Panel
            {
                Size = new Size(w, h),
                Location = new Point(x, y),
                BackColor = Color.White,
                Cursor = Cursors.Hand,
                Tag = tag
            };

            card.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // Borde superior coloreado
                using (var brush = new SolidBrush(color))
                    g.FillRectangle(brush,
                        new Rectangle(0, 0, w, 5));

                // Borde exterior
                using (var pen = new Pen(
                    Color.FromArgb(220, 225, 235), 1))
                    g.DrawRectangle(pen,
                        new Rectangle(0, 0, w - 1, h - 1));
            };

            // Ícono
            var lblIcono = new Label
            {
                Text = icono,
                Font = new Font("Segoe UI Emoji", 28F),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(w, 65),
                Location = new Point(0, 12),
                BackColor = Color.Transparent,
                ForeColor = color
            };

            // Título
            var lblTitulo = new Label
            {
                Text = titulo,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(w, 38),
                Location = new Point(0, 78),
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(40, 40, 60)
            };

            // Descripción
            var lblDesc = new Label
            {
                Text = descripcion,
                Font = new Font("Segoe UI", 7F),
                AutoSize = false,
                TextAlign = ContentAlignment.TopCenter,
                Size = new Size(w - 10, 40),
                Location = new Point(5, 116),
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(110, 110, 130)
            };

            // Línea de color inferior
            var linea = new Panel
            {
                Size = new Size(40, 3),
                Location = new Point((w - 40) / 2, 160),
                BackColor = color
            };

            card.Controls.AddRange(new Control[]
                { lblIcono, lblTitulo, lblDesc, linea });

            // Hover
            EventHandler enter = (s, e) =>
            {
                card.BackColor = Color.FromArgb(245, 247, 255);
                linea.Size = new Size(70, 3);
                linea.Location = new Point((w - 70) / 2, 160);
            };
            EventHandler leave = (s, e) =>
            {
                card.BackColor = Color.White;
                linea.Size = new Size(40, 3);
                linea.Location = new Point((w - 40) / 2, 160);
            };

            foreach (Control ctrl in new Control[]
                { card, lblIcono, lblTitulo, lblDesc, linea })
            {
                ctrl.MouseEnter += enter;
                ctrl.MouseLeave += leave;
                ctrl.MouseClick += (s, e) => AbrirReporte(tag);
            }

            return card;
        }

        // ─────────────────────────────────────────────────────────
        // ABRIR REPORTE
        // ─────────────────────────────────────────────────────────
        private void AbrirReporte(string tag)
        {
            Form frm = null;

            switch (tag)
            {
                case "ventas":
                    frm = new frmReporteVentas();
                    break;
                case "resumen":
                    frm = new frmResumenDia();
                    break;
                case "stock":
                    frm = new frmReporteStock();
                    break;
                case "medicamentos":
                    frm = new frmReporteMedicamentosVencer();
                    break;
                case "productos":
                    frm = new frmReporteProductosVendidos();
                    break;
            }

            if (frm == null) return;
            frm.StartPosition = FormStartPosition.CenterScreen;
            frm.ShowDialog(this);
        }
    }
}