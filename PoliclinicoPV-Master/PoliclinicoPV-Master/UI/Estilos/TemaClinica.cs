using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PoliclinicoPV.UI.Estilos
{
    /// <summary>
    /// Sistema de diseño centralizado — Policlinico Santa Fortunata
    /// Estilo: Azul corporativo clínica/hospital
    /// </summary>
    public static class TemaClinica
    {
        // ── PALETA DE COLORES ─────────────────────────────────────

        // Azules principales
        public static Color AzulOscuro = Color.FromArgb(13, 71, 161); // #0D47A1
        public static Color AzulMedio = Color.FromArgb(25, 118, 210); // #1976D2
        public static Color AzulClaro = Color.FromArgb(66, 165, 245); // #42A5F5
        public static Color AzulSuave = Color.FromArgb(227, 242, 253); // #E3F2FD

        // Fondos
        public static Color FondoPrincipal = Color.FromArgb(245, 248, 255);
        public static Color FondoPanel = Color.White;
        public static Color FondoCabecera = Color.FromArgb(13, 71, 161);

        // Texto
        public static Color TextoBlanco = Color.White;
        public static Color TextoOscuro = Color.FromArgb(33, 33, 33);
        public static Color TextoGris = Color.FromArgb(117, 117, 117);

        // Estados
        public static Color Verde = Color.FromArgb(46, 125, 50);
        public static Color Rojo = Color.FromArgb(198, 40, 40);
        public static Color Naranja = Color.FromArgb(230, 81, 0);
        public static Color Amarillo = Color.FromArgb(249, 168, 37);

        // ── COLORES POR MÓDULO ────────────────────────────────────
        public static Color ColorPacientes = Color.FromArgb(25, 118, 210); // Azul
        public static Color ColorMonturas = Color.FromArgb(106, 27, 154); // Morado
        public static Color ColorMedicamentos = Color.FromArgb(0, 121, 107); // Verde teal
        public static Color ColorVentas = Color.FromArgb(230, 81, 0);   // Naranja
        public static Color ColorReportes = Color.FromArgb(33, 33, 33);  // Casi negro
        public static Color ColorConfiguracion = Color.FromArgb(69, 90, 100); // Azul gris

        // ── TIPOGRAFÍA ────────────────────────────────────────────
        public static Font FuenteTitulo = new Font("Segoe UI", 13F, FontStyle.Bold);
        public static Font FuenteSubtitulo = new Font("Segoe UI", 10F, FontStyle.Bold);
        public static Font FuenteNormal = new Font("Segoe UI", 9F, FontStyle.Regular);
        public static Font FuenteBoton = new Font("Segoe UI", 9F, FontStyle.Bold);
        public static Font FuenteGrid = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        public static Font FuenteCabecera = new Font("Segoe UI", 14F, FontStyle.Bold);
        public static Font FuenteLabel = new Font("Segoe UI", 9F, FontStyle.Bold);

        // ── APLICAR ESTILO A BOTÓN PRIMARIO ──────────────────────
        public static void EstilarBotonPrimario(Button btn, Color color)
        {
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.Font = FuenteBoton;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Cursor = Cursors.Hand;
            btn.Height = 36;

            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor =
                ControlPaint.Light(color, 0.2f);
            btn.FlatAppearance.MouseDownBackColor =
                ControlPaint.Dark(color, 0.1f);
        }

        public static void EstilarBotonSecundario(Button btn)
        {
            btn.BackColor = Color.White;
            btn.ForeColor = AzulMedio;
            btn.Font = FuenteBoton;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Cursor = Cursors.Hand;
            btn.Height = 36;

            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = AzulMedio;
            btn.FlatAppearance.MouseOverBackColor = AzulSuave;
        }

        public static void EstilarBotonPeligro(Button btn)
        {
            btn.BackColor = Color.White;
            btn.ForeColor = Rojo;
            btn.Font = FuenteBoton;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Cursor = Cursors.Hand;
            btn.Height = 36;

            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Rojo;
            btn.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(255, 235, 235);
        }

        // ── APLICAR ESTILO A TEXTBOX ──────────────────────────────
        public static void EstilarTextBox(TextBox txt)
        {
            txt.Font = FuenteNormal;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.BackColor = Color.White;
            txt.ForeColor = TextoOscuro;
            txt.Height = 28;
        }

        // ── APLICAR ESTILO A DATAGRIDVIEW ─────────────────────────
        public static void EstilarGrid(DataGridView grid, Color colorModulo)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Color.FromArgb(224, 224, 224);
            grid.RowHeadersVisible = false;
            grid.AllowUserToResizeRows = false;
            grid.Font = FuenteGrid;

            // Encabezado
            grid.ColumnHeadersDefaultCellStyle.BackColor = colorModulo;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = FuenteSubtitulo;
            grid.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(5, 5, 5, 5);
            grid.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            grid.ColumnHeadersHeight = 38;
            grid.EnableHeadersVisualStyles = false;

            // Filas
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = TextoOscuro;
            grid.DefaultCellStyle.SelectionBackColor =
                ControlPaint.Light(colorModulo, 0.6f);
            grid.DefaultCellStyle.SelectionForeColor = TextoOscuro;
            grid.DefaultCellStyle.Padding = new Padding(3, 4, 3, 4);
            grid.RowTemplate.Height = 32;

            // Filas alternas
            grid.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(245, 248, 255);
        }

        // ── CREAR PANEL CABECERA ──────────────────────────────────
        public static Panel CrearCabecera(
            Form form, string titulo, string subtitulo,
            Color colorModulo)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = colorModulo
            };

            // Línea decorativa inferior
            var lineaDecorativa = new Panel
            {
                Height = 4,
                Dock = DockStyle.Bottom,
                BackColor = ControlPaint.Light(colorModulo, 0.4f)
            };

            // Título principal
            var lblTitulo = new Label
            {
                Text = titulo,
                Font = FuenteCabecera,
                ForeColor = Color.White,
                AutoSize = false,
                Location = new System.Drawing.Point(20, 10),
                Size = new System.Drawing.Size(600, 30)
            };

            // Subtítulo / descripción
            var lblSub = new Label
            {
                Text = subtitulo,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(200, 230, 255),
                AutoSize = false,
                Location = new System.Drawing.Point(22, 40),
                Size = new System.Drawing.Size(600, 20)
            };

            panel.Controls.Add(lblTitulo);
            panel.Controls.Add(lblSub);
            panel.Controls.Add(lineaDecorativa);

            return panel;
        }
    }
}