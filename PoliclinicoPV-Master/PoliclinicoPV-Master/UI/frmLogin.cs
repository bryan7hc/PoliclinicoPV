using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using PoliclinicoPV.BusinessLogic;
using PoliclinicoPV.Models;

namespace PoliclinicoPV.UI
{
    public partial class frmLogin : Form
    {
        private readonly UsuarioBLL _usuarioBLL = new UsuarioBLL();
        public static Usuario UsuarioActual { get; private set; }

        // ── Controles creados por código ──────────────────────────
        private PictureBox picLogo;
        private Label lblClinica;
        private Label lblSlogan;
        private Panel pnlCard;
        private Label lblTituloCard;
        private Label lblUsuario;
        private Label lblPassword;
        private TextBox txtUser;
        private TextBox txtPass;
        private Button btnLogin;
        private Label lblError;
        private Label lblVersion;

        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            ConfigurarFormulario();
            ConstruirUI();
        }

        // ─────────────────────────────────────────────────────────
        // CONFIGURACIÓN DEL FORMULARIO
        // ─────────────────────────────────────────────────────────
        private void ConfigurarFormulario()
        {
            this.Text = "Policlinico Santa Fortunata — Login";
            this.Size = new Size(480, 580);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(235, 242, 255);
            this.Font = new Font("Segoe UI", 9F);
        }

        // ─────────────────────────────────────────────────────────
        // CONSTRUCCIÓN DE LA UI POR CÓDIGO
        // ─────────────────────────────────────────────────────────
        private void ConstruirUI()
        {
            // ── FONDO CON DEGRADADO ───────────────────────────────
            this.Paint += (s, e) =>
            {
                var rect = new Rectangle(0, 0, this.Width, 200);
                using (var brush = new LinearGradientBrush(
                    rect,
                    Color.FromArgb(21, 101, 192),   // azul medio
                    Color.FromArgb(66, 165, 245),   // azul claro
                    LinearGradientMode.ForwardDiagonal))
                {
                    e.Graphics.FillRectangle(brush, rect);
                }
            };

            // ── LOGO ──────────────────────────────────────────────
            picLogo = new PictureBox
            {
                Size = new Size(90, 90),
                Location = new Point((480 - 90) / 2, 30),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };

            // Cargar logo con borde circular
            string[] rutas = {
                Path.Combine(
                    Application.StartupPath, "logo.png"),
                Path.Combine(
                    Application.StartupPath, "logo.jpg"),
                Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "logo.png")
            };

            bool logoEncontrado = false;
            foreach (string ruta in rutas)
            {
                if (File.Exists(ruta))
                {
                    try
                    {
                        var img = Image.FromFile(ruta);
                        picLogo.Image = CrearImagenCircular(img, 90);
                        logoEncontrado = true;
                        break;
                    }
                    catch { }
                }
            }

            // Si no hay logo, crear círculo con iniciales
            if (!logoEncontrado)
                picLogo.Image = CrearLogoIniciales("PSF", 90);

            this.Controls.Add(picLogo);

