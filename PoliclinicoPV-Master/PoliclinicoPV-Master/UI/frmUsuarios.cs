using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using PoliclinicoPV.BusinessLogic;
using PoliclinicoPV.DataAccess;
using PoliclinicoPV.Models;

namespace PoliclinicoPV.UI
{
    public partial class frmUsuarios : Form
    {
        private readonly UsuarioBLL _bll = new UsuarioBLL();
        private readonly UsuarioDAL _dal = new UsuarioDAL();
        private int _idSeleccionado = 0;
        private bool _modoEdicion = false;

        // Color del módulo
        private readonly Color _colorModulo =
            Color.FromArgb(25, 118, 210);
        private readonly Color _colorClaro =
            Color.FromArgb(66, 165, 245);

        // ── Controles ─────────────────────────────────────────────
        private Panel pnlCabecera;
        private Panel pnlCard;
        private Panel pnlGrid;

        private TextBox txtNombre;
        private TextBox txtUsuario;
        private TextBox txtPassword;
        private TextBox txtConfirmar;
        private ComboBox cmboxRol;
        private CheckBox chkEstado;

        private Button btnRegistrar;
        private Button btnModificar;
        private Button btnCambiarPass;
        private Button btnToggleEstado;
        private Button btnEliminar;
        private Button btnCancelar;
        private Button btnRegresar;

        private DataGridView grid;
        private Label lblContador;

        private ToolTip _tooltip = new ToolTip();
        private Timer _timerTooltip;

        public frmUsuarios()
        {
            InitializeComponent();
        }

