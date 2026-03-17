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
    public partial class frmMonturas : Form
    {
        private readonly MonturaBLL _bll = new MonturaBLL();
        private int _idSeleccionado = 0;
        private bool _modoEdicion = false;

        // ── Colores del módulo ────────────────────────────────────
        private readonly Color _colorModulo = Color.FromArgb(25, 118, 210);
        private readonly Color _colorClaro = Color.FromArgb(66, 165, 245);

        // ── Controles ─────────────────────────────────────────────
        private Panel pnlCabecera;
        private Panel pnlCard;
        private Panel pnlGrid;
        private Panel pnlBusqueda;

        private TextBox txtCodigo;
        private TextBox txtMarca;
        private TextBox txtDescripcion;
        private TextBox txtStock;
        private TextBox txtPrecio;

        private Button btnRegistrar;
        private Button btnCancelar;
        private Button btnModificar;
        private Button btnEliminar;
        private Button btnRegresar;

        private TextBox txtBuscar;
        private Button btnBuscar;
        private Label lblContador;
        private Label lblStockAlerta;

        private DataGridView grid;
        private DataGridViewTextBoxColumn colCodigo;
        private DataGridViewTextBoxColumn colMarca;
        private DataGridViewTextBoxColumn colDescripcion;
        private DataGridViewTextBoxColumn colStock;
        private DataGridViewTextBoxColumn colPrecio;
        private DataGridViewTextBoxColumn colEstado;

        private ToolTip _tooltip = new ToolTip();
        private Timer _timerTooltip;

        public frmMonturas()
        {
            InitializeComponent();
        }

        // ─────────────────────────────────────────────────────────
        // CARGA
        // ─────────────────────────────────────────────────────────
        private void frmMonturas_Load(object sender, EventArgs e)
        {
            ConfigurarFormulario();
            ConstruirUI();
            ConfigurarValidaciones();
            CargarMonturas();
            ModoVista();
        }

        private void ConfigurarFormulario()
        {
            this.Text = "Gestión de Monturas";
            this.Size = new Size(1000, 580);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 245, 255);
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
                    _colorClaro,
                    LinearGradientMode.Horizontal))
                    e.Graphics.FillRectangle(brush, rect);

                using (var pen = new Pen(
                    Color.FromArgb(100, 200, 255), 3))
                    e.Graphics.DrawLine(pen,
                        0, pnlCabecera.Height - 1,
                        pnlCabecera.Width,
                        pnlCabecera.Height - 1);
            };

            var lblTitulo = new Label
            {
                Text = "👓  GESTIÓN DE MONTURAS",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(15, 12),
                BackColor = Color.Transparent
            };

            var lblSub = new Label
            {
                Text = "Administra el inventario de monturas",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(200, 230, 255),
                AutoSize = true,
                Location = new Point(210, 16),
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
                Size = new Size(317, 540),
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
                using (var brush = new SolidBrush(_colorModulo))
                    e.Graphics.FillRectangle(brush,
                        new Rectangle(0, 0, pnlCard.Width, 4));
            };

            var lblCardTitulo = new Label
            {
                Text = "DATOS DE LA MONTURA",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = _colorModulo,
                Location = new Point(15, 15),
                AutoSize = true
            };
            pnlCard.Controls.Add(lblCardTitulo);

            // Campos
            int yBase = 45;
            int sep = 58;

            txtCodigo = AgregarCampo(pnlCard,
                "CÓDIGO", 15, yBase, 270);
            txtMarca = AgregarCampo(pnlCard,
                "MARCA *", 15, yBase + sep, 270);
            txtDescripcion = AgregarCampo(pnlCard,
                "DESCRIPCIÓN *", 15, yBase + sep * 2, 270);

            // Stock y Precio en la misma fila
            txtStock = AgregarCampo(pnlCard,
                "STOCK *", 15, yBase + sep * 3, 128);
            txtPrecio = AgregarCampo(pnlCard,
                "PRECIO S/ *", 157, yBase + sep * 3, 128);

            // Alerta de stock
            lblStockAlerta = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 7.5F),
                ForeColor = Color.FromArgb(198, 40, 40),
                Location = new Point(15, yBase + sep * 3 + 50),
                Size = new Size(300, 16),
                BackColor = Color.Transparent
            };
            pnlCard.Controls.Add(lblStockAlerta);

            txtStock.Leave += (s, e) => VerificarStock();

            // Separador
            var linea = new Panel
            {
                Size = new Size(300, 1),
                Location = new Point(15, yBase + sep * 4 + 20),
                BackColor = Color.FromArgb(220, 228, 245)
            };
            pnlCard.Controls.Add(linea);

            // Botones
            int yBtn = yBase + sep * 4 + 30;

            btnRegistrar = CrearBoton("💾  REGISTRAR",
                new Point(15, yBtn),
                new Size(300, 38),
                _colorModulo, Color.White);
            btnRegistrar.Click += btnRegistrar_Click;

            int yBtn2 = yBtn + 48;

            btnModificar = CrearBoton("✏  MODIFICAR",
                new Point(15, yBtn2),
                new Size(143, 38),
                Color.FromArgb(230, 81, 0), Color.White);
            btnModificar.Enabled = false;
            btnModificar.Click += btnModificar_Click;

            btnEliminar = CrearBotonBorde("🗑  ELIMINAR",
                new Point(172, yBtn2),
                new Size(143, 38),
                Color.FromArgb(198, 40, 40));
            btnEliminar.Enabled = false;
            btnEliminar.Click += btnEliminar_Click;

            btnCancelar = CrearBotonBorde("✖  CANCELAR",
                new Point(15, yBtn2 + 48),
                new Size(300, 36),
                _colorModulo);
            btnCancelar.Click += (s, e) =>
            {
                LimpiarFormulario();
                CargarMonturas();
            };

            btnRegresar = new Button
            {
                Text = "⬅  REGRESAR",
                Size = new Size(300, 36),
                Location = new Point(15, yBtn2 + 94),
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
                btnRegistrar, btnModificar, btnEliminar,
                btnCancelar, btnRegresar
            });

            this.Controls.Add(pnlCard);
        }

        // ── PANEL GRID (derecha) ──────────────────────────────────
        private void ConstruirPanelGrid()
        {
            pnlGrid = new Panel
            {
                Size = new Size(715, 540),
                Location = new Point(325, 60),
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
                using (var brush = new SolidBrush(_colorModulo))
                    e.Graphics.FillRectangle(brush,
                        new Rectangle(0, 0, pnlGrid.Width, 4));
            };

            // Búsqueda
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
                if (e.KeyCode == Keys.Enter) EjecutarBusqueda();
            };

            btnBuscar = new Button
            {
                Text = "🔍  Buscar",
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
                Size = new Size(80, 28),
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

            // Contador + leyenda de colores
            lblContador = new Label
            {
                Text = "0 registros",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(100, 120, 160),
                Location = new Point(10, 72),
                AutoSize = true
            };

            var lblLeyenda = new Label
            {
                Text = "🔴 Sin stock   🟠 Stock bajo   ⬜ Normal",
                Font = new Font("Segoe UI", 7.5F),
                ForeColor = Color.FromArgb(120, 100, 140),
                Location = new Point(200, 72),
                AutoSize = true
            };

            pnlGrid.Controls.AddRange(
                new Control[] { lblContador, lblLeyenda });

            // Grid
            grid = new DataGridView
            {
                Location = new Point(10, 92),
                Size = new Size(715, 435),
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
                Color.FromArgb(245, 248, 255);
            grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(187, 222, 251);
            grid.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(33, 33, 33);
            grid.RowTemplate.Height = 30;

            // Columnas
            colCodigo = new DataGridViewTextBoxColumn
            {
                Name = "colCodigo",
                HeaderText = "Código",
                FillWeight = 12
            };
            colMarca = new DataGridViewTextBoxColumn
            {
                Name = "colMarca",
                HeaderText = "Marca",
                FillWeight = 18
            };
            colDescripcion = new DataGridViewTextBoxColumn
            {
                Name = "colDescripcion",
                HeaderText = "Descripción",
                FillWeight = 35
            };
            colStock = new DataGridViewTextBoxColumn
            {
                Name = "colStock",
                HeaderText = "Stock",
                FillWeight = 10
            };
            colPrecio = new DataGridViewTextBoxColumn
            {
                Name = "colPrecio",
                HeaderText = "Precio S/",
                FillWeight = 12
            };
            colEstado = new DataGridViewTextBoxColumn
            {
                Name = "colEstado",
                HeaderText = "Estado",
                FillWeight = 13
            };

            grid.Columns.AddRange(new DataGridViewColumn[]
            {
                colCodigo, colMarca, colDescripcion,
                colStock, colPrecio, colEstado
            });

            grid.CellFormatting += grid_CellFormatting;
            grid.CellClick -= grid_CellClick;
            grid.CellClick += grid_CellClick;

            pnlGrid.Controls.Add(grid);
            this.Controls.Add(pnlGrid);
        }

        // ─────────────────────────────────────────────────────────
        // VALIDACIONES
        // ─────────────────────────────────────────────────────────
        private void ConfigurarValidaciones()
        {
            txtCodigo.MaxLength = 50;
            txtMarca.MaxLength = 100;
            txtDescripcion.MaxLength = 255;
            txtStock.MaxLength = 6;
            txtPrecio.MaxLength = 10;

            txtCodigo.KeyPress += Codigo_KeyPress;
            txtMarca.KeyPress += SoloLetras_KeyPress;
            txtDescripcion.KeyPress += Descripcion_KeyPress;
            txtStock.KeyPress += SoloEnteros_KeyPress;
            txtPrecio.KeyPress += SoloDecimales_KeyPress;

            txtMarca.TextChanged += (s, e) =>
                VerificarLimite((TextBox)s, 100, "marca");
            txtDescripcion.TextChanged += (s, e) =>
                VerificarLimite((TextBox)s, 255, "descripción");
        }

        private void VerificarStock()
        {
            if (int.TryParse(txtStock.Text, out int stock))
            {
                if (stock < 0)
                {
                    txtStock.Text = "0";
                    lblStockAlerta.Text =
                        "⚠ El stock no puede ser negativo.";
                }
                else if (stock == 0)
                    lblStockAlerta.Text = "⚠ Stock en 0 — sin disponibilidad.";
                else if (stock <= 2)
                    lblStockAlerta.Text = "⚠ Stock bajo (≤ mínimo).";
                else
                    lblStockAlerta.Text = "";
            }
        }

        private void Codigo_KeyPress(
            object sender, KeyPressEventArgs e)
        {
            bool ok = char.IsLetterOrDigit(e.KeyChar)
                   || e.KeyChar == '-'
                   || e.KeyChar == (char)Keys.Back;
            if (!ok)
            {
                e.Handled = true;
                MostrarTooltip((Control)sender,
                    "⚠ Código: letras, números y guiones.");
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
                    "⚠ Solo se permiten letras.");
            }
        }

        private void Descripcion_KeyPress(
            object sender, KeyPressEventArgs e)
        {
            bool ok = char.IsLetterOrDigit(e.KeyChar)
                   || e.KeyChar == ' ' || e.KeyChar == '-'
                   || e.KeyChar == '/' || e.KeyChar == '('
                   || e.KeyChar == ')' || e.KeyChar == (char)Keys.Back;
            if (!ok)
            {
                e.Handled = true;
                MostrarTooltip((Control)sender,
                    "⚠ Carácter no permitido.");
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
                    "⚠ Solo números. Ej: 150.00");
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

            if (!int.TryParse(
                fila.Cells["colStock"].Value?.ToString(),
                out int stock)) return;

            if (stock == 0)
            {
                fila.DefaultCellStyle.BackColor =
                    Color.FromArgb(255, 205, 210);
                fila.DefaultCellStyle.ForeColor =
                    Color.FromArgb(183, 28, 28);
            }
            else if (stock <= 2)
            {
                fila.DefaultCellStyle.BackColor =
                    Color.FromArgb(255, 224, 178);
                fila.DefaultCellStyle.ForeColor =
                    Color.FromArgb(230, 81, 0);
            }
            else
            {
                fila.DefaultCellStyle.BackColor =
                    e.RowIndex % 2 == 0
                        ? Color.White
                        : Color.FromArgb(248, 245, 255);
                fila.DefaultCellStyle.ForeColor =
                    Color.FromArgb(33, 33, 33);
            }
        }

        // ─────────────────────────────────────────────────────────
        // CARGAR / BUSCAR
        // ─────────────────────────────────────────────────────────
        private void CargarMonturas()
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

        private void MostrarEnGrid(List<Montura> lista)
        {
            grid.Rows.Clear();
            int sinStock = 0, stockBajo = 0;

            foreach (var m in lista)
            {
                grid.Rows.Add(
                    m.Codigo,
                    m.Marca,
                    m.Descripcion,
                    m.StockActual,
                    m.Precio.ToString("F2"),
                    m.Estado);
                grid.Rows[grid.Rows.Count - 1].Tag = m.IdMontura;

                if (m.StockActual == 0) sinStock++;
                else if (m.StockActual <= 2) stockBajo++;
            }

            // Contador con alertas
            string contador =
                $"{lista.Count} montura{(lista.Count != 1 ? "s" : "")}";
            if (sinStock > 0)
                contador += $"  •  🔴 {sinStock} sin stock";
            if (stockBajo > 0)
                contador += $"  •  🟠 {stockBajo} stock bajo";

            lblContador.Text = lista.Count == 0
                ? "Sin registros" : contador;
            lblContador.ForeColor = lista.Count == 0
                ? Color.FromArgb(198, 40, 40)
                : Color.FromArgb(70, 50, 100);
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

            txtCodigo.Text =
                fila.Cells["colCodigo"].Value?.ToString();
            txtMarca.Text =
                fila.Cells["colMarca"].Value?.ToString();
            txtDescripcion.Text =
                fila.Cells["colDescripcion"].Value?.ToString();
            txtStock.Text =
                fila.Cells["colStock"].Value?.ToString();
            txtPrecio.Text =
                fila.Cells["colPrecio"].Value?.ToString();

            _modoEdicion = true;
            btnModificar.Enabled = true;
            btnEliminar.Enabled = true;
            btnRegistrar.Text = "💾  REGISTRAR NUEVO";
            VerificarStock();
        }

        // ─────────────────────────────────────────────────────────
        // CRUD
        // ─────────────────────────────────────────────────────────
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (_modoEdicion)
            {
                var resp = MessageBox.Show(
                    "Tienes una montura seleccionada.\n\n" +
                    "¿Registrar como NUEVA montura?\n" +
                    "(Para modificar usa el botón MODIFICAR)",
                    "¿Nueva o modificar?",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resp != DialogResult.Yes) return;
                _idSeleccionado = 0;
                _modoEdicion = false;
            }

            try
            {
                _bll.Insertar(ObtenerDatos());
                MessageBox.Show("✅ Montura registrada correctamente.",
                    "Éxito", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarMonturas();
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
                m.IdMontura = _idSeleccionado;
                _bll.Actualizar(m);
                MessageBox.Show("✅ Montura actualizada correctamente.",
                    "Éxito", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarMonturas();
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
                $"¿Eliminar la montura:\n" +
                $"{txtMarca.Text} - {txtDescripcion.Text}?\n\n" +
                "Esta acción no se puede deshacer.",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (resp != DialogResult.Yes) return;

            try
            {
                _bll.Eliminar(_idSeleccionado);
                MessageBox.Show("✅ Montura eliminada correctamente.",
                    "Éxito", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarMonturas();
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
        private Montura ObtenerDatos()
        {
            if (!int.TryParse(txtStock.Text.Trim(), out int stock))
                stock = 0;

            if (!decimal.TryParse(
                txtPrecio.Text.Trim().Replace(",", "."),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out decimal precio))
                precio = 0;

            return new Montura
            {
                Codigo = string.IsNullOrWhiteSpace(txtCodigo.Text)
                                  ? null
                                  : txtCodigo.Text.Trim().ToUpper(),
                Marca = txtMarca.Text.Trim().ToUpper(),
                Descripcion = txtDescripcion.Text.Trim().ToUpper(),
                Precio = precio,
                StockActual = stock,
                StockMinimo = 2,
                Estado = stock > 0 ? "ACTIVO" : "INACTIVO"
            };
        }

        private void LimpiarFormulario()
        {
            txtCodigo.Clear();
            txtMarca.Clear();
            txtDescripcion.Clear();
            txtStock.Clear();
            txtPrecio.Clear();
            lblStockAlerta.Text = "";
            _idSeleccionado = 0;
            _modoEdicion = false;
            btnModificar.Enabled = false;
            btnEliminar.Enabled = false;
            btnRegistrar.Text = "💾  REGISTRAR";
            grid.ClearSelection();
            txtCodigo.Focus();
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
                ForeColor = Color.FromArgb(100, 80, 130),
                Location = new Point(x, y),
                AutoSize = true
            };
            var txt = new TextBox
            {
                Location = new Point(x, y + 18),
                Size = new Size(ancho, 28),
                Font = new Font("Segoe UI", 9F),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(248, 245, 255)
            };
            parent.Controls.AddRange(new Control[] { lbl, txt });
            return txt;
        }

        private Button CrearBoton(string texto, Point loc,
            Size size, Color backColor, Color foreColor)
        {
            var btn = new Button
            {
                Text = texto,
                Location = loc,
                Size = size,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = backColor,
                ForeColor = foreColor,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor =
                ControlPaint.Light(backColor, 0.2f);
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
                Color.FromArgb(245, 235, 255);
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
                string nombreArchivo = $"Monturas_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.xlsx";
                string rutaArchivo = Path.Combine(carpetaReportes, nombreArchivo);

                // Crear Excel
                ExportarMonturasExcel(rutaArchivo);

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
        private void ExportarMonturasExcel(string rutaArchivo)
        {
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Monturas");

                // Encabezados
                worksheet.Cells[1, 1].Value = "Código";
                worksheet.Cells[1, 2].Value = "Marca";
                worksheet.Cells[1, 3].Value = "Descripción";
                worksheet.Cells[1, 4].Value = "Stock";
                worksheet.Cells[1, 5].Value = "Precio S/";
                worksheet.Cells[1, 6].Value = "Estado";

                // Estilo encabezado
                var headerStyle = worksheet.Cells[1, 1, 1, 6].Style;
                headerStyle.Fill.PatternType =
                    OfficeOpenXml.Style.ExcelFillStyle.Solid;
                headerStyle.Fill.BackgroundColor.SetColor(
                    Color.FromArgb(25, 118, 210));
                headerStyle.Font.Bold = true;
                headerStyle.Font.Color.SetColor(Color.White);
                headerStyle.HorizontalAlignment =
                    OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                // Llenar datos — ✅ FIX: solo 6 celdas (índices 0-5)
                int fila = 2;
                foreach (DataGridViewRow row in grid.Rows)
                {
                    if (row.IsNewRow) continue;

                    worksheet.Cells[fila, 1].Value = row.Cells[0].Value; // Código
                    worksheet.Cells[fila, 2].Value = row.Cells[1].Value; // Marca
                    worksheet.Cells[fila, 3].Value = row.Cells[2].Value; // Descripción
                    worksheet.Cells[fila, 4].Value = row.Cells[3].Value; // Stock
                    worksheet.Cells[fila, 5].Value = row.Cells[4].Value; // Precio
                    worksheet.Cells[fila, 6].Value = row.Cells[5].Value; // Estado
                    fila++;
                }

                // Ajustar ancho
                worksheet.Column(1).Width = 12;
                worksheet.Column(2).Width = 20;
                worksheet.Column(3).Width = 30;
                worksheet.Column(4).Width = 10;
                worksheet.Column(5).Width = 12;
                worksheet.Column(6).Width = 12;

                package.SaveAs(new FileInfo(rutaArchivo));
            }
        }

    }
}
