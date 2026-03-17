using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using PoliclinicoPV.BusinessLogic;
using PoliclinicoPV.DataAccess;
using PoliclinicoPV.Models;
using OfficeOpenXml;

namespace PoliclinicoPV.UI
{
    public partial class frmVentas : Form
    {
        // ── Servicios ─────────────────────────────────────────────
        private readonly VentaBLL _ventaBLL = new VentaBLL();
        private readonly PacienteBLL _pacienteBLL = new PacienteBLL();
        private readonly MonturaBLL _monturaBLL = new MonturaBLL();
        private readonly MedicamentoBLL _medicBLL = new MedicamentoBLL();
        private readonly ConfiguracionDAL _configDAL = new ConfiguracionDAL();
        private readonly TicketService _ticket = new TicketService();

        // ── Estado ────────────────────────────────────────────────
        private Paciente _pacienteActual = null;
        private List<DetalleVenta> _carrito = new List<DetalleVenta>();
        private List<Montura> _monturas = new List<Montura>();
        private List<Medicamento> _medicamentos = new List<Medicamento>();

        // ── BUG FIX: listas para búsqueda en ComboBox ─────────────
        private List<string> _itemsProducto = new List<string>();
        private bool _filtrando = false;  // evita bucle en TextChanged

        // ── Colores del módulo ────────────────────────────────────
        private readonly Color _colorModulo = Color.FromArgb(25, 118, 210);
        private readonly Color _colorClaro = Color.FromArgb(66, 165, 245);

        // ── Controles ─────────────────────────────────────────────
        private Panel pnlCabecera;
        private Panel pnlIzquierda;
        private Panel pnlDerecha;
        private Panel pnlCliente;
        private Panel pnlProducto;
        private Panel pnlCarrito;
        private Panel pnlPago;

        private TextBox txtDni;
        private Label lblNombreCliente;
        private Label lblDireccionCliente;
        private Button btnBuscarCliente;

        private ComboBox cmboxTipo;
        private ComboBox cmboxProducto;
        private TextBox txtCantidad;
        private Label lblStock;
        private Label lblPrecio;
        private Button btnAgregar;

        private ComboBox cmboxMetodoPago;
        private TextBox txtMontoCuenta;
        private Label lblSaldoPendiente;
        private Label lblSubtotal;
        private Label lblIgv;
        private Label lblTotal;

        private Button btnGenerar;
        private Button btnGenerarTicket;
        private Button btnLimpiar;
        private Button btnRegresar;

        private DataGridView gridCarrito;
        private DataGridViewTextBoxColumn colTipo;
        private DataGridViewTextBoxColumn colProductoGrid;
        private DataGridViewTextBoxColumn colCantidad;
        private DataGridViewTextBoxColumn colPrecioUnit;
        private DataGridViewTextBoxColumn colSubtotalGrid;
        private DataGridViewButtonColumn colEliminar;

        private DataGridView gridHistorial;
        private Label lblContadorHistorial;

        // renombro 'grid' → 'gridCarrito' para claridad (mantén
        // compatibilidad: el resto del código usa gridCarrito)
        private DataGridView grid => gridCarrito;

        public frmVentas()
        {
            InitializeComponent();
        }

        // ─────────────────────────────────────────────────────────
        // CARGA
        // ─────────────────────────────────────────────────────────
        private void frmVentas_Load(object sender, EventArgs e)
        {
            ConfigurarFormulario();
            ConstruirUI();
            CargarHistorial();
        }

        private void ConfigurarFormulario()
        {
            this.Text = "Registro de Ventas";
            // ✅ FIX tamaño: reducido para laptop 1366x768
            this.Size = new Size(1000, 660);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(250, 245, 240);
            this.Font = new Font("Segoe UI", 9F);
        }

        // ─────────────────────────────────────────────────────────
        // CONSTRUIR UI
        // ─────────────────────────────────────────────────────────
        private void ConstruirUI()
        {
            ConstruirCabecera();
            ConstruirPanelIzquierda();
            ConstruirPanelDerecha();
        }

        // ── CABECERA ──────────────────────────────────────────────
        private void ConstruirCabecera()
        {
            pnlCabecera = new Panel
            {
                Dock = DockStyle.Top,
                Height = 46,
                BackColor = Color.Transparent
            };

            pnlCabecera.Paint += (s, e) =>
            {
                var rect = new Rectangle(0, 0,
                    pnlCabecera.Width, pnlCabecera.Height);
                using (var brush = new LinearGradientBrush(
                    rect, _colorModulo, _colorClaro,
                    LinearGradientMode.Horizontal))
                    e.Graphics.FillRectangle(brush, rect);

                using (var pen = new Pen(
                    Color.FromArgb(255, 200, 150), 3))
                    e.Graphics.DrawLine(pen,
                        0, pnlCabecera.Height - 1,
                        pnlCabecera.Width, pnlCabecera.Height - 1);
            };

            var lblTitulo = new Label
            {
                Text = "🛒  REGISTRO DE VENTAS",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(14, 11),
                BackColor = Color.Transparent
            };

            var lblFecha = new Label
            {
                Text = DateTime.Now.ToString("dd/MM/yyyy"),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 220, 180),
                AutoSize = true,
                Location = new Point(1020, 14),
                BackColor = Color.Transparent
            };

            pnlCabecera.Controls.AddRange(
                new Control[] { lblTitulo, lblFecha });
            this.Controls.Add(pnlCabecera);
        }

