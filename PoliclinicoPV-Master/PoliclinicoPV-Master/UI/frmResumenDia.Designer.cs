namespace PoliclinicoPV.UI
{
    partial class frmResumenDia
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
            this.ClientSize = new System.Drawing.Size(900, 680);
            this.Name = "frmResumenDia";
            this.Text = "Resumen del Día";
            this.Load += new System.EventHandler(
                this.frmResumenDia_Load);
            this.ResumeLayout(false);
        }
    }
}