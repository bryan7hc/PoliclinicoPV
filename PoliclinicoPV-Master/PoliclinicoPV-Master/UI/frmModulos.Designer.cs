namespace PoliclinicoPV.UI
{
    partial class frmModulos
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
            // 
            // frmModulos — todos los controles se crean por código
            // en ConstruirUI() dentro de frmModulos.cs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 620);
            this.Name = "frmModulos";
            this.Text = "Policlinico Santa Fortunata";
            this.Load += new System.EventHandler(this.frmModulos_Load);
            this.ResumeLayout(false);
        }
    }
}