        // ── PANEL IZQUIERDA ───────────────────────────────────────
        private void ConstruirPanelIzquierda()
        {
            // ✅ FIX alto: reducido para que todo quepa en 700px
            pnlIzquierda = new Panel
            {
                Size = new Size(400, 645),
                Location = new Point(6, 52),
                BackColor = Color.Transparent
            };

            // ── CARD CLIENTE ──────────────────────────────────────
            pnlCliente = CrearCard("👤  DATOS DEL CLIENTE",
                new Point(0, 0), new Size(400, 118));

            var lblDniTitulo = new Label
            {
                Text = "DNI / DOCUMENTO",
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(140, 80, 30),
                Location = new Point(14, 18),
                AutoSize = true
            };

            txtDni = new TextBox
            {
                Location = new Point(14, 34),
                Size = new Size(265, 26),
                Font = new Font("Segoe UI", 9.5F),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(255, 248, 240)
            };
            txtDni.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) BuscarPaciente();
            };
            txtDni.KeyPress += (s, e) =>
            {
                if (!char.IsDigit(e.KeyChar) &&
                    e.KeyChar != (char)Keys.Back)
                    e.Handled = true;
            };

            btnBuscarCliente = new Button
            {
                Text = "🔍 Buscar",
                Size = new Size(108, 26),
                Location = new Point(284, 34),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = _colorModulo,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnBuscarCliente.FlatAppearance.BorderSize = 0;
            btnBuscarCliente.FlatAppearance.MouseOverBackColor = _colorClaro;
            btnBuscarCliente.Click += (s, e) => BuscarPaciente();

            lblNombreCliente = new Label
            {
                Text = "Ingresa el DNI del cliente",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
                ForeColor = Color.FromArgb(160, 120, 80),
                Location = new Point(14, 68),
                Size = new Size(375, 18),
                AutoSize = false
            };

            lblDireccionCliente = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(120, 100, 80),
                Location = new Point(14, 88),
                Size = new Size(375, 16),
                AutoSize = false
            };

            pnlCliente.Controls.AddRange(new Control[]
            {
                lblDniTitulo, txtDni, btnBuscarCliente,
                lblNombreCliente, lblDireccionCliente
            });

            // ── CARD PRODUCTO ─────────────────────────────────────
            pnlProducto = CrearCard("💊  SELECCIÓN DE PRODUCTO",
                new Point(0, 124), new Size(400, 188));

            var lblTipo = CrearLabel("TIPO DE PRODUCTO", 14, 18);

            cmboxTipo = new ComboBox
            {
                Location = new Point(14, 34),
                Size = new Size(175, 26),
                Font = new Font("Segoe UI", 9F),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(255, 248, 240),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmboxTipo.Items.AddRange(
                new object[] { "MONTURA", "MEDICAMENTO" });
            cmboxTipo.SelectedIndexChanged +=
                cmboxTipo_SelectedIndexChanged;

            var lblStockTitulo = new Label
            {
                Text = "STOCK:",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(140, 80, 30),
                Location = new Point(210, 18),
                AutoSize = true
            };

            lblStock = new Label
            {
                Text = "—",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 125, 50),
                Location = new Point(260, 15),
                AutoSize = true
            };

            var lblProductoTitulo = CrearLabel("PRODUCTO", 14, 66);

            // ✅ BUG FIX PRINCIPAL: DropDown (no DropDownList) para
            //    permitir escribir y filtrar productos
            cmboxProducto = new ComboBox
            {
                Location = new Point(14, 82),
                Size = new Size(375, 26),
                Font = new Font("Segoe UI", 9F),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(255, 248, 240),
                DropDownStyle = ComboBoxStyle.DropDown,   // ← CLAVE
                AutoCompleteMode = AutoCompleteMode.None, // manejamos manual
                Enabled = false
            };
            // Filtro dinámico al escribir
            cmboxProducto.TextChanged += CmboxProducto_TextChanged;
            cmboxProducto.SelectedIndexChanged +=
                cmboxProducto_SelectedIndexChanged;
            // Al salir del combo, validar selección
            cmboxProducto.Leave += CmboxProducto_Leave;

            var lblPrecioTitulo = CrearLabel("PRECIO UNIT.", 14, 118);

            lblPrecio = new Label
            {
                Text = "S/ 0.00",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = _colorModulo,
                Location = new Point(105, 115),
                AutoSize = true
            };

            var lblCantTitulo = CrearLabel("CANTIDAD", 240, 118);

            txtCantidad = new TextBox
            {
                Location = new Point(310, 115),
                Size = new Size(80, 26),
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(255, 248, 240),
                Text = "1"
            };
            txtCantidad.KeyPress += (s, e) =>
            {
                if (!char.IsDigit(e.KeyChar) &&
                    e.KeyChar != (char)Keys.Back)
                    e.Handled = true;
            };

            btnAgregar = new Button
            {
                Text = "➕  AGREGAR AL CARRITO",
                Size = new Size(380, 36),
                Location = new Point(10, 148),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = _colorModulo,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnAgregar.FlatAppearance.BorderSize = 0;
            btnAgregar.FlatAppearance.MouseOverBackColor = _colorClaro;
            btnAgregar.Click += btnAgregar_Click;

            pnlProducto.Controls.AddRange(new Control[]
            {
                lblTipo, cmboxTipo,
                lblStockTitulo, lblStock,
                lblProductoTitulo, cmboxProducto,
                lblPrecioTitulo, lblPrecio,
                lblCantTitulo, txtCantidad,
                btnAgregar
            });

            // ── CARD CARRITO ──────────────────────────────────────
            pnlCarrito = CrearCard("🛒  CARRITO",
                new Point(0, 318), new Size(400, 165));

            gridCarrito = new DataGridView
            {
                Location = new Point(7, 18),
                Size = new Size(386, 140),
                ReadOnly = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.FromArgb(255, 220, 180),
                Font = new Font("Segoe UI", 8F),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            gridCarrito.ColumnHeadersDefaultCellStyle.BackColor = _colorModulo;
            gridCarrito.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gridCarrito.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 8F, FontStyle.Bold);
            gridCarrito.ColumnHeadersHeight = 28;
            gridCarrito.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            gridCarrito.EnableHeadersVisualStyles = false;
            gridCarrito.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(255, 220, 190);
            gridCarrito.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(33, 33, 33);
            gridCarrito.RowTemplate.Height = 26;

            colTipo = new DataGridViewTextBoxColumn
            { Name = "colTipo", HeaderText = "Tipo", FillWeight = 14, ReadOnly = true };
            colProductoGrid = new DataGridViewTextBoxColumn
            { Name = "colProductoGrid", HeaderText = "Producto", FillWeight = 38, ReadOnly = true };
            colCantidad = new DataGridViewTextBoxColumn
            { Name = "colCantidad", HeaderText = "Cant.", FillWeight = 10 };
            colPrecioUnit = new DataGridViewTextBoxColumn
            { Name = "colPrecioUnit", HeaderText = "P.Unit", FillWeight = 14, ReadOnly = true };
            colSubtotalGrid = new DataGridViewTextBoxColumn
            { Name = "colSubtotalGrid", HeaderText = "Subtotal", FillWeight = 14, ReadOnly = true };
            colEliminar = new DataGridViewButtonColumn
            {
                Name = "colEliminar",
                HeaderText = "",
                Text = "✖",
                UseColumnTextForButtonValue = true,
                FillWeight = 7
            };

            gridCarrito.Columns.AddRange(new DataGridViewColumn[]
            {
                colTipo, colProductoGrid, colCantidad,
                colPrecioUnit, colSubtotalGrid, colEliminar
            });

            gridCarrito.CellClick -= grid_CellClick;
            gridCarrito.CellClick += grid_CellClick;

            pnlCarrito.Controls.Add(gridCarrito);

            // ── CARD PAGO + BOTONES ───────────────────────────────
            pnlPago = CrearCard("💳  RESUMEN DE PAGO",
                new Point(0, 489), new Size(400, 155));

            var lblMetodo = CrearLabel("FORMA DE PAGO", 14, 18);

            cmboxMetodoPago = new ComboBox
            {
                Location = new Point(14, 34),
                Size = new Size(130, 26),
                Font = new Font("Segoe UI", 9F),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(255, 248, 240),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmboxMetodoPago.Items.AddRange(
                new object[] { "CONTADO", "YAPE", "PLIN" });
            cmboxMetodoPago.SelectedIndex = 0;

            // Totales (columna central)
            var lblSubTitulo = new Label
            {
                Text = "Subtotal:",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(120, 80, 40),
                Location = new Point(158, 16),
                AutoSize = true
            };
            lblSubtotal = new Label
            {
                Text = "S/ 0.00",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 80, 80),
                Location = new Point(215, 16),
                AutoSize = true
            };
            var lblIgvTitulo = new Label
            {
                Text = "IGV 18%:",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(120, 80, 40),
                Location = new Point(158, 34),
                AutoSize = true
            };
            lblIgv = new Label
            {
                Text = "S/ 0.00",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 80, 80),
                Location = new Point(215, 34),
                AutoSize = true
            };
            var lblTotalTitulo = new Label
            {
                Text = "TOTAL:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = _colorModulo,
                Location = new Point(285, 18),
                AutoSize = true
            };
            lblTotal = new Label
            {
                Text = "S/ 0.00",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = _colorModulo,
                Location = new Point(338, 15),
                AutoSize = true
            };

            // A cuenta
            var lblCuentaTitulo = new Label
            {
                Text = "A CUENTA:",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(120, 80, 40),
                Location = new Point(14, 64),
                AutoSize = true
            };
            txtMontoCuenta = new TextBox
            {
                Location = new Point(90, 62),
                Size = new Size(100, 22),
                Font = new Font("Segoe UI", 9F),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(255, 248, 240),
                Text = "0.00"
            };
            txtMontoCuenta.KeyPress += (s, e) =>
            {
                if (!char.IsDigit(e.KeyChar) &&
                    e.KeyChar != '.' &&
                    e.KeyChar != (char)Keys.Back)
                    e.Handled = true;
            };
            txtMontoCuenta.TextChanged += TxtMontoCuenta_TextChanged;

            lblSaldoPendiente = new Label
            {
                Text = "Saldo: S/ 0.00",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(198, 40, 40),
                Location = new Point(210, 64),
                AutoSize = true
            };

            var lineaSep = new Panel
            {
                Size = new Size(385, 1),
                Location = new Point(8, 90),
                BackColor = Color.FromArgb(255, 210, 170)
            };

            // ✅ Botones compactos — todos visibles
            btnGenerar = new Button
            {
                Text = "✅ GENERAR",
                Size = new Size(90, 36),
                Location = new Point(8, 97),
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(46, 125, 50),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnGenerar.FlatAppearance.BorderSize = 0;
            btnGenerar.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(76, 175, 80);
            btnGenerar.Click += (s, e) => RegistrarVenta(false);

            btnGenerarTicket = new Button
            {
                Text = "🖨 TICKET",
                Size = new Size(90, 36),
                Location = new Point(103, 97),
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = _colorModulo,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnGenerarTicket.FlatAppearance.BorderSize = 0;
            btnGenerarTicket.FlatAppearance.MouseOverBackColor = _colorClaro;
            btnGenerarTicket.Click += (s, e) => RegistrarVenta(true);

            btnLimpiar = new Button
            {
                Text = "🗑 LIMPIAR",
                Size = new Size(90, 36),
                Location = new Point(198, 97),
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(198, 40, 40),
                Cursor = Cursors.Hand
            };
            btnLimpiar.FlatAppearance.BorderSize = 1;
            btnLimpiar.FlatAppearance.BorderColor =
                Color.FromArgb(198, 40, 40);
            btnLimpiar.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(255, 235, 235);
            btnLimpiar.Click += (s, e) => NuevaVenta();

            var btnAnular = new Button
            {
                Text = "🚫 ANULAR",
                Size = new Size(90, 36),
                Location = new Point(300, 97),
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(100, 80, 60),
                Cursor = Cursors.Hand
            };
            btnAnular.FlatAppearance.BorderSize = 1;
            btnAnular.FlatAppearance.BorderColor =
                Color.FromArgb(150, 120, 80);
            btnAnular.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(255, 243, 230);
            btnAnular.Click += btnAnular_Click;

            pnlPago.Controls.AddRange(new Control[]
            {
                lblMetodo, cmboxMetodoPago,
                lblSubTitulo, lblSubtotal,
                lblIgvTitulo, lblIgv,
                lblTotalTitulo, lblTotal,
                lblCuentaTitulo, txtMontoCuenta,
                lblSaldoPendiente, lineaSep,
                btnGenerar, btnGenerarTicket, btnLimpiar, btnAnular
            });

            pnlIzquierda.Controls.AddRange(new Control[]
            {
                pnlCliente, pnlProducto, pnlCarrito, pnlPago
            });

            this.Controls.Add(pnlIzquierda);
        }

        // ── PANEL DERECHA — historial ─────────────────────────────
        private void ConstruirPanelDerecha()
        {
            // ✅ FIX: aprovecha el espacio sobrante hasta el borde
            pnlDerecha = new Panel
            {
                Size = new Size(678, 645),
                Location = new Point(414, 52),
                BackColor = Color.White
            };

            pnlDerecha.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(255, 210, 170), 1))
                    e.Graphics.DrawRectangle(pen,
                        new Rectangle(0, 0,
                            pnlDerecha.Width - 1, pnlDerecha.Height - 1));
                using (var brush = new SolidBrush(_colorModulo))
                    e.Graphics.FillRectangle(brush,
                        new Rectangle(0, 0, pnlDerecha.Width, 4));
            };

            var lblTitulo = new Label
            {
                Text = "📋  HISTORIAL DE VENTAS — HOY",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = _colorModulo,
                Location = new Point(10, 12),
                AutoSize = true
            };

            lblContadorHistorial = new Label
            {
                Text = "0 ventas",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(150, 100, 60),
                Location = new Point(10, 34),
                AutoSize = true
            };

            var btnExcel = new Button
            {
                Text = "📥  Excel",
                Size = new Size(95, 28),
                Location = new Point(450, 10),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = _colorModulo,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnExcel.FlatAppearance.BorderSize = 0;
            btnExcel.FlatAppearance.MouseOverBackColor = _colorClaro;
            btnExcel.Click += btnExportarExcel_Click;

            btnRegresar = new Button
            {
                Text = "⬅  REGRESAR",
                Size = new Size(120, 28),
                Location = new Point(550, 10),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(100, 80, 60),
                Cursor = Cursors.Hand
            };
            btnRegresar.FlatAppearance.BorderSize = 1;
            btnRegresar.FlatAppearance.BorderColor =
                Color.FromArgb(200, 170, 130);
            btnRegresar.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(255, 243, 235);
            btnRegresar.Click += (s, e) =>
            {
                if (_carrito.Count > 0)
                {
                    var resp = MessageBox.Show(
                        "Tienes productos en el carrito.\n¿Salir sin guardar?",
                        "Confirmar",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);
                    if (resp != DialogResult.Yes) return;
                }
                this.Close();
            };

            gridHistorial = new DataGridView
            {
                Location = new Point(8, 52),
                Size = new Size(662, 585),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.FromArgb(255, 220, 180),
                Font = new Font("Segoe UI", 8.5F),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            gridHistorial.ColumnHeadersDefaultCellStyle.BackColor = _colorModulo;
            gridHistorial.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gridHistorial.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 8.5F, FontStyle.Bold);
            gridHistorial.ColumnHeadersHeight = 34;
            gridHistorial.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            gridHistorial.EnableHeadersVisualStyles = false;
            gridHistorial.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(255, 248, 240);
            gridHistorial.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(255, 220, 180);
            gridHistorial.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(33, 33, 33);
            gridHistorial.RowTemplate.Height = 28;

            gridHistorial.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn
                    { Name = "hComprobante", HeaderText = "Comprobante", FillWeight = 18 },
                new DataGridViewTextBoxColumn
                    { Name = "hCliente",     HeaderText = "Cliente",     FillWeight = 22 },
                new DataGridViewTextBoxColumn
                    { Name = "hProducto",    HeaderText = "Producto",    FillWeight = 22 },
                new DataGridViewTextBoxColumn
                    { Name = "hCantidad",    HeaderText = "Cant.",       FillWeight = 7  },
                new DataGridViewTextBoxColumn
                    { Name = "hPrecio",      HeaderText = "P.Unit",      FillWeight = 10 },
                new DataGridViewTextBoxColumn
                    { Name = "hTotal",       HeaderText = "Total S/",    FillWeight = 10 },
                new DataGridViewTextBoxColumn
                    { Name = "hPago",        HeaderText = "Pago",        FillWeight = 11 },
                new DataGridViewTextBoxColumn
                    { Name = "hEstado",      HeaderText = "Estado",      FillWeight = 12 },
                new DataGridViewTextBoxColumn
                    { Name = "hHora",        HeaderText = "Hora",        FillWeight = 10 }
            });

            pnlDerecha.Controls.AddRange(new Control[]
            {
                lblTitulo, lblContadorHistorial,
                btnExcel, btnRegresar, gridHistorial
            });

            gridHistorial.CellDoubleClick += GridHistorial_CellDoubleClick;
            this.Controls.Add(pnlDerecha);
        }

        // ─────────────────────────────────────────────────────────
        // BUG FIX: FILTRO DINÁMICO EN COMBOBOX PRODUCTO
        // ─────────────────────────────────────────────────────────

        /// <summary>
        /// Al escribir en el ComboBox filtra la lista en tiempo real.
        /// </summary>
        private void CmboxProducto_TextChanged(object sender, EventArgs e)
        {
            if (_filtrando) return;
            if (_itemsProducto.Count == 0) return;

            // Si el texto coincide exactamente con un ítem → es una selección,
            // no escribir del usuario → no filtrar
            string texto = cmboxProducto.Text;
            if (_itemsProducto.Contains(texto)) return;

            _filtrando = true;
            try
            {
                var filtrados = string.IsNullOrEmpty(texto)
                    ? _itemsProducto  // sin texto → mostrar todos
                    : _itemsProducto
                        .Where(i => i.IndexOf(texto,
                            StringComparison.OrdinalIgnoreCase) >= 0)
                        .ToList();

                cmboxProducto.Items.Clear();
                cmboxProducto.Items.AddRange(filtrados.ToArray());

                cmboxProducto.Text = texto;
                cmboxProducto.SelectionStart = texto.Length;

                if (!string.IsNullOrEmpty(texto) &&
                    filtrados.Count > 0 &&
                    !cmboxProducto.DroppedDown)
                    cmboxProducto.DroppedDown = true;
            }
            finally
            {
                _filtrando = false;
            }
        }

        /// <summary>
        /// Al perder el foco, si el texto escrito no coincide exactamente
        /// con ningún ítem, limpia la selección para evitar datos inválidos.
        /// </summary>
        private void CmboxProducto_Leave(object sender, EventArgs e)
        {
            if (_itemsProducto.Count == 0) return;

            string texto = cmboxProducto.Text.Trim();
            bool exacto = _itemsProducto.Any(i =>
                string.Equals(i, texto, StringComparison.OrdinalIgnoreCase));

            if (!exacto && !string.IsNullOrEmpty(texto))
            {
                // Restaurar lista completa y limpiar
                _filtrando = true;
                cmboxProducto.Items.Clear();
                foreach (var item in _itemsProducto)
                    cmboxProducto.Items.Add(item);
                cmboxProducto.Text = "";
                _filtrando = false;

                lblStock.Text = "—";
                lblPrecio.Text = "S/ 0.00";
            }
        }

        // ─────────────────────────────────────────────────────────
        // BUSCAR PACIENTE
        // ─────────────────────────────────────────────────────────
        private void BuscarPaciente()
        {
            string dni = txtDni.Text.Trim();
            if (string.IsNullOrEmpty(dni)) return;

            try
            {
                _pacienteActual = _pacienteBLL.BuscarPorDni(dni);

                if (_pacienteActual == null)
                {
                    var resp = MessageBox.Show(
                        $"No se encontró paciente con DNI {dni}.\n\n" +
                        "¿Deseas registrarlo ahora?",
                        "Paciente no encontrado",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (resp == DialogResult.Yes)
                    {
                        var frm = new frmPacientes();
                        frm.ShowDialog();
                        _pacienteActual = _pacienteBLL.BuscarPorDni(dni);
                    }

                    if (_pacienteActual == null)
                    {
                        lblNombreCliente.Text = "❌ Paciente no encontrado";
                        lblNombreCliente.ForeColor = Color.FromArgb(198, 40, 40);
                        lblDireccionCliente.Text = "";
                        return;
                    }
                }

                lblNombreCliente.Text = $"✅  {_pacienteActual.NombreCompleto}";
                lblNombreCliente.ForeColor = Color.FromArgb(27, 94, 32);
                lblDireccionCliente.Text = _pacienteActual.Direccion ?? "";
                lblDireccionCliente.ForeColor = Color.FromArgb(120, 100, 80);
                pnlCliente.BackColor = Color.FromArgb(232, 245, 233);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─────────────────────────────────────────────────────────
        // CAMBIO TIPO → cargar productos
        // ─────────────────────────────────────────────────────────
        private void cmboxTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            string tipo = cmboxTipo.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(tipo)) return;

            // Desuscribir eventos ANTES de tocar el combo
            cmboxProducto.TextChanged -= CmboxProducto_TextChanged;
            cmboxProducto.SelectedIndexChanged -= cmboxProducto_SelectedIndexChanged;

            cmboxProducto.Items.Clear();
            _itemsProducto.Clear();
            cmboxProducto.Text = "";
            cmboxProducto.Enabled = true;
            lblStock.Text = "—";
            lblPrecio.Text = "S/ 0.00";

            try
            {
                if (tipo == "MONTURA")
                {
                    _monturas = _monturaBLL.ObtenerTodos(true);
                    foreach (var m in _monturas)
                        _itemsProducto.Add($"{m.Marca} - {m.Descripcion}");
                }
                else
                {
                    _medicamentos = _medicBLL.ObtenerTodos(true);
                    foreach (var m in _medicamentos)
                        _itemsProducto.Add(m.Nombre);
                }

                // Cargar TODOS los items de una vez
                cmboxProducto.Items.AddRange(_itemsProducto.ToArray());

                if (cmboxProducto.Items.Count > 0)
                    cmboxProducto.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Re-suscribir eventos DESPUÉS de cargar
                cmboxProducto.TextChanged += CmboxProducto_TextChanged;
                cmboxProducto.SelectedIndexChanged += cmboxProducto_SelectedIndexChanged;
            }
        }

        // ─────────────────────────────────────────────────────────
        // CAMBIO PRODUCTO → mostrar stock y precio
        // ─────────────────────────────────────────────────────────
        private void cmboxProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idx = cmboxProducto.SelectedIndex;
            string tipo = cmboxTipo.SelectedItem?.ToString();
            if (idx < 0 || string.IsNullOrEmpty(tipo)) return;

            // El índice seleccionado corresponde a la lista FILTRADA
            // (los ítems del combo). Necesitamos el índice real en
            // _monturas / _medicamentos buscando por texto.
            string textoSeleccionado = cmboxProducto.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(textoSeleccionado)) return;

            int stock = 0;
            decimal precio = 0;

            if (tipo == "MONTURA")
            {
                var m = _monturas.FirstOrDefault(x =>
                    $"{x.Marca} - {x.Descripcion}" == textoSeleccionado);
                if (m != null) { stock = m.StockActual; precio = m.Precio; }
            }
            else if (tipo == "MEDICAMENTO")
            {
                var m = _medicamentos.FirstOrDefault(x =>
                    x.Nombre == textoSeleccionado);
                if (m != null) { stock = m.StockActual; precio = m.Precio; }
            }

            lblStock.Text = stock.ToString();
            lblStock.ForeColor = stock > 0
                ? Color.FromArgb(27, 94, 32)
                : Color.FromArgb(198, 40, 40);
            lblPrecio.Text = $"S/ {precio:F2}";
        }

        // ─────────────────────────────────────────────────────────
        // AGREGAR AL CARRITO
        // ─────────────────────────────────────────────────────────
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (_pacienteActual == null)
            {
                MessageBox.Show(
                    "Primero ingresa y busca el DNI del cliente.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDni.Focus();
                return;
            }

            if (cmboxProducto.SelectedIndex < 0 ||
                string.IsNullOrEmpty(cmboxProducto.Text))
            {
                MessageBox.Show("Selecciona un producto de la lista.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtCantidad.Text, out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show(
                    "Ingresa una cantidad válida (mayor a 0).",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCantidad.Focus();
                return;
            }

            try
            {
                string tipo = cmboxTipo.SelectedItem.ToString();
                string textoSeleccionado = cmboxProducto.SelectedItem?.ToString();
                DetalleVenta det = null;

                if (tipo == "MONTURA")
                {
                    var m = _monturas.FirstOrDefault(x =>
                        $"{x.Marca} - {x.Descripcion}" == textoSeleccionado);
                    if (m == null) return;

                    if (cantidad > m.StockActual)
                    {
                        MessageBox.Show(
                            $"Stock insuficiente.\nDisponible: {m.StockActual}",
                            "Sin stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    det = new DetalleVenta
                    {
                        TipoItem = "MONTURA",
                        IdItem = m.IdMontura,
                        Descripcion = $"{m.Marca} - {m.Descripcion}",
                        Cantidad = cantidad,
                        UnidadMedida = "UNIDAD",
                        PrecioUnitario = m.Precio,
                        DescuentoLinea = 0,
                        Subtotal = m.Precio * cantidad
                    };
                }
                else
                {
                    var m = _medicamentos.FirstOrDefault(x =>
                        x.Nombre == textoSeleccionado);
                    if (m == null) return;

                    if (cantidad > m.StockActual)
                    {
                        MessageBox.Show(
                            $"Stock insuficiente.\nDisponible: {m.StockActual}",
                            "Sin stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    det = new DetalleVenta
                    {
                        TipoItem = "MEDICAMENTO",
                        IdItem = m.IdMedicamento,
                        Descripcion = m.Nombre,
                        Cantidad = cantidad,
                        UnidadMedida = "UNIDAD",
                        PrecioUnitario = m.Precio,
                        DescuentoLinea = 0,
                        Subtotal = m.Precio * cantidad
                    };
                }

                if (det == null) return;

                _carrito.Add(det);
                gridCarrito.Rows.Add(
                    det.TipoItem, det.Descripcion, det.Cantidad,
                    $"S/ {det.PrecioUnitario:F2}",
                    $"S/ {det.Subtotal:F2}", "✖");
                gridCarrito.Rows[gridCarrito.Rows.Count - 1].Tag =
                    _carrito.Count - 1;

                ActualizarTotales();
                LimpiarCamposProducto();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─────────────────────────────────────────────────────────
        // CLICK EN GRID CARRITO
        // ─────────────────────────────────────────────────────────
        private void grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (e.ColumnIndex == gridCarrito.Columns["colEliminar"].Index)
            {
                int idx = Convert.ToInt32(gridCarrito.Rows[e.RowIndex].Tag);
                _carrito.RemoveAt(idx);
                gridCarrito.Rows.RemoveAt(e.RowIndex);
                for (int i = 0; i < gridCarrito.Rows.Count; i++)
                    gridCarrito.Rows[i].Tag = i;
                ActualizarTotales();
            }
        }

        // ─────────────────────────────────────────────────────────
        // ACTUALIZAR TOTALES
        // ─────────────────────────────────────────────────────────
        private void ActualizarTotales()
        {
            decimal total = _carrito.Sum(d => d.Subtotal);
            decimal imponible = Math.Round(total / 1.18m, 2);
            decimal igv = Math.Round(total - imponible, 2);

            lblSubtotal.Text = $"S/ {imponible:F2}";
            lblIgv.Text = $"S/ {igv:F2}";
            lblTotal.Text = $"S/ {total:F2}";

            TxtMontoCuenta_TextChanged(null, null);
        }

        // ─────────────────────────────────────────────────────────
        // SALDO PENDIENTE
        // ─────────────────────────────────────────────────────────
        private void TxtMontoCuenta_TextChanged(object sender, EventArgs e)
        {
            // ✅ FIX: usar cultura actual (coma decimal en Perú)
            string totalText = lblTotal.Text
                .Replace("S/ ", "")
                .Replace("S/", "")
                .Trim();

            if (!decimal.TryParse(totalText,
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.CurrentCulture,
                out decimal total))
            {
                // Fallback: intentar con InvariantCulture
                if (!decimal.TryParse(totalText.Replace(",", "."),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out total)) total = 0;
            }

            string cuentaText = txtMontoCuenta.Text.Trim();
            decimal cuenta = 0;
            if (!string.IsNullOrEmpty(cuentaText))
            {
                if (!decimal.TryParse(cuentaText,
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.CurrentCulture,
                    out cuenta))
                {
                    decimal.TryParse(cuentaText.Replace(",", "."),
                        System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture,
                        out cuenta);
                }
            }

            if (cuenta > total) cuenta = total;
            decimal saldo = total - cuenta;

            if (saldo > 0)
            {
                lblSaldoPendiente.Text = $"Saldo: S/ {saldo:F2}";
                lblSaldoPendiente.ForeColor = Color.FromArgb(198, 40, 40);
            }
            else
            {
                lblSaldoPendiente.Text = "Pagado: Completo ✅";
                lblSaldoPendiente.ForeColor = Color.FromArgb(46, 125, 50);
            }
        }

        // ─────────────────────────────────────────────────────────
        // REGISTRAR VENTA
        // ─────────────────────────────────────────────────────────
        private void RegistrarVenta(bool imprimirTicket)
        {
            if (_pacienteActual == null)
            {
                MessageBox.Show("Ingresa el DNI del cliente primero.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_carrito.Count == 0)
            {
                MessageBox.Show("Agrega al menos un producto al carrito.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var config = _configDAL.Obtener();

                decimal montoCuenta = 0;
                if (decimal.TryParse(txtMontoCuenta.Text,
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out decimal cuenta))
                    montoCuenta = cuenta;

                var venta = new Venta
                {
                    Serie = config?.SerieBoleta ?? "B001",
                    IdPaciente = _pacienteActual.IdPaciente,
                    IdUsuario = frmLogin.UsuarioActual.IdUsuario,
                    Fecha = DateTime.Now,
                    FormaPago = cmboxMetodoPago.SelectedItem?.ToString() ?? "CONTADO",
                    Descuento = 0,
                    Cuenta = montoCuenta,
                    Detalles = new List<DetalleVenta>(_carrito)
                };

                int idVenta = _ventaBLL.RegistrarVenta(venta);
                venta.IdVenta = idVenta;
                venta.NombrePaciente = _pacienteActual.NombreCompleto;
                venta.NombreUsuario = frmLogin.UsuarioActual.Nombre;

                if (imprimirTicket)
                {
                    try
                    {
                        _ticket.TipoImpresora = "WIFI";
                        _ticket.IpImpresora = "192.168.1.123";
                        _ticket.PuertoImpresora = 9100;
                        _ticket.ImprimirTicket(venta, config);
                    }
                    catch (Exception exT)
                    {
                        MessageBox.Show(
                            $"Venta registrada, pero error al imprimir:\n{exT.Message}",
                            "Aviso impresión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }

                MessageBox.Show(
                    $"✅ Venta registrada exitosamente.\n" +
                    $"Comprobante: {venta.NumeroComprobante}\n" +
                    $"Total: S/ {venta.ImporteTotal:F2}",
                    "Venta exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarHistorial();
                NuevaVenta();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─────────────────────────────────────────────────────────
        // CARGAR HISTORIAL DEL DÍA
        // ─────────────────────────────────────────────────────────
        private void CargarHistorial()
        {
            try
            {
                var ventaDAL = new VentaDAL();

                // ✅ FIX: pasar inicio y fin del día completo explícitamente
                DateTime inicio = DateTime.Today;                          // 00:00:00
                DateTime fin = DateTime.Today.AddDays(1).AddTicks(-1); // 23:59:59.999

                var ventas = ventaDAL.ObtenerPorFecha(inicio, fin);

                gridHistorial.Rows.Clear();

                if (ventas == null || ventas.Count == 0)
                {
                    lblContadorHistorial.Text = "0 ventas hoy";
                    lblContadorHistorial.ForeColor = Color.FromArgb(150, 100, 60);
                    return;
                }

                foreach (var v in ventas)
                {
                    string producto = (v.Detalles != null && v.Detalles.Count > 0)
                        ? v.Detalles[0].Descripcion : "—";
                    int cantidad = (v.Detalles != null && v.Detalles.Count > 0)
                        ? v.Detalles[0].Cantidad : 0;
                    decimal precio = (v.Detalles != null && v.Detalles.Count > 0)
                        ? v.Detalles[0].PrecioUnitario : 0;

                    gridHistorial.Rows.Add(
                        v.NumeroComprobante,
                        v.NombrePaciente,
                        producto,
                        cantidad,
                        $"S/ {precio:F2}",
                        $"S/ {v.ImporteTotal:F2}",
                        v.FormaPago,
                        v.Estado,
                        v.Fecha.ToString("HH:mm"));

                    int lastRow = gridHistorial.Rows.Count - 1;
                    var row = gridHistorial.Rows[lastRow];

                    switch (v.Estado?.ToUpper())
                    {
                        case "PENDIENTE":
                            row.DefaultCellStyle.BackColor =
                                Color.FromArgb(255, 240, 245);
                            row.Cells["hEstado"].Style.ForeColor =
                                Color.FromArgb(198, 40, 40);
                            break;
                        case "COMPLETADO":
                            row.DefaultCellStyle.BackColor =
                                Color.FromArgb(240, 255, 240);
                            row.Cells["hEstado"].Style.ForeColor =
                                Color.FromArgb(46, 125, 50);
                            break;
                        case "EMITIDA":
                        case "EMITIDO":
                            row.DefaultCellStyle.BackColor =
                                Color.FromArgb(240, 248, 255);
                            row.Cells["hEstado"].Style.ForeColor =
                                Color.FromArgb(25, 118, 210);
                            break;
                        case "ANULADA":
                        case "ANULADO":
                            row.DefaultCellStyle.BackColor =
                                Color.FromArgb(245, 245, 245);
                            row.Cells["hEstado"].Style.ForeColor =
                                Color.FromArgb(150, 150, 150);
                            break;
                    }
                }

                lblContadorHistorial.Text =
                    $"{ventas.Count} venta{(ventas.Count != 1 ? "s" : "")} hoy";
                lblContadorHistorial.ForeColor = Color.FromArgb(46, 125, 50);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar historial: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─────────────────────────────────────────────────────────
        // EDITAR PAGO DE VENTA PENDIENTE
        // ─────────────────────────────────────────────────────────
        private void GridHistorial_CellDoubleClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = gridHistorial.Rows[e.RowIndex];
            string estado = row.Cells["hEstado"].Value?.ToString() ?? "";
            string comprobante = row.Cells["hComprobante"].Value?.ToString() ?? "";
            string totalText = row.Cells["hTotal"].Value?.ToString() ?? "S/ 0.00";

            if (estado != "PENDIENTE")
            {
                MessageBox.Show(
                    $"Esta venta está {estado}.\nSolo se pueden editar ventas PENDIENTES.",
                    "No se puede editar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            decimal total = 0;
            if (decimal.TryParse(totalText.Replace("S/ ", ""),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out decimal t)) total = t;

            var frm = new frmRegistroPago(comprobante, total);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                ActualizarPagoVenta(comprobante, frm.MontoPagado);
                CargarHistorial();
            }
        }

        // ─────────────────────────────────────────────────────────
        // ACTUALIZAR PAGO DE VENTA
        // ─────────────────────────────────────────────────────────
        private void ActualizarPagoVenta(
            string numeroComprobante, decimal montoPagado)
        {
            try
            {
                string[] partes = numeroComprobante.Split('-');
                if (partes.Length != 2)
                {
                    MessageBox.Show("Formato de comprobante inválido.");
                    return;
                }

                string serie = partes[0];
                int correlativo = int.Parse(partes[1]);

                var ventaDAL = new VentaDAL();
                var ventas = ventaDAL.ObtenerPorFecha(
                    DateTime.Today.AddMonths(-1),
                    DateTime.Today.AddDays(1));

                var venta = ventas.FirstOrDefault(v =>
                    v.Serie == serie && v.Correlativo == correlativo);

                if (venta == null)
                {
                    MessageBox.Show("No se encontró la venta.");
                    return;
                }

                bool resultado = ventaDAL.ActualizarPago(
                    venta.IdVenta, montoPagado);

                if (resultado)
                    MessageBox.Show(
                        $"✅ Pago actualizado exitosamente.\n" +
                        $"Comprobante: {numeroComprobante}\n" +
                        $"Monto pagado: S/ {montoPagado:F2}",
                        "Pago registrado", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                else
                    MessageBox.Show("Error al actualizar el pago.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        // ─────────────────────────────────────────────────────────
        // HELPERS
        // ─────────────────────────────────────────────────────────
        private void NuevaVenta()
        {
            _pacienteActual = null;
            _carrito.Clear();

            txtDni.Clear();
            txtCantidad.Text = "1";
            lblNombreCliente.Text = "Ingresa el DNI del cliente";
            lblNombreCliente.ForeColor = Color.FromArgb(160, 120, 80);
            lblDireccionCliente.Text = "";
            pnlCliente.BackColor = Color.White;

            cmboxTipo.SelectedIndex = -1;

            _filtrando = true;
            cmboxProducto.Items.Clear();
            _filtrando = false;
            _itemsProducto.Clear();
            cmboxProducto.Text = "";
            cmboxProducto.Enabled = false;

            cmboxMetodoPago.SelectedIndex = 0;
            lblStock.Text = "—";
            lblPrecio.Text = "S/ 0.00";
            lblSubtotal.Text = "S/ 0.00";
            lblIgv.Text = "S/ 0.00";
            lblTotal.Text = "S/ 0.00";
            txtMontoCuenta.Text = "0.00";
            lblSaldoPendiente.Text = "Saldo: S/ 0.00";

            gridCarrito.Rows.Clear();
            txtDni.Focus();
        }

        private void LimpiarCamposProducto()
        {
            cmboxTipo.SelectedIndex = -1;

            _filtrando = true;
            cmboxProducto.Items.Clear();
            _filtrando = false;
            _itemsProducto.Clear();
            cmboxProducto.Text = "";
            cmboxProducto.Enabled = false;

            lblStock.Text = "—";
            lblPrecio.Text = "S/ 0.00";
            txtCantidad.Text = "1";
        }

        // ── Helpers de construcción ───────────────────────────────
        private Panel CrearCard(string titulo, Point loc, Size size)
        {
            var pnl = new Panel
            {
                Size = size,
                Location = loc,
                BackColor = Color.White
            };

            pnl.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(255, 210, 170), 1))
                    e.Graphics.DrawRectangle(pen,
                        new Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1));
                using (var brush = new SolidBrush(_colorModulo))
                    e.Graphics.FillRectangle(brush,
                        new Rectangle(0, 0, pnl.Width, 4));
                using (var font = new Font("Segoe UI", 7.5F, FontStyle.Bold))
                using (var brush2 = new SolidBrush(Color.FromArgb(140, 80, 30)))
                    e.Graphics.DrawString(titulo, font, brush2, new PointF(8, 7));
            };

            return pnl;
        }

        private Label CrearLabel(string texto, int x, int y)
        {
            return new Label
            {
                Text = texto,
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(140, 80, 30),
                Location = new Point(x, y),
                AutoSize = true
            };
        }

        // ─────────────────────────────────────────────────────────
        // ANULAR VENTA
        // ─────────────────────────────────────────────────────────
        private void btnAnular_Click(object sender, EventArgs e)
        {
            try
            {
                var dal = new ReporteDAL();
                var ventas = dal.ObtenerVentasPorFecha(
                    DateTime.Today, DateTime.Today);

                if (ventas.Count == 0)
                {
                    MessageBox.Show(
                        "No hay ventas registradas hoy para anular.",
                        "Sin ventas", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                var frm = new Form
                {
                    Text = "Seleccionar venta a anular",
                    Size = new Size(600, 400),
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox = false,
                    StartPosition = FormStartPosition.CenterParent,
                    BackColor = Color.White,
                    Font = new Font("Segoe UI", 9F)
                };

                var lblTitulo = new Label
                {
                    Text = "Selecciona la venta que deseas anular:",
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(198, 40, 40),
                    Location = new Point(10, 10),
                    AutoSize = true
                };

                var gridAnular = new DataGridView
                {
                    Location = new Point(10, 35),
                    Size = new Size(565, 270),
                    ReadOnly = true,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    MultiSelect = false,
                    AllowUserToAddRows = false,
                    RowHeadersVisible = false,
                    BackgroundColor = Color.White,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                };

                gridAnular.ColumnHeadersDefaultCellStyle.BackColor =
                    Color.FromArgb(198, 40, 40);
                gridAnular.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                gridAnular.ColumnHeadersDefaultCellStyle.Font =
                    new Font("Segoe UI", 8.5F, FontStyle.Bold);
                gridAnular.EnableHeadersVisualStyles = false;
                gridAnular.ColumnHeadersHeight = 32;

                gridAnular.Columns.AddRange(new DataGridViewColumn[]
                {
                    new DataGridViewTextBoxColumn
                        { HeaderText = "Comprobante", FillWeight = 22 },
                    new DataGridViewTextBoxColumn
                        { HeaderText = "Cliente",     FillWeight = 28 },
                    new DataGridViewTextBoxColumn
                        { HeaderText = "Producto",    FillWeight = 28 },
                    new DataGridViewTextBoxColumn
                        { HeaderText = "Total S/",    FillWeight = 12 },
                    new DataGridViewTextBoxColumn
                        { HeaderText = "Hora",        FillWeight = 10 }
                });

                var comprobantesVistos =
                    new System.Collections.Generic.HashSet<string>();
                foreach (var v in ventas)
                {
                    if (comprobantesVistos.Contains(v.NumeroComprobante))
                        continue;
                    comprobantesVistos.Add(v.NumeroComprobante);
                    gridAnular.Rows.Add(
                        v.NumeroComprobante, v.Cliente, v.Producto,
                        $"S/ {v.ImporteTotal:F2}",
                        v.Fecha.ToString("HH:mm"));
                    gridAnular.Rows[gridAnular.Rows.Count - 1].Tag =
                        v.NumeroComprobante;
                }

                var btnConfirmar = new Button
                {
                    Text = "🚫  CONFIRMAR ANULACIÓN",
                    Size = new Size(200, 36),
                    Location = new Point(10, 318),
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(198, 40, 40),
                    ForeColor = Color.White,
                    Cursor = Cursors.Hand
                };
                btnConfirmar.FlatAppearance.BorderSize = 0;

                var btnCerrar = new Button
                {
                    Text = "Cancelar",
                    Size = new Size(100, 36),
                    Location = new Point(220, 318),
                    Font = new Font("Segoe UI", 9F),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.White,
                    ForeColor = Color.FromArgb(80, 80, 80),
                    Cursor = Cursors.Hand
                };
                btnCerrar.FlatAppearance.BorderSize = 1;
                btnCerrar.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
                btnCerrar.Click += (s2, e2) => frm.Close();

                btnConfirmar.Click += (s2, e2) =>
                {
                    if (gridAnular.SelectedRows.Count == 0)
                    {
                        MessageBox.Show("Selecciona una venta de la lista.",
                            "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string comprobante =
                        gridAnular.SelectedRows[0].Cells[0].Value?.ToString();
                    string cliente =
                        gridAnular.SelectedRows[0].Cells[1].Value?.ToString();

                    var confirm = MessageBox.Show(
                        $"¿Anular la venta:\nComprobante: {comprobante}\n" +
                        $"Cliente: {cliente}\n\n⚠ Esta acción no se puede deshacer.",
                        "Confirmar anulación",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (confirm != DialogResult.Yes) return;

                    try
                    {
                        AnularVentaPorComprobante(comprobante);
                        MessageBox.Show(
                            $"✅ Venta {comprobante} anulada correctamente.",
                            "Anulación exitosa", MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                        frm.Close();
                        CargarHistorial();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                frm.Controls.AddRange(new Control[]
                    { lblTitulo, gridAnular, btnConfirmar, btnCerrar });
                frm.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AnularVentaPorComprobante(string comprobante)
        {
            var partes = comprobante.Split('-');
            if (partes.Length != 2)
                throw new Exception("Formato de comprobante inválido.");

            string serie = partes[0];
            int correlativo = Convert.ToInt32(partes[1]);

            using (var conn = DataAccess.Conexion.ObtenerConexion())
            using (var cmd = new MySql.Data.MySqlClient.MySqlCommand(
                @"UPDATE ventas SET estado = 'ANULADA'
          WHERE serie = @serie
            AND correlativo = @correlativo
            AND estado <> 'ANULADA'", conn))  // ← era: estado = 'EMITIDA'
            {
                cmd.Parameters.AddWithValue("@serie", serie);
                cmd.Parameters.AddWithValue("@correlativo", correlativo);
                int afectadas = cmd.ExecuteNonQuery();
                if (afectadas == 0)
                    throw new Exception(
                        "No se pudo anular la venta.\n" +
                        "Es posible que ya esté anulada.");
            }
        }

        // ─────────────────────────────────────────────────────────
        // EXPORTAR EXCEL
        // ─────────────────────────────────────────────────────────
        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            try
            {
                string rutaDocumentos = Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.MyDocuments),
                    "PoliclinicoPV", "Reportes");

                if (!Directory.Exists(rutaDocumentos))
                    Directory.CreateDirectory(rutaDocumentos);

                string nombreArchivo =
                    $"Ventas_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.xlsx";
                string rutaCompleta =
                    Path.Combine(rutaDocumentos, nombreArchivo);

                ExportarVentasExcel(rutaCompleta);

                MessageBox.Show(
                    $"✅ Archivo generado correctamente:\n{rutaCompleta}",
                    "Exportación exitosa", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                System.Diagnostics.Process.Start(
                    "explorer.exe", "/select," + rutaCompleta);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al exportar: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportarVentasExcel(string rutaArchivo)
        {
            using (var package = new ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add("Ventas");

                string[] encabezados = new string[]
                {
                    "Comprobante", "Cliente", "Producto",
                    "Cantidad", "Precio Unitario", "Total",
                    "Forma de Pago", "Estado", "Hora"
                };

                for (int i = 0; i < encabezados.Length; i++)
                {
                    var cell = ws.Cells[1, i + 1];
                    cell.Value = encabezados[i];
                    cell.Style.Font.Bold = true;
                    cell.Style.Font.Color.SetColor(
                        System.Drawing.Color.White);
                    cell.Style.Fill.PatternType =
                        OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    cell.Style.Fill.BackgroundColor.SetColor(
                        System.Drawing.Color.FromArgb(25, 118, 210));
                    cell.Style.HorizontalAlignment =
                        OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                }

                int fila = 2;
                foreach (DataGridViewRow row in gridHistorial.Rows)
                {
                    for (int col = 0; col < row.Cells.Count; col++)
                        ws.Cells[fila, col + 1].Value = row.Cells[col].Value;
                    fila++;
                }

                for (int i = 1; i <= encabezados.Length; i++)
                    ws.Column(i).AutoFit();

                package.SaveAs(new System.IO.FileInfo(rutaArchivo));
            }
        }
    }
}