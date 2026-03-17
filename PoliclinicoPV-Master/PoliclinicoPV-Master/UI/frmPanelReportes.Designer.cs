namespace PoliclinicoPV.UI
{
    partial class frmPanelReportes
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
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 580);
            this.Name = "frmPanelReportes";
            this.Text = "Panel de Reportes";
            this.Load += new System.EventHandler(
                this.frmPanelReportes_Load);
            this.ResumeLayout(false);
        }
    }
}