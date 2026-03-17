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
    public partial class frmMedicamentos : Form
    {
        private readonly MedicamentoBLL _bll = new MedicamentoBLL();
        private int _idSeleccionado = 0;
        private bool _modoEdicion = false;

        // Colores del módulo
        private readonly Color _colorModulo = Color.FromArgb(25, 118, 210);
        private readonly Color _colorClaro = Color.FromArgb(66, 165, 245);

        // ── Controles ─────────────────────────────────────────────
        private Panel pnlCabecera;
        private Panel pnlCard;
        private Panel pnlGrid;
        private Panel pnlBusqueda;

        private TextBox txtProducto;
        private TextBox txtCategoria;
        private TextBox txtFuncion;
        private TextBox txtContenido;
        private TextBox txtStock;
        private TextBox txtFecha;
        private TextBox txtPrecio;
        private TextBox txtDias;
        private ComboBox cmboxEstado;

        private Button btnRegistrar;
        private Button btnCancelar;
        private Button btnModificar;
        private Button btnEliminar;
        private Button btnRegresar;

        private TextBox txtBuscar;
        private Button btnBuscar;
        private Label lblContador;

        private DataGridView grid;
        private DataGridViewTextBoxColumn colProducto;
        private DataGridViewTextBoxColumn colCategoria;
        private DataGridViewTextBoxColumn colFuncion;
        private DataGridViewTextBoxColumn colContenido;
        private DataGridViewTextBoxColumn colFecha;
        private DataGridViewTextBoxColumn colStock;
        private DataGridViewTextBoxColumn colDias;
        private DataGridViewTextBoxColumn colEstado;

        private ToolTip _tooltip = new ToolTip();
        private Timer _timerTooltip;

        public frmMedicamentos()
        {
            InitializeComponent();
        }

        // ─────────────────────────────────────────────────────────
        // CARGA
        // ─────────────────────────────────────────────────────────
        private void frmMedicamentos_Load(object sender, EventArgs e)
        {
            ConfigurarFormulario();
            ConstruirUI();
            ConfigurarValidaciones();
            CargarMedicamentos();
            ModoVista();
        }

        private void ConfigurarFormulario()
        {
            this.Text = "Gestión de Medicamentos";
            this.Size = new Size(1000, 570);   // antes: 1050, 650
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 248, 250);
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
                    Color.FromArgb(150, 255, 220), 3))
                    e.Graphics.DrawLine(pen,
                        0, pnlCabecera.Height - 1,
                        pnlCabecera.Width,
                        pnlCabecera.Height - 1);
            };

            var lblTitulo = new Label
            {
                Text = "💊  GESTIÓN DE MEDICAMENTOS",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(15, 12),
                BackColor = Color.Transparent
            };

            var lblSub = new Label
            {
                Text = "Administra medicamentos y control de vencimiento",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(200, 240, 235),
                AutoSize = true,
                Location = new Point(240, 16),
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
                Size = new Size(295, 510),
                Location = new Point(10, 58),
                BackColor = Color.White
            };

            pnlCard.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(180, 220, 215), 1))
                    e.Graphics.DrawRectangle(pen, new Rectangle(0, 0, pnlCard.Width - 1, pnlCard.Height - 1));
                using (var brush = new SolidBrush(_colorModulo))
                    e.Graphics.FillRectangle(brush, new Rectangle(0, 0, pnlCard.Width, 4));
            };

            var lblCardTitulo = new Label
            {
                Text = "DATOS DEL MEDICAMENTO",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = _colorModulo,
                Location = new Point(12, 12),
                AutoSize = true
            };
            pnlCard.Controls.Add(lblCardTitulo);

            int yBase = 32;
            int sep = 46;   // reducido de 55 → cabe más en menos altura

            txtProducto = AgregarCampo(pnlCard, "PRODUCTO *", 12, yBase, 271);
            txtCategoria = AgregarCampo(pnlCard, "CATEGORÍA *", 12, yBase + sep, 271);
            txtFuncion = AgregarCampo(pnlCard, "FUNCIÓN", 12, yBase + sep * 2, 271);
            txtContenido = AgregarCampo(pnlCard, "CONTENIDO / PRINCIPIO ACTIVO", 12, yBase + sep * 3, 271);

            // Fila: Stock (izq) | Precio (der)
            txtStock = AgregarCampo(pnlCard, "STOCK", 12, yBase + sep * 4, 120);
            txtPrecio = AgregarCampo(pnlCard, "PRECIO S/", 143, yBase + sep * 4, 140);

            // Fila: Fecha caducidad (ancho completo) + ícono calendario
            txtFecha = AgregarCampo(pnlCard, "FECHA CADUCIDAD", 12, yBase + sep * 5, 250);
            txtFecha.ReadOnly = true;
            txtFecha.BackColor = Color.FromArgb(240, 248, 246);
            txtFecha.Cursor = Cursors.Hand;
            txtFecha.Click += AbrirCalendario_Click;

            var lblCalendario = new Label
            {
                Text = "📅",
                Font = new Font("Segoe UI Emoji", 10F),
                Location = new Point(264, yBase + sep * 5 + 16),
                AutoSize = true,
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };
            lblCalendario.Click += AbrirCalendario_Click;
            pnlCard.Controls.Add(lblCalendario);

            // Fila: Días (izq) | Estado (der)
            txtDias = AgregarCampo(pnlCard, "DÍAS DISP.", 12, yBase + sep * 6, 120);
            txtDias.ReadOnly = true;
            txtDias.BackColor = Color.FromArgb(240, 248, 246);
            txtDias.TabStop = false;

            var lblEstado = new Label
            {
                Text = "ESTADO",
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 120, 110),
                Location = new Point(143, yBase + sep * 6),
                AutoSize = true
            };
            cmboxEstado = new ComboBox
            {
                Location = new Point(143, yBase + sep * 6 + 16),
                Size = new Size(140, 28),
                Font = new Font("Segoe UI", 9F),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(240, 248, 246),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmboxEstado.Items.AddRange(new object[] { "VIGENTE", "SIN STOCK", "VENCIDO" });
            cmboxEstado.SelectedIndex = 0;
            pnlCard.Controls.AddRange(new Control[] { lblEstado, cmboxEstado });

            // Separador
            var linea = new Panel
            {
                Size = new Size(271, 1),
                Location = new Point(12, yBase + sep * 7 + 4),
                BackColor = Color.FromArgb(180, 220, 215)
            };
            pnlCard.Controls.Add(linea);

            // Botones compactos
            int yBtn = yBase + sep * 7 + 12;

            btnRegistrar = CrearBoton("💾  REGISTRAR",
                new Point(12, yBtn), new Size(271, 34), _colorModulo, Color.White);
            btnRegistrar.Click += btnRegistrar_Click;

            btnModificar = CrearBoton("✏  MODIFICAR",
                new Point(12, yBtn + 42), new Size(130, 34),
                Color.FromArgb(230, 81, 0), Color.White);
            btnModificar.Enabled = false;
            btnModificar.Click += btnModificar_Click;

            btnEliminar = CrearBotonBorde("🗑  ELIMINAR",
                new Point(153, yBtn + 42), new Size(130, 34),
                Color.FromArgb(198, 40, 40));
            btnEliminar.Enabled = false;
            btnEliminar.Click += btnEliminar_Click;

            btnCancelar = CrearBotonBorde("✖  CANCELAR",
                new Point(12, yBtn + 84), new Size(271, 32), _colorModulo);
            btnCancelar.Click += (s, e) => { LimpiarFormulario(); CargarMedicamentos(); };

            btnRegresar = new Button
            {
                Text = "⬅  REGRESAR",
                Size = new Size(271, 32),
                Location = new Point(12, yBtn + 124),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(232, 245, 243),
                ForeColor = Color.FromArgb(50, 100, 90),
                Cursor = Cursors.Hand
            };
            btnRegresar.FlatAppearance.BorderSize = 1;
            btnRegresar.FlatAppearance.BorderColor = Color.FromArgb(180, 220, 215);
            btnRegresar.FlatAppearance.MouseOverBackColor = Color.FromArgb(210, 240, 235);
            btnRegresar.Click += (s, e) => this.Close();

            pnlCard.Controls.AddRange(new Control[]
                { btnRegistrar, btnModificar, btnEliminar, btnCancelar, btnRegresar });

            this.Controls.Add(pnlCard);
        }

        // ── PANEL GRID (derecha) ──────────────────────────────────
        private void ConstruirPanelGrid()
        {
            pnlGrid = new Panel
            {
                Size = new Size(800, 530),
                Location = new Point(315, 58),
                BackColor = Color.White
            };

            pnlGrid.Paint += (s, e) =>
            {
                using (var pen = new Pen(
                    Color.FromArgb(180, 220, 215), 1))
                    e.Graphics.DrawRectangle(pen,
                        new Rectangle(
                            0, 0,
                            pnlGrid.Width - 1,
                            pnlGrid.Height - 1));
                using (var brush = new SolidBrush(_colorModulo))
                    e.Graphics.FillRectangle(brush,
                        new Rectangle(0, 0, pnlGrid.Width, 4));
            };

            // Búsqueda
            pnlBusqueda = new Panel
            {
                Size = new Size(750, 50),
                Location = new Point(10, 15),
                BackColor = Color.FromArgb(240, 248, 246)
            };

            pnlBusqueda.Paint += (s, e) =>
            {
                using (var pen = new Pen(
                    Color.FromArgb(180, 220, 215), 1))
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
                ForeColor = Color.FromArgb(0, 100, 90),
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
                if (e.KeyCode == Keys.Enter) EjecutarBusqueda();
            };

            btnBuscar = new Button
            {
                Text = "Buscar",
                Size = new Size(80, 28),
                Location = new Point(500, 13),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = _colorModulo,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.FlatAppearance.MouseOverBackColor = _colorClaro;
            btnBuscar.Click += (s, e) => EjecutarBusqueda();

            // Botón Exportar Excel
            var btnExcel = new Button
            {
                Text = "📥  Excel",
                Size = new Size(80, 30),
                Location = new Point(590, 13),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = _colorModulo,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnExcel.FlatAppearance.BorderSize = 0;
            btnExcel.FlatAppearance.MouseOverBackColor = _colorClaro;
            btnExcel.Click += btnExportarExcel_Click;

            pnlBusqueda.Controls.AddRange(new Control[]
                { lblBuscarTitulo, txtBuscar, btnBuscar, btnExcel });
            pnlGrid.Controls.Add(pnlBusqueda);

            // Contador + leyenda
            lblContador = new Label
            {
                Text = "0 registros",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(0, 100, 90),
                Location = new Point(10, 72),
                AutoSize = true
            };

            var lblLeyenda = new Label
            {
                Text = "🔴 Vencido   🟠 Vence pronto   ⬜ Vigente",
                Font = new Font("Segoe UI", 7.5F),
                ForeColor = Color.FromArgb(80, 130, 120),
                Location = new Point(200, 72),
                AutoSize = true
            };

            pnlGrid.Controls.AddRange(
                new Control[] { lblContador, lblLeyenda });

            // Grid
            grid = new DataGridView
            {
                Location = new Point(10, 92),
                Size = new Size(758, 408),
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
                GridColor = Color.FromArgb(200, 230, 225),
                Font = new Font("Segoe UI", 8.5F),
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill
            };

            grid.ColumnHeadersDefaultCellStyle.BackColor = _colorModulo;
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
                Color.FromArgb(240, 248, 246);
            grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(178, 223, 219);
            grid.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(33, 33, 33);
            grid.RowTemplate.Height = 30;

            // Columnas
            colProducto = new DataGridViewTextBoxColumn
            {
                Name = "colProducto",
                HeaderText = "Producto",
                FillWeight = 18
            };
            colCategoria = new DataGridViewTextBoxColumn
            {
                Name = "colCategoria",
                HeaderText = "Categoría",
                FillWeight = 15
            };
            colFuncion = new DataGridViewTextBoxColumn
            {
                Name = "colFuncion",
                HeaderText = "Función",
                FillWeight = 13
            };
            colContenido = new DataGridViewTextBoxColumn
            {
                Name = "colContenido",
                HeaderText = "Contenido",
                FillWeight = 20
            };
            colFecha = new DataGridViewTextBoxColumn
            {
                Name = "colFecha",
                HeaderText = "Vencimiento",
                FillWeight = 11
            };
            colStock = new DataGridViewTextBoxColumn
            {
                Name = "colStock",
                HeaderText = "Stock",
                FillWeight = 7
            };
            colDias = new DataGridViewTextBoxColumn
            {
                Name = "colDias",
                HeaderText = "Días Rest.",
                FillWeight = 9
            };
            colEstado = new DataGridViewTextBoxColumn
            {
                Name = "colEstado",
                HeaderText = "Estado",
                FillWeight = 9
            };
            var colPrecio = new DataGridViewTextBoxColumn
            {
                Name = "colPrecio",
                HeaderText = "Precio S/",
                FillWeight = 9
            };

            grid.Columns.AddRange(new DataGridViewColumn[]
            {
                colProducto, colCategoria, colFuncion,
                colContenido, colFecha, colStock,
            colDias, colEstado, colPrecio   // ← añadido al final
            });

            grid.CellFormatting += grid_CellFormatting;
            grid.CellClick -= grid_CellClick;
            grid.CellClick += grid_CellClick;

            pnlGrid.Controls.Add(grid);
            this.Controls.Add(pnlGrid);
        }

        // ─────────────────────────────────────────────────────────
        // CALENDARIO
        // ─────────────────────────────────────────────────────────
        private void AbrirCalendario_Click(object sender, EventArgs e)
        {
            using (var frm = new Form())
            {
                frm.FormBorderStyle = FormBorderStyle.None;
                frm.StartPosition = FormStartPosition.Manual;
                frm.Size = new Size(230, 170);
                frm.BackColor = Color.White;

                var pos = txtFecha.PointToScreen(
                    new Point(0, txtFecha.Height));
                frm.Location = pos;

                var cal = new MonthCalendar
                {
                    Dock = DockStyle.Fill,
                    MinDate = DateTime.Today,
                    MaxSelectionCount = 1
                };

                if (DateTime.TryParseExact(
                    txtFecha.Text, "dd/MM/yyyy",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out DateTime fechaActual))
                    cal.SetDate(fechaActual);
                else
                    cal.SetDate(DateTime.Today);

                cal.DateSelected += (s2, ev) =>
                {
                    txtFecha.Text = ev.Start.ToString("dd/MM/yyyy");
                    CalcularDias();
                    frm.Close();
                };

                frm.Controls.Add(cal);
                frm.Deactivate += (s2, ev) => frm.Close();
                frm.ShowDialog(this);
            }
        }

        private void CalcularDias()
        {
            if (DateTime.TryParseExact(
                txtFecha.Text, "dd/MM/yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out DateTime fecha))
            {
                int dias = (fecha - DateTime.Today).Days;
                txtDias.Text = dias.ToString();

                txtDias.ForeColor = dias < 0
                    ? Color.FromArgb(183, 28, 28)
                    : dias <= 30
                        ? Color.FromArgb(230, 81, 0)
                        : Color.FromArgb(27, 94, 32);

                if (dias < 0)
                    cmboxEstado.SelectedItem = "VENCIDO";
                else if (!string.IsNullOrWhiteSpace(txtStock.Text) &&
                         txtStock.Text == "0")
                    cmboxEstado.SelectedItem = "SIN STOCK";
                else
                    cmboxEstado.SelectedItem = "VIGENTE";
            }
        }

        // ─────────────────────────────────────────────────────────
        // VALIDACIONES
        // ─────────────────────────────────────────────────────────
        private void ConfigurarValidaciones()
        {
            txtProducto.MaxLength = 150;
            txtCategoria.MaxLength = 100;
            txtFuncion.MaxLength = 150;
            txtContenido.MaxLength = 255;
            txtStock.MaxLength = 6;
            txtPrecio.MaxLength = 10;

            txtPrecio.KeyPress += SoloDecimales_KeyPress;
            txtProducto.KeyPress += SoloLetras_KeyPress;
            txtCategoria.KeyPress += SoloLetras_KeyPress;
            txtFuncion.KeyPress += SoloLetras_KeyPress;
            txtContenido.KeyPress += Contenido_KeyPress;
            txtStock.KeyPress += SoloEnteros_KeyPress;
            txtStock.Leave += (s, e) => VerificarStockNegativo();

            txtProducto.TextChanged += (s, e) =>
                VerificarLimite((TextBox)s, 150, "producto");
            txtCategoria.TextChanged += (s, e) =>
                VerificarLimite((TextBox)s, 100, "categoría");
            txtContenido.TextChanged += (s, e) =>
                VerificarLimite((TextBox)s, 255, "contenido");
        }

        private void VerificarStockNegativo()
        {
            if (int.TryParse(txtStock.Text, out int s) && s < 0)
            {
                txtStock.Text = "0";
                MostrarTooltip(txtStock,
                    "⚠ El stock no puede ser negativo.");
            }
        }
        private void SoloDecimales_KeyPress(
    object sender, KeyPressEventArgs e)
        {
            bool ok = char.IsDigit(e.KeyChar)
                   || (e.KeyChar == '.' &&
                       !((TextBox)sender).Text.Contains("."))
                   || e.KeyChar == (char)Keys.Back;
            if (!ok)
            {
                e.Handled = true;
                MostrarTooltip((Control)sender,
                    "⚠ Solo números. Ej: 25.50");
            }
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
                    "⚠ No se permiten números ni símbolos.");
            }
        }

        private void Contenido_KeyPress(
            object sender, KeyPressEventArgs e)
        {
            bool ok = char.IsLetterOrDigit(e.KeyChar)
                   || e.KeyChar == ' ' || e.KeyChar == '.'
                   || e.KeyChar == '%' || e.KeyChar == '-'
                   || e.KeyChar == '/' || e.KeyChar == (char)Keys.Back;
            if (!ok)
            {
                e.Handled = true;
                MostrarTooltip((Control)sender,
                    "⚠ Permitidos: letras, números, . % - /");
            }
        }

        private void SoloEnteros_KeyPress(
            object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) &&
                e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
                MostrarTooltip((Control)sender,
                    "⚠ Solo números enteros.");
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
        // COLOREAR FILAS
        // ─────────────────────────────────────────────────────────
        private void grid_CellFormatting(object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var fila = grid.Rows[e.RowIndex];
            string est = fila.Cells["colEstado"].Value?.ToString();
            int.TryParse(
                fila.Cells["colDias"].Value?.ToString(), out int dias);

            if (est == "VENCIDO" || dias < 0)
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
            else if (est == "SIN STOCK")
            {
                fila.DefaultCellStyle.BackColor =
                    Color.FromArgb(224, 224, 224);
                fila.DefaultCellStyle.ForeColor =
                    Color.FromArgb(97, 97, 97);
            }
            else
            {
                fila.DefaultCellStyle.BackColor =
                    e.RowIndex % 2 == 0
                        ? Color.White
                        : Color.FromArgb(240, 248, 246);
                fila.DefaultCellStyle.ForeColor =
                    Color.FromArgb(33, 33, 33);
            }
        }

        // ─────────────────────────────────────────────────────────
        // CARGAR / BUSCAR
        // ─────────────────────────────────────────────────────────
        private void CargarMedicamentos()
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

        private void MostrarEnGrid(List<Medicamento> lista)
        {
            grid.Rows.Clear();
            int vencidos = 0, porVencer = 0;

            foreach (var m in lista)
            {
                int dias = m.FechaVencimiento.HasValue
                    ? (m.FechaVencimiento.Value - DateTime.Today).Days
                    : 9999;

                string fechaStr = m.FechaVencimiento.HasValue
                    ? m.FechaVencimiento.Value.ToString("dd/MM/yyyy")
                    : "S/F";

                grid.Rows.Add(
                    m.Nombre,
                    m.Categoria,
                    m.Funcion,
                    m.Contenido,
                    fechaStr,
                    m.StockActual,
                    dias == 9999 ? "S/F" : dias.ToString(),
                    m.Estado,
                    m.Precio.ToString("F2"));

                grid.Rows[grid.Rows.Count - 1].Tag = m.IdMedicamento;

                if (dias < 0) vencidos++;
                else if (dias <= 30) porVencer++;
            }

            string contador =
                $"{lista.Count} medicamento{(lista.Count != 1 ? "s" : "")}";
            if (vencidos > 0)
                contador += $"  •  🔴 {vencidos} vencido{(vencidos != 1 ? "s" : "")}";
            if (porVencer > 0)
                contador += $"  •  🟠 {porVencer} por vencer";

            lblContador.Text = lista.Count == 0
                ? "Sin registros" : contador;
            lblContador.ForeColor = vencidos > 0
                ? Color.FromArgb(183, 28, 28)
                : Color.FromArgb(0, 100, 90);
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

            txtProducto.Text =
                fila.Cells["colProducto"].Value?.ToString();
            txtCategoria.Text =
                fila.Cells["colCategoria"].Value?.ToString();
            txtFuncion.Text =
                fila.Cells["colFuncion"].Value?.ToString();
            txtContenido.Text =
                fila.Cells["colContenido"].Value?.ToString();
            txtFecha.Text =
                fila.Cells["colFecha"].Value?.ToString();
            txtStock.Text =
                fila.Cells["colStock"].Value?.ToString();
            txtPrecio.Text = fila.Cells["colPrecio"].Value?.ToString() ?? "0.00";

            string estado =
                fila.Cells["colEstado"].Value?.ToString();
            cmboxEstado.SelectedItem =
                cmboxEstado.Items.Contains(estado)
                    ? estado : "VIGENTE";

            CalcularDias();

            _modoEdicion = true;
            btnModificar.Enabled = true;
            btnEliminar.Enabled = true;
            btnRegistrar.Text = "💾  REGISTRAR NUEVO";
        }

        // ─────────────────────────────────────────────────────────
        // CRUD
        // ─────────────────────────────────────────────────────────
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (_modoEdicion)
            {
                var resp = MessageBox.Show(
                    "Tienes un medicamento seleccionado.\n\n" +
                    "¿Registrar como NUEVO medicamento?\n" +
                    "(Para modificar usa el botón MODIFICAR)",
                    "¿Nuevo o modificar?",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resp != DialogResult.Yes) return;
                _idSeleccionado = 0;
                _modoEdicion = false;
            }

            try
            {
                _bll.Insertar(ObtenerDatos());
                MessageBox.Show(
                    "✅ Medicamento registrado correctamente.",
                    "Éxito", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarMedicamentos();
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
                var m = ObtenerDatos();
                m.IdMedicamento = _idSeleccionado;
                _bll.Actualizar(m);
                MessageBox.Show(
                    "✅ Medicamento actualizado correctamente.",
                    "Éxito", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarMedicamentos();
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
                $"¿Eliminar el medicamento:\n{txtProducto.Text}?\n\n" +
                "Esta acción no se puede deshacer.",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (resp != DialogResult.Yes) return;

            try
            {
                _bll.Eliminar(_idSeleccionado);
                MessageBox.Show(
                    "✅ Medicamento eliminado correctamente.",
                    "Éxito", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarMedicamentos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─────────────────────────────────────────────────────────
        // HELPERS
        // ─────────────────────────────────────────────────────────
        private Medicamento ObtenerDatos()
        {
            DateTime? fechaVenc = null;
            if (!string.IsNullOrWhiteSpace(txtFecha.Text))
            {
                if (DateTime.TryParseExact(
                    txtFecha.Text, "dd/MM/yyyy",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out DateTime fv))
                {
                    if (fv.Date < DateTime.Today)
                        throw new Exception(
                            "La fecha de caducidad no puede ser\n" +
                            "anterior a la fecha actual.");
                    fechaVenc = fv;
                }
            }

            if (!int.TryParse(txtStock.Text, out int stock))
                stock = 0;
            if (stock < 0) stock = 0;

            string estado = "VIGENTE";
            if (fechaVenc.HasValue &&
                (fechaVenc.Value - DateTime.Today).Days < 0)
                estado = "VENCIDO";
            else if (stock == 0)
                estado = "SIN STOCK";

            return new Medicamento
            {
                Nombre = txtProducto.Text.Trim().ToUpper(),
                Categoria = txtCategoria.Text.Trim().ToUpper(),
                Funcion = string.IsNullOrWhiteSpace(txtFuncion.Text)
                                ? null
                                : txtFuncion.Text.Trim().ToUpper(),
                Contenido = string.IsNullOrWhiteSpace(txtContenido.Text)
                                ? null
                                : txtContenido.Text.Trim().ToUpper(),
                Precio = decimal.TryParse(
                txtPrecio.Text.Trim().Replace(",", "."),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out decimal precio) ? precio : 0,
                StockActual = stock,
                StockMinimo = 5,
                FechaVencimiento = fechaVenc,
                Estado = estado
            };
        }

        private void LimpiarFormulario()
        {
            txtProducto.Clear();
            txtCategoria.Clear();
            txtFuncion.Clear();
            txtContenido.Clear();
            txtFecha.Clear();
            txtStock.Clear();
            txtDias.Clear();
            txtDias.ForeColor = Color.FromArgb(33, 33, 33);
            cmboxEstado.SelectedIndex = 0;
            _idSeleccionado = 0;
            _modoEdicion = false;
            btnModificar.Enabled = false;
            btnEliminar.Enabled = false;
            btnRegistrar.Text = "💾  REGISTRAR";
            grid.ClearSelection();
            txtProducto.Focus();
            txtPrecio.Clear();
        }

        private void ModoVista()
        {
            btnModificar.Enabled = false;
            btnEliminar.Enabled = false;
        }

        // ── Helpers de construcción ───────────────────────────────
        private TextBox AgregarCampo(Panel parent, string etiqueta,
            int x, int y, int ancho)
        {
            var lbl = new Label
            {
                Text = etiqueta,
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 120, 110),
                Location = new Point(x, y),
                AutoSize = true
            };
            var txt = new TextBox
            {
                Location = new Point(x, y + 18),
                Size = new Size(ancho, 28),
                Font = new Font("Segoe UI", 9F),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(240, 248, 246)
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

        private Button CrearBotonBorde(string texto, Point loc,
            Size size, Color color)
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
                Color.FromArgb(232, 245, 243);
            return btn;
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

                // Nombre del archivo
                string nombreArchivo = $"Medicamentos_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.xlsx";
                string rutaArchivo = Path.Combine(carpetaReportes, nombreArchivo);

                // Crear Excel
                ExportarMedicamentosExcel(rutaArchivo);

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

        private void ExportarMedicamentosExcel(string rutaArchivo)
        {
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Medicamentos");

                // Encabezados
                worksheet.Cells[1, 1].Value = "Producto";
                worksheet.Cells[1, 2].Value = "Categoría";
                worksheet.Cells[1, 3].Value = "Función";
                worksheet.Cells[1, 4].Value = "Contenido";
                worksheet.Cells[1, 5].Value = "Vencimiento";
                worksheet.Cells[1, 6].Value = "Stock";
                worksheet.Cells[1, 7].Value = "Días Restantes";
                worksheet.Cells[1, 8].Value = "Estado";

                // Estilo encabezado
                var headerStyle = worksheet.Cells[1, 1, 1, 8].Style;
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
                    worksheet.Cells[fila, 8].Value = row.Cells[7].Value;

                    fila++;
                }

                // Ajustar ancho de columnas
                worksheet.Column(1).Width = 20;
                worksheet.Column(2).Width = 15;
                worksheet.Column(3).Width = 20;
                worksheet.Column(4).Width = 20;
                worksheet.Column(5).Width = 15;
                worksheet.Column(6).Width = 10;
                worksheet.Column(7).Width = 15;
                worksheet.Column(8).Width = 15;

                // Guardar archivo
                package.SaveAs(new FileInfo(rutaArchivo));
            }
        }
    }
}