using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using PoliclinicoPV.BusinessLogic;
using PoliclinicoPV.Models;
using OfficeOpenXml;

namespace PoliclinicoPV.UI
{
    public partial class frmPacientes : Form
    {
        private readonly PacienteBLL _bll = new PacienteBLL();
        private int _idSeleccionado = 0;

        // ── Controles ─────────────────────────────────────────────
        private Panel pnlCabecera;
        private Panel pnlCard;
        private Panel pnlGrid;
        private Panel pnlBusqueda;

        private TextBox txtNombres;
        private TextBox txtApellidos;
        private TextBox txtDni;
        private TextBox txtTelefono;
        private TextBox txtDireccion;
        private ComboBox cmboxSexo;

        private Button btnGuardar;
        private Button btnCancelar;
        private Button btnModificar;
        private Button btnEliminar;
        private Button btnRegresar;

        private TextBox txtBuscar;
        private Button btnBuscar;
        private Label lblContador;

        private DataGridView grid;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colApellidos;
        private DataGridViewTextBoxColumn colNombres;
        private DataGridViewTextBoxColumn colSexo;
        private DataGridViewTextBoxColumn colDni;
        private DataGridViewTextBoxColumn colTelefono;
        private DataGridViewTextBoxColumn colDireccion;

        private ToolTip _tooltip = new ToolTip();
        private Timer _timerTooltip;

        public frmPacientes()
        {
            InitializeComponent();
        }

        // ─────────────────────────────────────────────────────────
        // CARGA
        // ─────────────────────────────────────────────────────────
        private void frmPacientes_Load(object sender, EventArgs e)
        {
            ConfigurarFormulario();
            ConstruirUI();
            ConfigurarValidaciones();
            CargarPacientes();
            ModoVista();
        }