        // ─────────────────────────────────────────────────────────
        // CARGA
        // ─────────────────────────────────────────────────────────
        private void frmUsuarios_Load(object sender, EventArgs e)
        {
            // Solo ADMINISTRADOR puede acceder
            if (frmLogin.UsuarioActual?.Rol != "ADMINISTRADOR")
            {
                MessageBox.Show(
                    "Solo el Administrador puede acceder\n" +
                    "a la gestión de usuarios.",
                    "Acceso restringido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            ConfigurarFormulario();
            ConstruirUI();
            CargarUsuarios();
            ModoVista();
        }

        private void ConfigurarFormulario()
        {
            this.Text = "Gestión de Usuarios";
            this.Size = new Size(1100, 650);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(235, 242, 255);
            this.Font = new Font("Segoe UI", 9F);
        }

        // ─────────────────────────────────────────────────────────
        // CONSTRUIR UI
        // ─────────────────────────────────────────────────────────
        private void ConstruirUI()
        {
            ConstruirCabecera();
            ConstruirCardFormulario();
            ConstruirPanelGrid();
        }

        // ── CABECERA ──────────────────────────────────────────────
        private void ConstruirCabecera()
        {
            pnlCabecera = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.Transparent
            };

            pnlCabecera.Paint += (s, e) =>
            {
                var rect = new Rectangle(
                    0, 0, pnlCabecera.Width, pnlCabecera.Height);
                using (var brush = new LinearGradientBrush(
                    rect, _colorModulo, _colorClaro,
                    LinearGradientMode.Horizontal))
                    e.Graphics.FillRectangle(brush, rect);

                using (var pen = new Pen(
                    Color.FromArgb(150, 180, 190), 3))
                    e.Graphics.DrawLine(pen,
                        0, pnlCabecera.Height - 1,
                        pnlCabecera.Width,
                        pnlCabecera.Height - 1);
            };

            var lblTitulo = new Label
            {
                Text = "⚙  GESTIÓN DE USUARIOS",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(15, 12),
                BackColor = Color.Transparent
            };

            var lblSub = new Label
            {
                Text = "Administra los usuarios del sistema",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(200, 220, 225),
                AutoSize = true,
                Location = new Point(215, 16),
                BackColor = Color.Transparent
            };

            // Mostrar usuario logueado
            var lblLogueado = new Label
            {
                Text = $"👤 {frmLogin.UsuarioActual?.Nombre}",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(200, 220, 225),
                AutoSize = true,
                Location = new Point(900, 16),
                BackColor = Color.Transparent
            };

            pnlCabecera.Controls.AddRange(new Control[]
                { lblTitulo, lblSub, lblLogueado });
            this.Controls.Add(pnlCabecera);
        }

        // ── CARD FORMULARIO ───────────────────────────────────────
        private void ConstruirCardFormulario()
        {
            pnlCard = new Panel
            {
                Size = new Size(330, 560),
                Location = new Point(15, 60),
                BackColor = Color.White
            };

            pnlCard.Paint += (s, e) =>
            {
                using (var pen = new Pen(
                    Color.FromArgb(200, 210, 215), 1))
                    e.Graphics.DrawRectangle(pen,
                        new Rectangle(
                            0, 0,
                            pnlCard.Width - 1,
                            pnlCard.Height - 1));
                using (var brush = new SolidBrush(_colorModulo))
                    e.Graphics.FillRectangle(brush,
                        new Rectangle(0, 0, pnlCard.Width, 4));
            };

            var lblCardTitulo = new Label
            {
                Text = "DATOS DEL USUARIO",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = _colorModulo,
                Location = new Point(15, 15),
                AutoSize = true
            };
            pnlCard.Controls.Add(lblCardTitulo);

            // Campos
            int yBase = 45;
            int sep = 58;

            txtNombre = AgregarCampo(pnlCard,
                "NOMBRE COMPLETO *", 15, yBase, 300);
            txtUsuario = AgregarCampo(pnlCard,
                "NOMBRE DE USUARIO *", 15, yBase + sep, 300);

            // Password
            txtPassword = AgregarCampo(pnlCard,
                "CONTRASEÑA *", 15, yBase + sep * 2, 300);
            txtPassword.PasswordChar = '●';
            txtPassword.UseSystemPasswordChar = false;

            txtConfirmar = AgregarCampo(pnlCard,
                "CONFIRMAR CONTRASEÑA *", 15, yBase + sep * 3, 300);
            txtConfirmar.PasswordChar = '●';
            txtConfirmar.UseSystemPasswordChar = false;

            // Nota de contraseña
            var lblNotaPass = new Label
            {
                Text = "Mínimo 6 caracteres",
                Font = new Font("Segoe UI", 7F, FontStyle.Italic),
                ForeColor = Color.FromArgb(130, 140, 150),
                Location = new Point(15, yBase + sep * 3 + 48),
                AutoSize = true
            };
            pnlCard.Controls.Add(lblNotaPass);

            // Rol
            var lblRol = new Label
            {
                Text = "ROL *",
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(90, 100, 110),
                Location = new Point(15, yBase + sep * 4 + 10),
                AutoSize = true
            };

            cmboxRol = new ComboBox
            {
                Location = new Point(15, yBase + sep * 4 + 28),
                Size = new Size(180, 28),
                Font = new Font("Segoe UI", 9F),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(240, 242, 245),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmboxRol.Items.AddRange(
                new object[] { "VENDEDOR", "ADMINISTRADOR" });
            cmboxRol.SelectedIndex = 0;

            // Estado
            chkEstado = new CheckBox
            {
                Text = "Usuario ACTIVO",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 125, 50),
                Location = new Point(210, yBase + sep * 4 + 30),
                AutoSize = true,
                Checked = true
            };
            chkEstado.CheckedChanged += (s, e) =>
            {
                chkEstado.Text = chkEstado.Checked
                    ? "Usuario ACTIVO" : "Usuario INACTIVO";
                chkEstado.ForeColor = chkEstado.Checked
                    ? Color.FromArgb(46, 125, 50)
                    : Color.FromArgb(198, 40, 40);
            };

            pnlCard.Controls.AddRange(
                new Control[] { lblRol, cmboxRol, chkEstado });

            // Separador
            var linea = new Panel
            {
                Size = new Size(300, 1),
                Location = new Point(15, yBase + sep * 5 + 5),
                BackColor = Color.FromArgb(200, 210, 215)
            };
            pnlCard.Controls.Add(linea);

            // ── Botones ───────────────────────────────────────────
            int yBtn = yBase + sep * 5 + 15;

            btnRegistrar = CrearBoton(
                "💾  REGISTRAR",
                new Point(15, yBtn),
                new Size(300, 38),
                _colorModulo, Color.White);
            btnRegistrar.Click += btnRegistrar_Click;

            btnModificar = CrearBoton(
                "✏  MODIFICAR",
                new Point(15, yBtn + 48),
                new Size(143, 36),
                Color.FromArgb(230, 81, 0), Color.White);
            btnModificar.Enabled = false;
            btnModificar.Click += btnModificar_Click;

            btnCambiarPass = CrearBotonBorde(
                "🔑  CAMBIAR PASS",
                new Point(172, yBtn + 48),
                new Size(143, 36),
                Color.FromArgb(25, 118, 210));
            btnCambiarPass.Enabled = false;
            btnCambiarPass.Click += btnCambiarPass_Click;

            btnToggleEstado = CrearBotonBorde(
                "🔄  ACTIVAR/DESACTIVAR",
                new Point(15, yBtn + 94),
                new Size(300, 36),
                Color.FromArgb(46, 125, 50));
            btnToggleEstado.Enabled = false;
            btnToggleEstado.Click += btnToggleEstado_Click;

            btnEliminar = CrearBotonBorde(
                "🗑  ELIMINAR USUARIO",
                new Point(15, yBtn + 140),
                new Size(300, 36),
                Color.FromArgb(198, 40, 40));
            btnEliminar.Enabled = false;
            btnEliminar.Click += btnEliminar_Click;

            btnCancelar = new Button
            {
                Text = "✖  CANCELAR",
                Size = new Size(145, 33),
                Location = new Point(15, yBtn + 186),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(240, 242, 245),
                ForeColor = Color.FromArgb(70, 80, 90),
                Cursor = Cursors.Hand
            };
            btnCancelar.FlatAppearance.BorderSize = 1;
            btnCancelar.FlatAppearance.BorderColor =
                Color.FromArgb(180, 190, 200);
            btnCancelar.Click += (s, e) =>
            {
                LimpiarFormulario();
                CargarUsuarios();
            };

            btnRegresar = new Button
            {
                Text = "⬅  REGRESAR",
                Size = new Size(145, 33),
                Location = new Point(170, yBtn + 186),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(240, 242, 245),
                ForeColor = Color.FromArgb(70, 80, 90),
                Cursor = Cursors.Hand
            };
            btnRegresar.FlatAppearance.BorderSize = 1;
            btnRegresar.FlatAppearance.BorderColor =
                Color.FromArgb(180, 190, 200);
            btnRegresar.Click += (s, e) => this.Close();

            pnlCard.Controls.AddRange(new Control[]
            {
                btnRegistrar,   btnModificar,
                btnCambiarPass, btnToggleEstado,
                btnEliminar,    btnCancelar, btnRegresar
            });

            this.Controls.Add(pnlCard);
        }

        // ── PANEL GRID ────────────────────────────────────────────
        private void ConstruirPanelGrid()
        {
            pnlGrid = new Panel
            {
                Size = new Size(730, 560),
                Location = new Point(355, 60),
                BackColor = Color.White
            };

            pnlGrid.Paint += (s, e) =>
            {
                using (var pen = new Pen(
                    Color.FromArgb(200, 210, 215), 1))
                    e.Graphics.DrawRectangle(pen,
                        new Rectangle(
                            0, 0,
                            pnlGrid.Width - 1,
                            pnlGrid.Height - 1));
                using (var brush = new SolidBrush(_colorModulo))
                    e.Graphics.FillRectangle(brush,
                        new Rectangle(0, 0, pnlGrid.Width, 4));
            };

            var lblTitulo = new Label
            {
                Text = "USUARIOS REGISTRADOS",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = _colorModulo,
                Location = new Point(10, 15),
                AutoSize = true
            };

            lblContador = new Label
            {
                Text = "0 usuarios",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(100, 120, 130),
                Location = new Point(10, 38),
                AutoSize = true
            };

            var lblLeyenda = new Label
            {
                Text = "🟢 Activo   🔴 Inactivo   🔵 Administrador   ⬜ Vendedor",
                Font = new Font("Segoe UI", 7.5F),
                ForeColor = Color.FromArgb(100, 120, 130),
                Location = new Point(200, 38),
                AutoSize = true
            };

            pnlGrid.Controls.AddRange(
                new Control[] { lblTitulo, lblContador, lblLeyenda });

            // Grid
            grid = new DataGridView
            {
                Location = new Point(10, 60),
                Size = new Size(710, 490),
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
                GridColor = Color.FromArgb(210, 215, 220),
                Font = new Font("Segoe UI", 9F),
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill
            };

            grid.ColumnHeadersDefaultCellStyle.BackColor =
                _colorModulo;
            grid.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(5, 4, 5, 4);
            grid.ColumnHeadersHeight = 38;
            grid.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            grid.EnableHeadersVisualStyles = false;

            grid.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(242, 244, 246);
            grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(178, 200, 210);
            grid.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(33, 33, 33);
            grid.RowTemplate.Height = 36;

            // Columnas
            grid.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn
                    { Name = "colId",      HeaderText = "ID",
                      FillWeight = 8 },
                new DataGridViewTextBoxColumn
                    { Name = "colNombre",  HeaderText = "Nombre Completo",
                      FillWeight = 30 },
                new DataGridViewTextBoxColumn
                    { Name = "colUsuario", HeaderText = "Usuario",
                      FillWeight = 22 },
                new DataGridViewTextBoxColumn
                    { Name = "colRol",     HeaderText = "Rol",
                      FillWeight = 20 },
                new DataGridViewTextBoxColumn
                    { Name = "colEstado",  HeaderText = "Estado",
                      FillWeight = 15 },
                new DataGridViewTextBoxColumn
                    { Name = "colFecha",   HeaderText = "Registrado",
                      FillWeight = 20 }
            });

