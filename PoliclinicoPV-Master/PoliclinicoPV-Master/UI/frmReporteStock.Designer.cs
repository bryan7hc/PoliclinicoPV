namespace PoliclinicoPV.UI
{
    partial class frmReporteStock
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
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Name = "frmReporteStock";
            this.Text = "Reporte Stock Bajo";
            this.Load += new System.EventHandler(
                this.frmReporteStock_Load);
            this.ResumeLayout(false);
        }
    }
}