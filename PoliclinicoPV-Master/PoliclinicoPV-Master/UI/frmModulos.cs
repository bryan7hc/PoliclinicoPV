using PoliclinicoPV.Models;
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
    public partial class frmModulos : Form
    {
        public frmModulos()
        {
            InitializeComponent();
        }

        private void frmModulos_Load(object sender, EventArgs e)
        {
            ConfigurarFormulario();
            ConstruirUI();
            AplicarPermisos();
        }

        // ─────────────────────────────────────────────────────────
        // CONFIGURACIÓN DEL FORMULARIO
        // ─────────────────────────────────────────────────────────
        private void ConfigurarFormulario()
        {
            this.Text = "Policlinico Santa Fortunata";
            this.Size = new Size(900, 620);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(235, 242, 255);
            this.Font = new Font("Segoe UI", 9F);
        }

        // ─────────────────────────────────────────────────────────
        // CONSTRUCCIÓN DE LA UI
        // ─────────────────────────────────────────────────────────
        private void ConstruirUI()
        {
            // ── CABECERA ──────────────────────────────────────────
            var pnlCabecera = new Panel
            {
                Dock = DockStyle.Top,
                Height = 65,
                BackColor = Color.Transparent
            };

            pnlCabecera.Paint += (s, e) =>
            {
                var rect = new Rectangle(
                    0, 0, pnlCabecera.Width, pnlCabecera.Height);
                using (var brush = new LinearGradientBrush(
                    rect,
                    Color.FromArgb(21, 101, 192),
                    Color.FromArgb(66, 165, 245),
                    LinearGradientMode.Horizontal))
                    e.Graphics.FillRectangle(brush, rect);

                // Línea inferior decorativa
                using (var pen = new Pen(
                    Color.FromArgb(100, 200, 255), 3))
                    e.Graphics.DrawLine(pen,
                        0, pnlCabecera.Height - 1,
                        pnlCabecera.Width,
                        pnlCabecera.Height - 1);
            };

            // Nombre clínica en cabecera
            var lblNombre = new Label
            {
                Text = "POLICLINICO SANTA FORTUNATA",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 10),
                BackColor = Color.Transparent
            };

            var lblBienvenida = new Label
            {
                Text = $"Bienvenido, " +
                            $"{frmLogin.UsuarioActual?.Nombre ?? "Usuario"}" +
                            $"  •  Rol: " +
                            $"{frmLogin.UsuarioActual?.Rol ?? ""}",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(200, 230, 255),
                AutoSize = true,
                Location = new Point(22, 38),
                BackColor = Color.Transparent
            };

            // Hora en la cabecera
            var lblHora = new Label
            {
                Text = DateTime.Now.ToString("dd/MM/yyyy  HH:mm"),
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(200, 230, 255),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            lblHora.Location = new Point(
                900 - lblHora.PreferredWidth - 20, 25);

            // Timer para actualizar hora
            var timer = new Timer { Interval = 1000 };
            timer.Tick += (s, ev) =>
            {
                lblHora.Text = DateTime.Now.ToString(
                    "dd/MM/yyyy  HH:mm:ss");
            };
            timer.Start();

            pnlCabecera.Controls.AddRange(new Control[]
                { lblNombre, lblBienvenida, lblHora });
            this.Controls.Add(pnlCabecera);

            // ── TÍTULO SECCIÓN ────────────────────────────────────
            var lblTitulo = new Label
            {
                Text = "¿Qué módulo deseas gestionar?",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(21, 101, 192),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 75),
                Size = new Size(900, 30),
                BackColor = Color.Transparent
            };
            this.Controls.Add(lblTitulo);

            // ── GRILLA DE TARJETAS ────────────────────────────────
            // 4 columnas x 2 filas = 8 módulos
            var modulos = new (string texto, string icono,
                Color color, string tag)[]
            {
                ("PACIENTES",     "👤", Color.FromArgb(25,  118, 210), "pacientes"),
                ("MONTURAS",      "👓", Color.FromArgb(25,  118, 210), "monturas"),
                ("MEDICAMENTOS",  "💊", Color.FromArgb(25,  118, 210), "medicamentos"),
                ("VENTAS",        "🛒", Color.FromArgb(25,  118, 210), "ventas"),
                ("REPORTES",      "📊", Color.FromArgb(25,  118, 210), "reportes"),
                ("GASTOS",        "💰", Color.FromArgb(158, 158, 158), "gastos"),
                ("USUARIOS",      "⚙️", Color.FromArgb(25,  118, 210), "usuarios"),
                ("CONFIGURACIÓN", "🔧", Color.FromArgb(25,  118, 210), "configuracion")
            };

            int cardW = 170;
            int cardH = 140;
            int cols = 4;
            int espacioH = 30;
            int espacioV = 25;
            int totalW = cols * cardW + (cols - 1) * espacioH;
            int startX = (900 - totalW) / 2;
            int startY = 120;

            bool esAdmin = frmLogin.UsuarioActual?.Rol == "ADMINISTRADOR";

            for (int i = 0; i < modulos.Length; i++)
            {
                int col = i % cols;
                int row = i / cols;
                int x = startX + col * (cardW + espacioH);
                int y = startY + row * (cardH + espacioV);

                // Determinar si el módulo es accesible
                bool esAccesible = EsModuloAccesible(modulos[i].tag, esAdmin);

                var card = CrearTarjetaModulo(
                    modulos[i].texto,
                    modulos[i].icono,
                    modulos[i].color,
                    modulos[i].tag,
                    x, y, cardW, cardH,
                    esAccesible);

                this.Controls.Add(card);
            }

            // ── BOTÓN CERRAR SESIÓN ───────────────────────────────
            var btnCerrar = new Button
            {
                Text = "⬅  CERRAR SESIÓN",
                Size = new Size(180, 38),
                Location = new Point((900 - 180) / 2, 530),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(21, 101, 192),
                Cursor = Cursors.Hand
            };
            btnCerrar.FlatAppearance.BorderColor = Color.FromArgb(21, 101, 192);
            btnCerrar.FlatAppearance.BorderSize = 1;
            btnCerrar.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(227, 242, 253);
            btnCerrar.Click += btnCerrarSesion_Click;
            this.Controls.Add(btnCerrar);
        }

        // ─────────────────────────────────────────────────────────
        // VERIFICAR ACCESO A MÓDULO
        // ─────────────────────────────────────────────────────────
        private bool EsModuloAccesible(string tag, bool esAdmin)
        {
            // Módulos públicos: pacientes, ventas
            if (tag == "pacientes" || tag == "ventas")
                return true;

            // Módulos de administrador
            if (tag == "monturas" || tag == "medicamentos" ||
                tag == "reportes" || tag == "usuarios" || 
                tag == "configuracion")
                return esAdmin;

            // Módulos no implementados
            if (tag == "gastos")
                return false;

            return false;
        }

        // ─────────────────────────────────────────────────────────
        // CREAR TARJETA DE MÓDULO
        // ─────────────────────────────────────────────────────────
        private Panel CrearTarjetaModulo(
            string texto, string icono, Color color,
            string tag, int x, int y, int w, int h,
            bool esAccesible = true)
        {
            var card = new Panel
            {
                Size = new Size(w, h),
                Location = new Point(x, y),
                BackColor = esAccesible ? Color.White : Color.FromArgb(240, 240, 245),
                Cursor = esAccesible ? Cursors.Hand : Cursors.No,
                Tag = tag
            };

            // Sombra y borde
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
                Font = new Font("Segoe UI Emoji", 26F),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(w, 60),
                Location = new Point(0, 15),
                BackColor = Color.Transparent,
                ForeColor = esAccesible ? color : Color.FromArgb(150, 150, 150)
            };

            // Nombre del módulo
            var lblTexto = new Label
            {
                Text = texto,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(w, 25),
                Location = new Point(0, 78),
                BackColor = Color.Transparent,
                ForeColor = esAccesible ? Color.FromArgb(50, 50, 70) : Color.FromArgb(120, 120, 120)
            };

            // Indicador de módulo restringido (candado)
            if (!esAccesible)
            {
                var lblCandado = new Label
                {
                    Text = "🔒",
                    Font = new Font("Segoe UI Emoji", 14F),
                    AutoSize = true,
                    Location = new Point(w - 22, 3),
                    BackColor = Color.Transparent
                };
                card.Controls.Add(lblCandado);
            }

            // Línea de color inferior
            var lineaColor = new Panel
            {
                Size = new Size(40, 3),
                Location = new Point((w - 40) / 2, 108),
                BackColor = esAccesible ? color : Color.FromArgb(180, 180, 180)
            };

            card.Controls.AddRange(new Control[]
                { lblIcono, lblTexto, lineaColor });

            // Efectos hover (solo si es accesible)
            EventHandler mouseEnter = (s, e) =>
            {
                if (!esAccesible) return;
                card.BackColor = Color.FromArgb(245, 248, 255);
                lineaColor.Size = new Size(70, 3);
                lineaColor.Location = new Point((w - 70) / 2, 108);
            };

            EventHandler mouseLeave = (s, e) =>
            {
                if (!esAccesible) return;
                card.BackColor = Color.White;
                lineaColor.Size = new Size(40, 3);
                lineaColor.Location = new Point((w - 40) / 2, 108);
            };

            // Aplicar hover a la card y a todos sus hijos
            card.MouseEnter += mouseEnter;
            card.MouseLeave += mouseLeave;
            lblIcono.MouseEnter += mouseEnter;
            lblIcono.MouseLeave += mouseLeave;
            lblTexto.MouseEnter += mouseEnter;
            lblTexto.MouseLeave += mouseLeave;
            lineaColor.MouseEnter += mouseEnter;
            lineaColor.MouseLeave += mouseLeave;

            // Click en la card y en sus hijos (solo si es accesible)
            MouseEventHandler clickHandler = (s, e) =>
            {
                if (esAccesible)
                    ModuloClick(tag, card);
            };

            card.MouseClick += clickHandler;
            lblIcono.MouseClick += (s, e) => 
            { 
                if (esAccesible) 
                    ModuloClick(tag, card); 
            };
            lblTexto.MouseClick += (s, e) => 
            { 
                if (esAccesible) 
                    ModuloClick(tag, card); 
            };
            lineaColor.MouseClick += (s, e) => 
            { 
                if (esAccesible) 
                    ModuloClick(tag, card); 
            };

            return card;
        }

        // ─────────────────────────────────────────────────────────
        // CLICK EN MÓDULO
        // ─────────────────────────────────────────────────────────
        private void ModuloClick(string tag, Panel card)
        {
            // Animación de click
            card.BackColor = Color.FromArgb(227, 242, 253);

            // Verificar permisos
            bool esAdmin = frmLogin.UsuarioActual?.Rol == "ADMINISTRADOR";

            switch (tag)
            {
                case "pacientes":
                    AbrirFormulario(new frmPacientes());
                    break;
                case "monturas":
                    if (!esAdmin)
                    {
                        MessageBox.Show(
                            "Solo el Administrador puede acceder\n" +
                            "a la gestión de Monturas.",
                            "Acceso restringido",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        break;
                    }
                    AbrirFormulario(new frmMonturas());
                    break;
                case "medicamentos":
                    if (!esAdmin)
                    {
                        MessageBox.Show(
                            "Solo el Administrador puede acceder\n" +
                            "a la gestión de Medicamentos.",
                            "Acceso restringido",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        break;
                    }
                    AbrirFormulario(new frmMedicamentos());
                    break;
                case "ventas":
                    AbrirFormulario(new frmVentas());
                    break;
                case "reportes":
                    if (!esAdmin)
                    {
                        MessageBox.Show(
                            "Solo el Administrador puede acceder\n" +
                            "a los Reportes.",
                            "Acceso restringido",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        break;
                    }
                    AbrirFormulario(new frmPanelReportes());
                    break;
                case "gastos":
                    MessageBox.Show(
                        "Módulo GASTOS próximamente disponible.",
                        "En construcción",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    break;
                case "usuarios":
                    if (!esAdmin)
                    {
                        MessageBox.Show(
                            "Solo el Administrador puede acceder\n" +
                            "a la gestión de Usuarios.",
                            "Acceso restringido",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        break;
                    }
                    AbrirFormulario(new frmUsuarios());
                    break;
                case "configuracion":
                    if (!esAdmin)
                    {
                        MessageBox.Show(
                            "Solo el Administrador puede acceder\n" +
                            "a la Configuración.",
                            "Acceso restringido",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        break;
                    }
                    AbrirFormulario(new frmPanelConfiguracion());
                    break;
            }

            // Restaurar color después del click
            var timer = new Timer { Interval = 200 };
            timer.Tick += (s, e) =>
            {
                card.BackColor = Color.White;
                timer.Stop();
                timer.Dispose();
            };
            timer.Start();
        }

        // ─────────────────────────────────────────────────────────
        // PERMISOS POR ROL
        // ─────────────────────────────────────────────────────────
        private void AplicarPermisos()
        {
            // Los módulos restringidos muestran un candado visual
            // si el usuario no es ADMINISTRADOR
            if (frmLogin.UsuarioActual?.Rol != "ADMINISTRADOR")
            {
                // Los módulos de usuarios y configuración
                // mostrarán el mensaje al hacer click
                // No es necesario deshabilitar — el click lo maneja
            }
        }

        // ─────────────────────────────────────────────────────────
        // CERRAR SESIÓN
        // ─────────────────────────────────────────────────────────
        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            var resp = MessageBox.Show(
                "¿Deseas cerrar sesión?",
                "Cerrar sesión",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resp != DialogResult.Yes) return;

            foreach (Form f in Application.OpenForms)
            {
                if (f is frmLogin login)
                {
                    login.Show();
                    break;
                }
            }
            this.Close();
        }

        // ─────────────────────────────────────────────────────────
        // ABRIR FORMULARIO SIN DUPLICADOS
        // ─────────────────────────────────────────────────────────
        private void AbrirFormulario(Form formulario)
        {
            foreach (Form f in Application.OpenForms)
            {
                if (f.GetType() == formulario.GetType())
                {
                    f.BringToFront();
                    formulario.Dispose();
                    return;
                }
            }
            formulario.StartPosition = FormStartPosition.CenterScreen;
            formulario.Show();
        }
    }
}