            grid.CellFormatting += grid_CellFormatting;
            grid.CellClick -= grid_CellClick;
            grid.CellClick += grid_CellClick;

            pnlGrid.Controls.Add(grid);
            this.Controls.Add(pnlGrid);
        }

        // ─────────────────────────────────────────────────────────
        // COLOREAR FILAS
        // ─────────────────────────────────────────────────────────
        private void grid_CellFormatting(object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var fila = grid.Rows[e.RowIndex];
            string est = fila.Cells["colEstado"].Value?.ToString();
            string rol = fila.Cells["colRol"].Value?.ToString();

            // Usuario logueado — resaltar
            string usuario =
                fila.Cells["colUsuario"].Value?.ToString();
            if (usuario ==
                frmLogin.UsuarioActual?.NombreUsuario)
            {
                fila.DefaultCellStyle.BackColor =
                    Color.FromArgb(200, 230, 255);
                fila.DefaultCellStyle.ForeColor =
                    Color.FromArgb(13, 71, 161);
                fila.DefaultCellStyle.Font =
                    new Font("Segoe UI", 9F, FontStyle.Bold);
                return;
            }

            if (est == "INACTIVO" || est == "False" || est == "0")
            {
                fila.DefaultCellStyle.BackColor =
                    Color.FromArgb(255, 235, 235);
                fila.DefaultCellStyle.ForeColor =
                    Color.FromArgb(150, 100, 100);
            }
            else if (rol == "ADMINISTRADOR")
            {
                fila.DefaultCellStyle.BackColor =
                    Color.FromArgb(235, 240, 250);
                fila.DefaultCellStyle.ForeColor =
                    Color.FromArgb(30, 70, 130);
            }
        }