        // ─────────────────────────────────────────────────────────
        // CONFIGURACIÓN
        // ─────────────────────────────────────────────────────────
        private void ConfigurarFormulario()
        {
            this.Text = "Gestión de Pacientes";
            this.Size = new Size(1000, 585);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 245, 250);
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
                    rect,
                    Color.FromArgb(21, 101, 192),
                    Color.FromArgb(66, 165, 245),
                    LinearGradientMode.Horizontal))
                    e.Graphics.FillRectangle(brush, rect);

                // Línea inferior
                using (var pen = new Pen(
                    Color.FromArgb(100, 200, 255), 3))
                    e.Graphics.DrawLine(pen,
                        0, pnlCabecera.Height - 1,
                        pnlCabecera.Width,
                        pnlCabecera.Height - 1);
            };

            var lblTitulo = new Label
            {
                Text = "👤  GESTIÓN DE PACIENTES",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(15, 12),
                BackColor = Color.Transparent
            };

            var lblSub = new Label
            {
                Text = "Registra, consulta y administra los pacientes",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(200, 230, 255),
                AutoSize = true,
                Location = new Point(215, 16),
                BackColor = Color.Transparent
            };

            pnlCabecera.Controls.AddRange(
                new Control[] { lblTitulo, lblSub });
            this.Controls.Add(pnlCabecera);
        }

        // ── CARD FORMULARIO (izquierda) ───────────────────────────
        private void ConstruirCardFormulario()
        {
            pnlCard = new Panel
            {
                Size = new Size(335, 540),
                Location = new Point(15, 60),
                BackColor = Color.White
            };

            pnlCard.Paint += (s, e) =>
            {
                using (var pen = new Pen(
                    Color.FromArgb(210, 220, 240), 1))
                    e.Graphics.DrawRectangle(pen,
                        new Rectangle(
                            0, 0,
                            pnlCard.Width - 1,
                            pnlCard.Height - 1));

                // Línea superior azul
                using (var brush = new SolidBrush(
                    Color.FromArgb(25, 118, 210)))
                    e.Graphics.FillRectangle(brush,
                        new Rectangle(0, 0, pnlCard.Width, 4));
            };

            // Título de la card
            var lblCardTitulo = new Label
            {
                Text = "DATOS DEL PACIENTE",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 118, 210),
                Location = new Point(15, 15),
                AutoSize = true
            };
            pnlCard.Controls.Add(lblCardTitulo);

            // Campos
            int yBase = 45;
            int sep = 58;

            txtApellidos = AgregarCampo(pnlCard,
                "APELLIDOS *", 15, yBase, 270);
            txtNombres = AgregarCampo(pnlCard,
                "NOMBRES *", 15, yBase + sep, 270);
            txtDni = AgregarCampo(pnlCard,
                "DNI", 15, yBase + sep * 2, 270);
            txtTelefono = AgregarCampo(pnlCard,
                "TELÉFONO", 15, yBase + sep * 3, 270);
            txtDireccion = AgregarCampo(pnlCard,
                "DIRECCIÓN", 15, yBase + sep * 4, 270);

            // ComboBox Sexo
            var lblSexo = new Label
            {
                Text = "SEXO",
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 120),
                Location = new Point(15, yBase + sep * 5),
                AutoSize = true
            };

            cmboxSexo = new ComboBox
            {
                Location = new Point(15, yBase + sep * 5 + 18),
                Size = new Size(270, 28),
                Font = new Font("Segoe UI", 9F),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(245, 248, 255),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmboxSexo.Items.AddRange(new object[]
                { "MASCULINO", "FEMENINO", "NO_ESPECIFICA" });
            cmboxSexo.SelectedIndex = 2;

            pnlCard.Controls.AddRange(
                new Control[] { lblSexo, cmboxSexo });

            // Separador
            var linea = new Panel
            {
                Size = new Size(300, 1),
                Location = new Point(15, yBase + sep * 6 + 15),
                BackColor = Color.FromArgb(220, 228, 245)
            };
            pnlCard.Controls.Add(linea);

            // Botones GUARDAR y CANCELAR
            btnGuardar = new Button
            {
                Text = "💾  GUARDAR",
                Size = new Size(142, 38),
                Location = new Point(15, yBase + sep * 6 + 25),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(25, 118, 210),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(66, 165, 245);
            btnGuardar.Click += btnGuardar_Click;

            btnCancelar = new Button
            {
                Text = "✖  CANCELAR",
                Size = new Size(142, 38),
                Location = new Point(173, yBase + sep * 6 + 25),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(25, 118, 210),
                Cursor = Cursors.Hand
            };
            btnCancelar.FlatAppearance.BorderSize = 1;
            btnCancelar.FlatAppearance.BorderColor =
                Color.FromArgb(25, 118, 210);
            btnCancelar.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(227, 242, 253);
            btnCancelar.Click += btnCancelar_Click;

            // Botones MODIFICAR y ELIMINAR
            btnModificar = new Button
            {
                Text = "✏  MODIFICAR",
                Size = new Size(142, 38),
                Location = new Point(15, yBase + sep * 6 + 73),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(230, 81, 0),
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnModificar.FlatAppearance.BorderSize = 0;
            btnModificar.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(255, 112, 20);
            btnModificar.Click += btnModificar_Click;

            btnEliminar = new Button
            {
                Text = "🗑  ELIMINAR",
                Size = new Size(142, 38),
                Location = new Point(173, yBase + sep * 6 + 73),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(198, 40, 40),
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnEliminar.FlatAppearance.BorderSize = 1;
            btnEliminar.FlatAppearance.BorderColor =
                Color.FromArgb(198, 40, 40);
            btnEliminar.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(255, 235, 235);
            btnEliminar.Click += btnEliminar_Click;

            // Botón REGRESAR
            btnRegresar = new Button
            {
                Text = "⬅  REGRESAR",
                Size = new Size(300, 23),
                Location = new Point(15, yBase + sep * 6 + 121),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(240, 244, 255),
                ForeColor = Color.FromArgb(70, 80, 100),
                Cursor = Cursors.Hand
            };
            btnRegresar.FlatAppearance.BorderSize = 1;
            btnRegresar.FlatAppearance.BorderColor =
                Color.FromArgb(200, 210, 230);
            btnRegresar.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(220, 230, 255);
            btnRegresar.Click += (s, e) => this.Close();

            pnlCard.Controls.AddRange(new Control[]
            {
                btnGuardar, btnCancelar,
                btnModificar, btnEliminar,
                btnRegresar
            });

            this.Controls.Add(pnlCard);
        }

        // ── PANEL GRID (derecha) ──────────────────────────────────
        private void ConstruirPanelGrid()
        {
            pnlGrid = new Panel
            {
                Size = new Size(730, 540),
                Location = new Point(355, 60),
                BackColor = Color.White
            };

            pnlGrid.Paint += (s, e) =>
            {
                using (var pen = new Pen(
                    Color.FromArgb(210, 220, 240), 1))
                    e.Graphics.DrawRectangle(pen,
                        new Rectangle(
                            0, 0,
                            pnlGrid.Width - 1,
                            pnlGrid.Height - 1));
                using (var brush = new SolidBrush(
                    Color.FromArgb(25, 118, 210)))
                    e.Graphics.FillRectangle(brush,
                        new Rectangle(0, 0, pnlGrid.Width, 4));
            };

            // ── Sección búsqueda ──────────────────────────────────
            pnlBusqueda = new Panel
            {
                Size = new Size(750, 50),
                Location = new Point(10, 15),
                BackColor = Color.FromArgb(245, 248, 255)
            };

            pnlBusqueda.Paint += (s, e) =>
            {
                using (var pen = new Pen(
                    Color.FromArgb(210, 220, 240), 1))
                    e.Graphics.DrawRectangle(pen,
                        new Rectangle(
                            0, 0,
                            pnlBusqueda.Width - 1,
                            pnlBusqueda.Height - 1));
            };

            var lblBuscarTitulo = new Label
            {
                Text = "🔍  BUSCAR:",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(70, 80, 120),
                Location = new Point(10, 16),
                AutoSize = true
            };

            txtBuscar = new TextBox
            {
                Location = new Point(90, 13),
                Size = new Size(400, 28),
                Font = new Font("Segoe UI", 9F),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };
            txtBuscar.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                    EjecutarBusqueda();
            };

            btnBuscar = new Button
            {
                Text = "🔍  Buscar",
                Size = new Size(80, 28),
                Location = new Point(500, 13),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(25, 118, 210),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(66, 165, 245);
            btnBuscar.Click += (s, e) => EjecutarBusqueda();

            // Botón Exportar Excel
            var btnExcel = new Button
            {
                Text = "📥  Excel",
                Size = new Size(80, 28),
                Location = new Point(590, 13),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(25, 118, 210),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnExcel.FlatAppearance.BorderSize = 0;
            btnExcel.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(66, 165, 245);
            btnExcel.Click += btnExportarExcel_Click;

            pnlBusqueda.Controls.AddRange(new Control[]
                { lblBuscarTitulo, txtBuscar, btnBuscar, btnExcel });
            pnlGrid.Controls.Add(pnlBusqueda);

            // ── Contador de registros ─────────────────────────────
            lblContador = new Label
            {
                Text = "0 registros",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(100, 120, 160),
                Location = new Point(10, 72),
                AutoSize = true
            };
            pnlGrid.Controls.Add(lblContador);

            // ── DataGridView ──────────────────────────────────────
            grid = new DataGridView
            {
                Location = new Point(10, 92),
                Size = new Size(715, 435),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.FromArgb(224, 224, 224),
                Font = new Font("Segoe UI", 8.5F),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            // Encabezado
            grid.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(25, 118, 210);
            grid.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 8.5F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(5, 4, 5, 4);
            grid.ColumnHeadersHeight = 36;
            grid.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            grid.EnableHeadersVisualStyles = false;

            // Filas alternas
            grid.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(245, 248, 255);
            grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(187, 222, 251);
            grid.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(33, 33, 33);
            grid.RowTemplate.Height = 30;

            // Columnas
            colId = new DataGridViewTextBoxColumn
            {
                Name = "colId",
                HeaderText = "ID",
                FillWeight = 5
            };
            colApellidos = new DataGridViewTextBoxColumn
            {
                Name = "colApellidos",
                HeaderText = "Apellidos",
                FillWeight = 20
            };
            colNombres = new DataGridViewTextBoxColumn
            {
                Name = "colNombres",
                HeaderText = "Nombres",
                FillWeight = 20
            };
            colSexo = new DataGridViewTextBoxColumn
            {
                Name = "colSexo",
                HeaderText = "Sexo",
                FillWeight = 12
            };
            colDni = new DataGridViewTextBoxColumn
            {
                Name = "colDni",
                HeaderText = "DNI",
                FillWeight = 12
            };
            colTelefono = new DataGridViewTextBoxColumn
            {
                Name = "colTelefono",
                HeaderText = "Teléfono",
                FillWeight = 14
            };
            colDireccion = new DataGridViewTextBoxColumn
            {
                Name = "colDireccion",
                HeaderText = "Dirección",
                FillWeight = 25
            };

            grid.Columns.AddRange(new DataGridViewColumn[]
            {
                colId, colApellidos, colNombres,
                colSexo, colDni, colTelefono, colDireccion
            });

            grid.CellClick -= grid_CellClick;
            grid.CellClick += grid_CellClick;

            pnlGrid.Controls.Add(grid);
            this.Controls.Add(pnlGrid);
        }

        // ── Helper: crear campo con label ─────────────────────────
        private TextBox AgregarCampo(Panel parent, string etiqueta,
            int x, int y, int ancho)
        {
            var lbl = new Label
            {
                Text = etiqueta,
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 120),
                Location = new Point(x, y),
                AutoSize = true
            };

            var txt = new TextBox
            {
                Location = new Point(x, y + 18),
                Size = new Size(ancho, 28),
                Font = new Font("Segoe UI", 9F),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(245, 248, 255)
            };

            parent.Controls.AddRange(new Control[] { lbl, txt });
            return txt;
        }

        // ─────────────────────────────────────────────────────────
        // VALIDACIONES
        // ─────────────────────────────────────────────────────────
        private void ConfigurarValidaciones()
        {
            txtNombres.MaxLength = 100;
            txtApellidos.MaxLength = 100;
            txtDireccion.MaxLength = 200;
            txtTelefono.MaxLength = 15;
            txtDni.MaxLength = 15;

            txtNombres.KeyPress += SoloLetras_KeyPress;
            txtApellidos.KeyPress += SoloLetras_KeyPress;
            txtDireccion.KeyPress += Direccion_KeyPress;
            txtDni.KeyPress += SoloNumeros_KeyPress;
            txtTelefono.KeyPress += SoloNumeros_KeyPress;

            txtNombres.TextChanged += (s, e) =>
                VerificarLimite((TextBox)s, 100, "nombres");
            txtApellidos.TextChanged += (s, e) =>
                VerificarLimite((TextBox)s, 100, "apellidos");
            txtDireccion.TextChanged += (s, e) =>
                VerificarLimite((TextBox)s, 200, "dirección");
        }

        private void SoloLetras_KeyPress(
            object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) &&
                e.KeyChar != ' ' &&
                e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
                MostrarTooltip((Control)sender,
                    "⚠ Solo se permiten letras.");
            }
        }

        private void SoloNumeros_KeyPress(
            object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) &&
                e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
                MostrarTooltip((Control)sender,
                    "⚠ Solo se permiten números.");
            }
        }

        private void Direccion_KeyPress(
            object sender, KeyPressEventArgs e)
        {
            bool ok = char.IsLetterOrDigit(e.KeyChar)
                   || e.KeyChar == ' ' || e.KeyChar == '#'
                   || e.KeyChar == '.' || e.KeyChar == '-'
                   || e.KeyChar == '/' || e.KeyChar == (char)Keys.Back;
            if (!ok)
            {
                e.Handled = true;
                MostrarTooltip((Control)sender,
                    "⚠ Carácter no permitido.");
            }
        }

        private void VerificarLimite(
            TextBox txt, int limite, string campo)
        {
            int rest = limite - txt.Text.Length;
            if (rest <= 10 && rest > 0)
                MostrarTooltip(txt,
                    $"⚠ Te quedan {rest} caracteres en {campo}.");
            else if (rest == 0)
                MostrarTooltip(txt,
                    $"⛔ Límite de {limite} caracteres alcanzado.");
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
        // CARGAR / BUSCAR
        // ─────────────────────────────────────────────────────────
        private void CargarPacientes()
        {
            try
            {
                MostrarEnGrid(_bll.ObtenerTodos());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EjecutarBusqueda()
        {
            try
            {
                string texto = txtBuscar.Text.Trim();
                var lista = string.IsNullOrEmpty(texto)
                    ? _bll.ObtenerTodos()
                    : _bll.Buscar(texto);
                MostrarEnGrid(lista);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostrarEnGrid(List<Paciente> lista)
        {
            grid.Rows.Clear();
            foreach (var p in lista)
            {
                grid.Rows.Add(
                    p.IdPaciente,
                    p.Apellidos,
                    p.Nombres,
                    p.Sexo,
                    p.Dni,
                    p.Telefono,
                    p.Direccion);
                grid.Rows[grid.Rows.Count - 1].Tag = p.IdPaciente;
            }

            // Contador con color
            lblContador.Text = lista.Count == 0
                ? "Sin registros"
                : $"{lista.Count} paciente{(lista.Count != 1 ? "s" : "")} encontrado{(lista.Count != 1 ? "s" : "")}";
            lblContador.ForeColor = lista.Count == 0
                ? Color.FromArgb(198, 40, 40)
                : Color.FromArgb(46, 125, 50);
        }

        // ─────────────────────────────────────────────────────────
        // CLICK EN GRID
        // ─────────────────────────────────────────────────────────
        private void grid_CellClick(object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var fila = grid.Rows[e.RowIndex];
            _idSeleccionado = Convert.ToInt32(fila.Tag);

            txtApellidos.Text = fila.Cells["colApellidos"].Value?.ToString();
            txtNombres.Text = fila.Cells["colNombres"].Value?.ToString();
            txtDni.Text = fila.Cells["colDni"].Value?.ToString();
            txtTelefono.Text = fila.Cells["colTelefono"].Value?.ToString();
            txtDireccion.Text = fila.Cells["colDireccion"].Value?.ToString();

            string sexo = fila.Cells["colSexo"].Value?.ToString();
            cmboxSexo.SelectedItem =
                cmboxSexo.Items.Contains(sexo)
                    ? sexo : "NO_ESPECIFICA";

            btnModificar.Enabled = true;
            btnEliminar.Enabled = true;
        }

        // ─────────────────────────────────────────────────────────
        // CRUD
        // ─────────────────────────────────────────────────────────
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                _bll.Insertar(ObtenerDatos());
                MessageBox.Show("✅ Paciente registrado correctamente.",
                    "Éxito", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarPacientes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0) return;
            try
            {
                var p = ObtenerDatos();
                p.IdPaciente = _idSeleccionado;
                _bll.Actualizar(p);
                MessageBox.Show("✅ Paciente actualizado correctamente.",
                    "Éxito", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarPacientes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0) return;

            var resp = MessageBox.Show(
                $"¿Eliminar a {txtApellidos.Text}, {txtNombres.Text}?\n\n" +
                "Esta acción no se puede deshacer.",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (resp != DialogResult.Yes) return;

            try
            {
                _bll.Eliminar(_idSeleccionado);
                MessageBox.Show("✅ Paciente eliminado correctamente.",
                    "Éxito", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarPacientes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            CargarPacientes();
        }

        // ─────────────────────────────────────────────────────────
        // HELPERS
        // ─────────────────────────────────────────────────────────
        private Paciente ObtenerDatos()
        {
            if (!string.IsNullOrWhiteSpace(txtDni.Text) &&
                txtDni.Text.Trim().Length < 8)
                throw new Exception(
                    "El DNI debe tener al menos 8 dígitos.");

            return new Paciente
            {
                Apellidos = txtApellidos.Text.Trim().ToUpper(),
                Nombres = txtNombres.Text.Trim().ToUpper(),
                Sexo = cmboxSexo.SelectedItem?.ToString()
                            ?? "NO_ESPECIFICA",
                Dni = string.IsNullOrWhiteSpace(txtDni.Text)
                                ? null : txtDni.Text.Trim(),
                Telefono = string.IsNullOrWhiteSpace(txtTelefono.Text)
                                ? null : txtTelefono.Text.Trim(),
                Direccion = string.IsNullOrWhiteSpace(txtDireccion.Text)
                                ? null
                                : txtDireccion.Text.Trim().ToUpper()
            };
        }

        private void LimpiarFormulario()
        {
            txtNombres.Clear();
            txtApellidos.Clear();
            txtDni.Clear();
            txtTelefono.Clear();
            txtDireccion.Clear();
            cmboxSexo.SelectedIndex = 2;
            _idSeleccionado = 0;
            btnModificar.Enabled = false;
            btnEliminar.Enabled = false;
            grid.ClearSelection();
            txtApellidos.Focus();
        }

        private void ModoVista()
        {
            btnModificar.Enabled = false;
            btnEliminar.Enabled = false;
        }

        // ─────────────────────────────────────────────────────────
        // EXPORTAR EXCEL
        // ─────────────────────────────────────────────────────────
        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (grid.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "No hay datos para exportar.",
                        "Aviso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                // Crear carpeta de reportes
                string carpetaReportes = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "PoliclinicoPV", "Reportes");

                if (!Directory.Exists(carpetaReportes))
                    Directory.CreateDirectory(carpetaReportes);

                // Nombre del archivo con fecha/hora
                string nombreArchivo = $"Pacientes_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.xlsx";
                string rutaArchivo = Path.Combine(carpetaReportes, nombreArchivo);

                // Crear Excel
                ExportarPacientesExcel(rutaArchivo);

                MessageBox.Show(
                    $"✅ Archivo Excel generado exitosamente.\n\n" +
                    $"Archivo: {nombreArchivo}\n" +
                    $"Ubicación: {carpetaReportes}",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Abrir archivo
                var resp = MessageBox.Show(
                    "¿Deseas abrir el archivo?",
                    "Confirmación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resp == DialogResult.Yes)
                    System.Diagnostics.Process.Start(rutaArchivo);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al generar el archivo Excel:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ExportarPacientesExcel(string rutaArchivo)
        {
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Pacientes");

                // Encabezados
                worksheet.Cells[1, 1].Value = "ID";
                worksheet.Cells[1, 2].Value = "Apellidos";
                worksheet.Cells[1, 3].Value = "Nombres";
                worksheet.Cells[1, 4].Value = "Sexo";
                worksheet.Cells[1, 5].Value = "DNI";
                worksheet.Cells[1, 6].Value = "Teléfono";
                worksheet.Cells[1, 7].Value = "Dirección";

                // Estilo encabezado
                var headerStyle = worksheet.Cells[1, 1, 1, 7].Style;
                headerStyle.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                headerStyle.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(25, 118, 210));
                headerStyle.Font.Bold = true;
                headerStyle.Font.Color.SetColor(System.Drawing.Color.White);
                headerStyle.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                // Llenar datos
                int fila = 2;
                foreach (DataGridViewRow row in grid.Rows)
                {
                    if (row.IsNewRow) continue;

                    worksheet.Cells[fila, 1].Value = row.Cells[0].Value;
                    worksheet.Cells[fila, 2].Value = row.Cells[1].Value;
                    worksheet.Cells[fila, 3].Value = row.Cells[2].Value;
                    worksheet.Cells[fila, 4].Value = row.Cells[3].Value;
                    worksheet.Cells[fila, 5].Value = row.Cells[4].Value;
                    worksheet.Cells[fila, 6].Value = row.Cells[5].Value;
                    worksheet.Cells[fila, 7].Value = row.Cells[6].Value;

                    fila++;
                }

                // Ajustar ancho de columnas
                worksheet.Column(1).Width = 8;
                worksheet.Column(2).Width = 20;
                worksheet.Column(3).Width = 20;
                worksheet.Column(4).Width = 10;
                worksheet.Column(5).Width = 15;
                worksheet.Column(6).Width = 15;
                worksheet.Column(7).Width = 30;

                // Guardar archivo
                package.SaveAs(new FileInfo(rutaArchivo));
            }
        }
    }
}
