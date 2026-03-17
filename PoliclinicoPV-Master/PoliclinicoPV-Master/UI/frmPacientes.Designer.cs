namespace PoliclinicoPV.UI
{
    partial class frmPacientes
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
            this.Name = "frmPacientes";
            this.Text = "Gestión de Pacientes";
            this.Load += new System.EventHandler(this.frmPacientes_Load);
            this.ResumeLayout(false);
        }
    }
}