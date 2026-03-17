namespace PoliclinicoPV.UI
{
    partial class frmReporteMedicamentosVencer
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
            this.ClientSize = new System.Drawing.Size(1000, 620);
            this.Name = "frmReporteMedicamentosVencer";
            this.Text = "Medicamentos por Vencer";
            this.Load += new System.EventHandler(
                this.frmReporteMedicamentosVencer_Load);
            this.ResumeLayout(false);
        }
    }
}