            // ── NOMBRE DE LA CLÍNICA ──────────────────────────────
            lblClinica = new Label
            {
                Text = "POLICLINICO SANTA FORTUNATA",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 130),
                Size = new Size(480, 28),
                BackColor = Color.Transparent
            };
            this.Controls.Add(lblClinica);

            // ── SLOGAN ────────────────────────────────────────────
            lblSlogan = new Label
            {
                Text = "Sistema de Gestión Integral",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
                ForeColor = Color.FromArgb(200, 230, 255),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 158),
                Size = new Size(480, 22),
                BackColor = Color.Transparent
            };
            this.Controls.Add(lblSlogan);

            // ── CARD BLANCA ───────────────────────────────────────
            pnlCard = new Panel
            {
                Size = new Size(360, 310),
                Location = new Point((480 - 360) / 2, 200),
                BackColor = Color.White
            };

            // Sombra simulada
            pnlCard.Paint += (s, e) =>
            {
                var rect = new Rectangle(
                    0, 0, pnlCard.Width - 1, pnlCard.Height - 1);
                using (var pen = new Pen(
                    Color.FromArgb(200, 210, 230), 1))
                    e.Graphics.DrawRectangle(pen, rect);
            };

            this.Controls.Add(pnlCard);

            // ── TÍTULO DE LA CARD ─────────────────────────────────
            lblTituloCard = new Label
            {
                Text = "INICIO DE SESIÓN",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(21, 101, 192),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 20),
                Size = new Size(360, 30)
            };
            pnlCard.Controls.Add(lblTituloCard);

            // Línea separadora bajo el título
            var lineaTitulo = new Panel
            {
                Size = new Size(60, 3),
                Location = new Point((360 - 60) / 2, 54),
                BackColor = Color.FromArgb(66, 165, 245)
            };
            pnlCard.Controls.Add(lineaTitulo);

            // ── CAMPO USUARIO ─────────────────────────────────────
            lblUsuario = new Label
            {
                Text = "USUARIO",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 120),
                Location = new Point(35, 80),
                AutoSize = true
            };
            pnlCard.Controls.Add(lblUsuario);

            txtUser = new TextBox
            {
                Location = new Point(35, 100),
                Size = new Size(290, 32),
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(245, 248, 255)
            };
            txtUser.KeyDown += Campo_KeyDown;
            pnlCard.Controls.Add(txtUser);

            // ── CAMPO CONTRASEÑA ──────────────────────────────────
            lblPassword = new Label
            {
                Text = "CONTRASEÑA",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 120),
                Location = new Point(35, 150),
                AutoSize = true
            };
            pnlCard.Controls.Add(lblPassword);

            txtPass = new TextBox
            {
                Location = new Point(35, 170),
                Size = new Size(290, 32),
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(245, 248, 255),
                PasswordChar = '●'
            };
            txtPass.KeyDown += Campo_KeyDown;
            pnlCard.Controls.Add(txtPass);

            // ── LABEL DE ERROR ────────────────────────────────────
            lblError = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(198, 40, 40),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(35, 215),
                Size = new Size(290, 20),
                Visible = false
            };
            pnlCard.Controls.Add(lblError);

            // ── BOTÓN INICIAR SESIÓN ──────────────────────────────
            btnLogin = new Button
            {
                Text = "INICIAR SESIÓN",
                Location = new Point(35, 245),
                Size = new Size(290, 42),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(21, 101, 192),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(66, 165, 245);
            btnLogin.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(13, 71, 161);
            btnLogin.Click += btnLogin_Click;

            // Efecto degradado en el botón
            btnLogin.Paint += (s, e) =>
            {
                if (!btnLogin.Enabled) return;
                var rect = new Rectangle(
                    0, 0, btnLogin.Width, btnLogin.Height);
                using (var brush = new LinearGradientBrush(
                    rect,
                    Color.FromArgb(21, 101, 192),
                    Color.FromArgb(30, 136, 229),
                    LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(brush, rect);
                }
                // Texto encima del degradado
                var fmt = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };
                e.Graphics.DrawString(
                    btnLogin.Text,
                    btnLogin.Font,
                    Brushes.White,
                    rect, fmt);
            };

            pnlCard.Controls.Add(btnLogin);

            // ── VERSIÓN ───────────────────────────────────────────
            lblVersion = new Label
            {
                Text = "v1.0.0 © 2026 Policlinico Santa Fortunata",
                Font = new Font("Segoe UI", 7.5F),
                ForeColor = Color.FromArgb(150, 160, 180),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 530),
                Size = new Size(480, 20),
                BackColor = Color.Transparent
            };
            this.Controls.Add(lblVersion);

            // ── FOCO INICIAL ──────────────────────────────────────
            txtUser.Focus();
        }

        // ─────────────────────────────────────────────────────────
        // CREAR IMAGEN CIRCULAR DESDE ARCHIVO
        // ─────────────────────────────────────────────────────────
        private Image CrearImagenCircular(Image img, int size)
        {
            var bmp = new Bitmap(size, size);
            var g = Graphics.FromImage(bmp);

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            // Fondo blanco circular
            using (var path = new System.Drawing.Drawing2D.GraphicsPath())
            {
                path.AddEllipse(0, 0, size, size);
                g.SetClip(path);
                g.DrawImage(img, 0, 0, size, size);
                g.ResetClip();
            }

            // Borde blanco
            using (var pen = new Pen(Color.White, 3))
                g.DrawEllipse(pen, 1, 1, size - 3, size - 3);

            g.Dispose();
            return bmp;
        }

        // ─────────────────────────────────────────────────────────
        // CREAR LOGO CON INICIALES SI NO HAY IMAGEN
        // ─────────────────────────────────────────────────────────
        private Image CrearLogoIniciales(string iniciales, int size)
        {
            var bmp = new Bitmap(size, size);
            var g = Graphics.FromImage(bmp);

            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Círculo de fondo blanco semitransparente
            using (var brush = new SolidBrush(
                Color.FromArgb(255, 255, 255)))
            {
                var rect = new Rectangle(2, 2, size - 4, size - 4);
                g.FillEllipse(brush, rect);
            }

            // Borde blanco
            using (var pen = new Pen(Color.White, 2))
                g.DrawEllipse(pen, 2, 2, size - 5, size - 5);

            // Texto de iniciales
            using (var font = new Font(
                "Segoe UI", size / 4F, FontStyle.Bold))
            using (var brush = new SolidBrush(
                Color.FromArgb(21, 101, 192)))
            {
                var fmt = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };
                g.DrawString(iniciales, font, brush,
                    new RectangleF(0, 0, size, size), fmt);
            }

            g.Dispose();
            return bmp;
        }

        // ─────────────────────────────────────────────────────────
        // LÓGICA DE LOGIN
        // ─────────────────────────────────────────────────────────
        private void btnLogin_Click(object sender, EventArgs e)
        {
            IniciarSesion();
        }

        private void Campo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                IniciarSesion();
        }

        private void IniciarSesion()
        {
            lblError.Visible = false;

            try
            {
                btnLogin.Enabled = false;
                btnLogin.Text = "Verificando...";
                btnLogin.Refresh();

                string usuario = txtUser.Text.Trim();
                string contraseña = txtPass.Text;

                UsuarioActual = _usuarioBLL.Login(usuario, contraseña);

                var modulos = new frmModulos();
                modulos.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                // Mostrar error dentro de la card
                lblError.Text = "⚠ " + ex.Message;
                lblError.Visible = true;

                // Sacudir la card para efecto de error
                SacudirFormulario();

                txtPass.Clear();
                txtPass.Focus();
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "INICIAR SESIÓN";
                btnLogin.Refresh();
            }
        }

        // Efecto visual de error — sacude el formulario
        private async void SacudirFormulario()
        {
            Point original = this.Location;
            int[] movimientos = { -8, 8, -6, 6, -4, 4, -2, 2, 0 };

            foreach (int mov in movimientos)
            {
                this.Location = new Point(original.X + mov, original.Y);
                await System.Threading.Tasks.Task.Delay(30);
            }

            this.Location = original;
        }
    }
}