        // ─────────────────────────────────────────────────────────
        // CARGAR USUARIOS
        // ─────────────────────────────────────────────────────────
        private void CargarUsuarios()
        {
            try
            {
                var lista = _dal.ObtenerTodos();
                grid.Rows.Clear();

                int activos = 0;
                foreach (var u in lista)
                {
                    grid.Rows.Add(
                        u.IdUsuario,
                        u.Nombre,
                        u.NombreUsuario,
                        u.Rol,
                        u.Estado ? "ACTIVO" : "INACTIVO",
                        u.FechaRegistro.ToString("dd/MM/yyyy"));
                    grid.Rows[grid.Rows.Count - 1].Tag =
                        u.IdUsuario;
                    if (u.Estado) activos++;
                }

                lblContador.Text =
                    $"{lista.Count} usuario{(lista.Count != 1 ? "s" : "")}" +
                    $"  •  {activos} activo{(activos != 1 ? "s" : "")}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─────────────────────────────────────────────────────────
        // CLICK EN GRID
        // ─────────────────────────────────────────────────────────
        private void grid_CellClick(object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var fila = grid.Rows[e.RowIndex];
            _idSeleccionado = fila.Tag != null
                ? Convert.ToInt32(fila.Tag) : 0;

            txtNombre.Text = fila.Cells["colNombre"].Value?.ToString();
            txtUsuario.Text = fila.Cells["colUsuario"].Value?.ToString();

            // Limpiar contraseñas al seleccionar
            txtPassword.Clear();
            txtConfirmar.Clear();

            string rol = fila.Cells["colRol"].Value?.ToString();
            cmboxRol.SelectedItem =
                cmboxRol.Items.Contains(rol) ? rol : "VENDEDOR";

            string est = fila.Cells["colEstado"].Value?.ToString();
            chkEstado.Checked = est == "ACTIVO";

            _modoEdicion = true;
            ModoEdicion();

            // Si es el usuario logueado, deshabilitar eliminar
            string usuarioFila =
                fila.Cells["colUsuario"].Value?.ToString();
            if (usuarioFila == frmLogin.UsuarioActual?.NombreUsuario)
            {
                btnEliminar.Enabled = false;
                btnToggleEstado.Enabled = false;
                btnEliminar.Text = "🗑  (Usuario actual)";
            }
        }

        // ─────────────────────────────────────────────────────────
        // REGISTRAR NUEVO USUARIO
        // ─────────────────────────────────────────────────────────
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (_modoEdicion)
            {
                var resp = MessageBox.Show(
                    "Tienes un usuario seleccionado.\n\n" +
                    "¿Registrar como NUEVO usuario?\n" +
                    "(Para modificar usa MODIFICAR)",
                    "¿Nuevo o modificar?",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resp != DialogResult.Yes) return;
                _idSeleccionado = 0;
                _modoEdicion = false;
            }

            if (!ValidarCampos(esNuevo: true)) return;

            try
            {
                var usuario = new Usuario
                {
                    Nombre = txtNombre.Text.Trim(),
                    NombreUsuario = txtUsuario.Text.Trim(),
                    Rol = cmboxRol.SelectedItem.ToString(),
                    Estado = chkEstado.Checked
                };

                _bll.Insertar(usuario, txtPassword.Text);

                MessageBox.Show(
                    $"✅ Usuario '{usuario.NombreUsuario}' " +
                    "registrado correctamente.",
                    "Éxito", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LimpiarFormulario();
                CargarUsuarios();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─────────────────────────────────────────────────────────
        // MODIFICAR USUARIO
        // ─────────────────────────────────────────────────────────
        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0) return;
            if (!ValidarCampos(esNuevo: false)) return;

            try
            {
                var usuario = new Usuario
                {
                    IdUsuario = _idSeleccionado,
                    Nombre = txtNombre.Text.Trim(),
                    NombreUsuario = txtUsuario.Text.Trim(),
                    Rol = cmboxRol.SelectedItem.ToString(),
                    Estado = chkEstado.Checked
                };

                _dal.Actualizar(usuario);

                MessageBox.Show(
                    "✅ Usuario actualizado correctamente.",
                    "Éxito", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LimpiarFormulario();
                CargarUsuarios();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─────────────────────────────────────────────────────────
        // CAMBIAR CONTRASEÑA
        // ─────────────────────────────────────────────────────────
        private void btnCambiarPass_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0) return;

            // Abrir diálogo para nueva contraseña
            using (var frm = new Form())
            {
                frm.Text = "Cambiar Contraseña";
                frm.Size = new Size(400, 280);
                frm.FormBorderStyle = FormBorderStyle.FixedDialog;
                frm.MaximizeBox = false;
                frm.StartPosition = FormStartPosition.CenterParent;
                frm.BackColor = Color.White;
                frm.Font = new Font("Segoe UI", 9F);

                // Título
                var lblTit = new Label
                {
                    Text = $"🔑  Cambiar contraseña de:\n{txtNombre.Text}",
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = _colorModulo,
                    Location = new Point(20, 15),
                    Size = new Size(350, 40),
                    AutoSize = false
                };

                var lblNueva = new Label
                {
                    Text = "NUEVA CONTRASEÑA",
                    Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(90, 100, 110),
                    Location = new Point(20, 65),
                    AutoSize = true
                };

                var txtNueva = new TextBox
                {
                    Location = new Point(20, 83),
                    Size = new Size(340, 28),
                    Font = new Font("Segoe UI", 9F),
                    BorderStyle = BorderStyle.FixedSingle,
                    PasswordChar = '●',
                    BackColor = Color.FromArgb(240, 242, 245)
                };

                var lblConfirm = new Label
                {
                    Text = "CONFIRMAR CONTRASEÑA",
                    Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(90, 100, 110),
                    Location = new Point(20, 125),
                    AutoSize = true
                };

                var txtConfirm = new TextBox
                {
                    Location = new Point(20, 143),
                    Size = new Size(340, 28),
                    Font = new Font("Segoe UI", 9F),
                    BorderStyle = BorderStyle.FixedSingle,
                    PasswordChar = '●',
                    BackColor = Color.FromArgb(240, 242, 245)
                };

                var btnGuardar = new Button
                {
                    Text = "💾  GUARDAR",
                    Size = new Size(160, 36),
                    Location = new Point(20, 190),
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = _colorModulo,
                    ForeColor = Color.White,
                    Cursor = Cursors.Hand
                };
                btnGuardar.FlatAppearance.BorderSize = 0;

                var btnCerrarDlg = new Button
                {
                    Text = "Cancelar",
                    Size = new Size(100, 36),
                    Location = new Point(195, 190),
                    Font = new Font("Segoe UI", 9F),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.White,
                    ForeColor = Color.FromArgb(80, 80, 80),
                    Cursor = Cursors.Hand
                };
                btnCerrarDlg.FlatAppearance.BorderSize = 1;
                btnCerrarDlg.FlatAppearance.BorderColor =
                    Color.FromArgb(200, 200, 200);
                btnCerrarDlg.Click += (s2, e2) => frm.Close();

                btnGuardar.Click += (s2, e2) =>
                {
                    if (string.IsNullOrWhiteSpace(txtNueva.Text) ||
                        txtNueva.Text.Length < 6)
                    {
                        MessageBox.Show(
                            "La contraseña debe tener\nal menos 6 caracteres.",
                            "Aviso", MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    if (txtNueva.Text != txtConfirm.Text)
                    {
                        MessageBox.Show(
                            "Las contraseñas no coinciden.",
                            "Aviso", MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    try
                    {
                        _bll.CambiarPassword(
                            _idSeleccionado, "", txtNueva.Text);

                        MessageBox.Show(
                            "✅ Contraseña actualizada correctamente.",
                            "Éxito", MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                        frm.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                };

                frm.Controls.AddRange(new Control[]
                {
                    lblTit, lblNueva, txtNueva,
                    lblConfirm, txtConfirm,
                    btnGuardar, btnCerrarDlg
                });

                frm.ShowDialog(this);
            }
        }

        // ─────────────────────────────────────────────────────────
        // ACTIVAR / DESACTIVAR
        // ─────────────────────────────────────────────────────────
        private void btnToggleEstado_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0) return;

            bool estaActivo = chkEstado.Checked;
            string accion = estaActivo ? "desactivar" : "activar";

            // No desactivar al último administrador
            if (estaActivo &&
                cmboxRol.SelectedItem?.ToString() == "ADMINISTRADOR")
            {
                var lista = _dal.ObtenerTodos();
                int adminsActivos = 0;
                foreach (var u in lista)
                    if (u.Rol == "ADMINISTRADOR" && u.Estado)
                        adminsActivos++;

                if (adminsActivos <= 1)
                {
                    MessageBox.Show(
                        "No puedes desactivar al único\n" +
                        "administrador activo del sistema.",
                        "Operación no permitida",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
            }

            var resp = MessageBox.Show(
                $"¿Deseas {accion} al usuario:\n{txtNombre.Text}?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resp != DialogResult.Yes) return;

            try
            {
                var usuario = new Usuario
                {
                    IdUsuario = _idSeleccionado,
                    Nombre = txtNombre.Text.Trim(),
                    NombreUsuario = txtUsuario.Text.Trim(),
                    Rol = cmboxRol.SelectedItem.ToString(),
                    Estado = !estaActivo  // toggle
                };

                _dal.Actualizar(usuario);

                MessageBox.Show(
                    $"✅ Usuario {(estaActivo ? "desactivado" : "activado")} " +
                    "correctamente.",
                    "Éxito", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LimpiarFormulario();
                CargarUsuarios();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─────────────────────────────────────────────────────────
        // ELIMINAR USUARIO
        // ─────────────────────────────────────────────────────────
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0) return;

            // No eliminar al usuario logueado
            if (txtUsuario.Text.Trim() ==
                frmLogin.UsuarioActual?.NombreUsuario)
            {
                MessageBox.Show(
                    "No puedes eliminar tu propio usuario.",
                    "Operación no permitida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // No eliminar al último administrador
            if (cmboxRol.SelectedItem?.ToString() == "ADMINISTRADOR")
            {
                var lista = _dal.ObtenerTodos();
                int admins = 0;
                foreach (var u in lista)
                    if (u.Rol == "ADMINISTRADOR") admins++;

                if (admins <= 1)
                {
                    MessageBox.Show(
                        "No puedes eliminar al único\n" +
                        "administrador del sistema.",
                        "Operación no permitida",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
            }

            var resp = MessageBox.Show(
                $"¿Eliminar al usuario:\n{txtNombre.Text} " +
                $"({txtUsuario.Text})?\n\n" +
                "⚠ Esta acción no se puede deshacer.",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (resp != DialogResult.Yes) return;

            try
            {
                EliminarUsuario(_idSeleccionado);

                MessageBox.Show(
                    "✅ Usuario eliminado correctamente.",
                    "Éxito", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LimpiarFormulario();
                CargarUsuarios();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EliminarUsuario(int id)
        {
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySql.Data.MySqlClient.MySqlCommand(
                "DELETE FROM usuarios WHERE id_usuario = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        // ─────────────────────────────────────────────────────────
        // VALIDACIONES
        // ─────────────────────────────────────────────────────────
        private bool ValidarCampos(bool esNuevo)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MostrarTooltip(txtNombre,
                    "⚠ El nombre es obligatorio.");
                txtNombre.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MostrarTooltip(txtUsuario,
                    "⚠ El nombre de usuario es obligatorio.");
                txtUsuario.Focus();
                return false;
            }

            if (esNuevo)
            {
                if (string.IsNullOrWhiteSpace(txtPassword.Text)
                    || txtPassword.Text.Length < 6)
                {
                    MostrarTooltip(txtPassword,
                        "⚠ La contraseña debe tener al menos 6 caracteres.");
                    txtPassword.Focus();
                    return false;
                }

                if (txtPassword.Text != txtConfirmar.Text)
                {
                    MostrarTooltip(txtConfirmar,
                        "⚠ Las contraseñas no coinciden.");
                    txtConfirmar.Focus();
                    return false;
                }
            }

            if (cmboxRol.SelectedIndex < 0)
            {
                MessageBox.Show("Selecciona un rol.",
                    "Aviso", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void MostrarTooltip(Control ctrl, string msg)
        {
            _tooltip.ToolTipIcon = ToolTipIcon.Warning;
            _tooltip.ToolTipTitle = "Atención";
            _tooltip.IsBalloon = true;
            _tooltip.Show(msg, ctrl, 0, -50, 2500);

            _timerTooltip?.Stop();
            _timerTooltip?.Dispose();
            _timerTooltip = new Timer { Interval = 2500 };
            _timerTooltip.Tick += (s, e) =>
            {
                _tooltip.Hide(ctrl);
                _timerTooltip.Stop();
            };
            _timerTooltip.Start();
        }

        // ─────────────────────────────────────────────────────────
        // HELPERS
        // ─────────────────────────────────────────────────────────
        private void LimpiarFormulario()
        {
            txtNombre.Clear();
            txtUsuario.Clear();
            txtPassword.Clear();
            txtConfirmar.Clear();
            cmboxRol.SelectedIndex = 0;
            chkEstado.Checked = true;
            _idSeleccionado = 0;
            _modoEdicion = false;

            btnModificar.Enabled = false;
            btnCambiarPass.Enabled = false;
            btnToggleEstado.Enabled = false;
            btnEliminar.Enabled = false;
            btnRegistrar.Text = "💾  REGISTRAR";
            btnEliminar.Text = "🗑  ELIMINAR USUARIO";

            grid.ClearSelection();
            txtNombre.Focus();
        }

        private void ModoVista()
        {
            btnModificar.Enabled = false;
            btnCambiarPass.Enabled = false;
            btnToggleEstado.Enabled = false;
            btnEliminar.Enabled = false;
        }

        private void ModoEdicion()
        {
            btnModificar.Enabled = true;
            btnCambiarPass.Enabled = true;
            btnToggleEstado.Enabled = true;
            btnEliminar.Enabled = true;
            btnRegistrar.Text = "💾  REGISTRAR NUEVO";

            // Actualizar texto del botón toggle
            btnToggleEstado.Text = chkEstado.Checked
                ? "🔴  DESACTIVAR USUARIO"
                : "🟢  ACTIVAR USUARIO";
        }

        private TextBox AgregarCampo(Panel parent,
            string etiqueta, int x, int y, int ancho)
        {
            var lbl = new Label
            {
                Text = etiqueta,
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(90, 100, 110),
                Location = new Point(x, y),
                AutoSize = true
            };
            var txt = new TextBox
            {
                Location = new Point(x, y + 18),
                Size = new Size(ancho, 28),
                Font = new Font("Segoe UI", 9F),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(240, 242, 245)
            };
            parent.Controls.AddRange(new Control[] { lbl, txt });
            return txt;
        }

        private Button CrearBoton(string texto, Point loc,
            Size size, Color back, Color fore)
        {
            var btn = new Button
            {
                Text = texto,
                Location = loc,
                Size = size,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = back,
                ForeColor = fore,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor =
                ControlPaint.Light(back, 0.2f);
            return btn;
        }

        private Button CrearBotonBorde(string texto,
            Point loc, Size size, Color color)
        {
            var btn = new Button
            {
                Text = texto,
                Location = loc,
                Size = size,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = color,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = color;
            btn.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(240, 242, 246);
            return btn;
        }
    }
}