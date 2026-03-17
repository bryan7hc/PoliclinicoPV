using System;
using System.Drawing;
using System.Windows.Forms;

namespace PoliclinicoPV.UI
{
    public partial class frmRegistroPago : Form
    {
        private string _numeroComprobante;
        private decimal _totalVenta;
        public decimal MontoPagado { get; private set; }

        private Label lblComprobante;
        private Label lblTotal;
        private Label lblMonto;
        private TextBox txtMonto;
        private Label lblSaldoFinal;
        private Button btnAceptar;
        private Button btnCancelar;

        public frmRegistroPago(string numeroComprobante, decimal totalVenta)
        {
            InitializeComponent();
            _numeroComprobante = numeroComprobante;
            _totalVenta = totalVenta;
            MontoPagado = 0;
        }

        private void InitializeComponent()
        {
            this.Text = "Registrar Pago Pendiente";
            this.Size = new Size(420, 280);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(250, 245, 240);
            this.Font = new Font("Segoe UI", 10F);

            var color = Color.FromArgb(25, 118, 210);

            // ── Panel principal ───────────────────────────────────
            var pnl = new Panel
            {
                BackColor = Color.White,
                Location = new Point(10, 10),
                Size = new Size(400, 240),
                BorderStyle = BorderStyle.FixedSingle
            };

            // ── Título ────────────────────────────────────────────
            var lblTitulo = new Label
            {
                Text = "PAGO DE VENTA PENDIENTE",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = color,
                Location = new Point(15, 15),
                AutoSize = true
            };
            pnl.Controls.Add(lblTitulo);

            // ── Comprobante ───────────────────────────────────────
            var lblCompTit = new Label
            {
                Text = "Comprobante:",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(15, 45),
                AutoSize = true
            };
            pnl.Controls.Add(lblCompTit);

            lblComprobante = new Label
            {
                Text = _numeroComprobante,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = color,
                Location = new Point(15, 65),
                AutoSize = true
            };
            pnl.Controls.Add(lblComprobante);

            // ── Total venta ───────────────────────────────────────
            var lblTotalTit = new Label
            {
                Text = "Total de venta:",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(210, 45),
                AutoSize = true
            };
            pnl.Controls.Add(lblTotalTit);

            lblTotal = new Label
            {
                Text = $"S/ {_totalVenta:F2}",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = color,
                Location = new Point(210, 65),
                AutoSize = true
            };
            pnl.Controls.Add(lblTotal);

            // ── Separador ─────────────────────────────────────────
            var linea1 = new Panel
            {
                Size = new Size(370, 1),
                Location = new Point(15, 95),
                BackColor = Color.FromArgb(200, 200, 200)
            };
            pnl.Controls.Add(linea1);

            // ── Monto a pagar ─────────────────────────────────────
            lblMonto = new Label
            {
                Text = "Monto a pagar:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(15, 110),
                AutoSize = true
            };
            pnl.Controls.Add(lblMonto);

            txtMonto = new TextBox
            {
                Location = new Point(15, 130),
                Size = new Size(350, 28),
                Font = new Font("Segoe UI", 11F),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(255, 248, 240),
                Text = _totalVenta.ToString("F2")
            };
            txtMonto.KeyPress += (s, e) =>
            {
                if (!char.IsDigit(e.KeyChar) &&
                    e.KeyChar != '.' &&
                    e.KeyChar != (char)Keys.Back)
                    e.Handled = true;
            };
            txtMonto.TextChanged += TxtMonto_TextChanged;
            pnl.Controls.Add(txtMonto);

            // ── Saldo final ───────────────────────────────────────
            var lblSaldoTit = new Label
            {
                Text = "Saldo pendiente:",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(15, 160),
                AutoSize = true
            };
            pnl.Controls.Add(lblSaldoTit);

            lblSaldoFinal = new Label
            {
                Text = "S/ 0.00",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(198, 40, 40),
                Location = new Point(150, 160),
                AutoSize = true
            };
            pnl.Controls.Add(lblSaldoFinal);

            // ── Separador ─────────────────────────────────────────
            var linea2 = new Panel
            {
                Size = new Size(370, 1),
                Location = new Point(15, 185),
                BackColor = Color.FromArgb(200, 200, 200)
            };
            pnl.Controls.Add(linea2);

            // ── Botones ───────────────────────────────────────────
            btnAceptar = new Button
            {
                Text = "✅  REGISTRAR PAGO",
                Size = new Size(170, 40),
                Location = new Point(15, 195),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(46, 125, 50),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnAceptar.FlatAppearance.BorderSize = 0;
            btnAceptar.Click += BtnAceptar_Click;
            pnl.Controls.Add(btnAceptar);

            btnCancelar = new Button
            {
                Text = "❌  CANCELAR",
                Size = new Size(170, 40),
                Location = new Point(195, 195),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(198, 40, 40),
                Cursor = Cursors.Hand
            };
            btnCancelar.FlatAppearance.BorderSize = 1;
            btnCancelar.FlatAppearance.BorderColor = Color.FromArgb(198, 40, 40);
            btnCancelar.Click += (s, e) => this.DialogResult = DialogResult.Cancel;
            pnl.Controls.Add(btnCancelar);

            this.Controls.Add(pnl);
        }

        private void TxtMonto_TextChanged(object sender, EventArgs e)
        {
            // ✅ FIX: parsear con punto decimal (InvariantCulture)
            string texto = txtMonto.Text.Trim();
            if (!decimal.TryParse(texto,
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out decimal monto)) return;

            if (monto > _totalVenta) monto = _totalVenta;

            decimal saldo = _totalVenta - monto;

            if (saldo > 0)
            {
                lblSaldoFinal.Text = $"S/ {saldo:F2}";
                lblSaldoFinal.ForeColor = Color.FromArgb(198, 40, 40);
            }
            else
            {
                lblSaldoFinal.Text = "S/ 0.00 (Pagado completo)";
                lblSaldoFinal.ForeColor = Color.FromArgb(46, 125, 50);
            }
        }

        private void BtnAceptar_Click(object sender, EventArgs e)
        {
            // ✅ FIX: misma cultura que TxtMonto_TextChanged
            if (!decimal.TryParse(txtMonto.Text.Trim(),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out decimal monto))
            {
                MessageBox.Show("Ingresa un monto válido.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (monto <= 0)
            {
                MessageBox.Show("El monto debe ser mayor a 0.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (monto > _totalVenta) monto = _totalVenta;

            MontoPagado = monto;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
