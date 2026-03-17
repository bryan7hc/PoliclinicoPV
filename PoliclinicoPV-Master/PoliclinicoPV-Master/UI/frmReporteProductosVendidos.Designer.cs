namespace PoliclinicoPV.UI
{
    partial class frmReporteProductosVendidos
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(900, 620);
            this.Name = "frmReporteProductosVendidos";
            this.Text = "Productos Más Vendidos";
            this.Load += new System.EventHandler(
                this.frmReporteProductosVendidos_Load);
            this.ResumeLayout(false);
        }
    }
}