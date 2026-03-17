using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PoliclinicoPV.UI
{
    /// <summary>
    /// Métodos compartidos por todos los formularios de reporte.
    /// Cada frm de reporte llama a estos helpers para construir
    /// sus controles comunes.
    /// </summary>
    public static class ReporteBase
    {
        public static Panel ConstruirCabecera(
            string titulo, string subtitulo, Color color)
        {
            var pnl = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.Transparent
            };

            pnl.Paint += (s, e) =>
            {
                var rect = new Rectangle(
                    0, 0, pnl.Width, pnl.Height);
                using (var brush = new LinearGradientBrush(
                    rect, color,
                    ControlPaint.Light(color, 0.3f),
                    LinearGradientMode.Horizontal))
                    e.Graphics.FillRectangle(brush, rect);

                using (var pen = new Pen(
                    ControlPaint.Light(color, 0.5f), 3))
                    e.Graphics.DrawLine(pen,
                        0, pnl.Height - 1,
                        pnl.Width, pnl.Height - 1);
            };

            var lblTit = new Label
            {
                Text = titulo,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(15, 12),
                BackColor = Color.Transparent
            };

            var lblSub = new Label
            {
                Text = subtitulo,
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(220, 235, 255),
                AutoSize = true,
                Location = new Point(260, 16),
                BackColor = Color.Transparent
            };

            pnl.Controls.AddRange(
                new Control[] { lblTit, lblSub });
            return pnl;
        }

        public static DataGridView ConstruirGrid(
            Point loc, Size size, Color color)
        {
            var grid = new DataGridView
            {
                Location = loc,
                Size = size,
                ReadOnly = true,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle =
                    DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.FromArgb(224, 224, 224),
                Font = new Font("Segoe UI", 8.5F),
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill
            };

            grid.ColumnHeadersDefaultCellStyle.BackColor = color;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 8.5F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(5, 4, 5, 4);
            grid.ColumnHeadersHeight = 36;
            grid.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            grid.EnableHeadersVisualStyles = false;

            grid.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(248, 249, 255);
            grid.DefaultCellStyle.SelectionBackColor =
                ControlPaint.Light(color, 0.5f);
            grid.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(33, 33, 33);
            grid.RowTemplate.Height = 30;

            return grid;
        }

        public static Button ConstruirBotonCerrar()
        {
            var btn = new Button
            {
                Text = "✖  CERRAR",
                Size = new Size(160, 36),
                Location = new Point(10, 10),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(80, 80, 100),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor =
                Color.FromArgb(180, 180, 200);
            btn.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(230, 232, 240);
            btn.Click += (s, e) =>
                ((Form)((Button)s).FindForm()).Close();
            return btn;
        }
    }
}