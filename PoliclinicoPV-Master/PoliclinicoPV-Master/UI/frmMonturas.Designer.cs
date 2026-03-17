namespace PoliclinicoPV.UI
{
    partial class frmMonturas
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
            this.ClientSize = new System.Drawing.Size(1050, 650);
            this.Name = "frmMonturas";
            this.Text = "Gestión de Monturas";
            this.Load += new System.EventHandler(this.frmMonturas_Load);
            this.ResumeLayout(false);
        }
    }
}