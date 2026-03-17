using System;
using System.Windows.Forms;
using PoliclinicoPV.UI;

namespace PoliclinicoPV
{
    internal class Form1 : Form
    {
        private Button btnIniciarPrograma;

        private void InitializeComponent()
        {
            this.btnIniciarPrograma = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnIniciarPrograma
            // 
            this.btnIniciarPrograma.Location = new System.Drawing.Point(213, 115);
            this.btnIniciarPrograma.Name = "btnIniciarPrograma";
            this.btnIniciarPrograma.Size = new System.Drawing.Size(153, 106);
            this.btnIniciarPrograma.TabIndex = 0;
            this.btnIniciarPrograma.Text = "INICIAR";
            this.btnIniciarPrograma.UseVisualStyleBackColor = true;
            this.btnIniciarPrograma.Click += new System.EventHandler(this.btnIniciarPrograma_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(586, 365);
            this.Controls.Add(this.btnIniciarPrograma);
            this.Name = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnIniciarPrograma_Click(object sender, EventArgs e)
        {
            // Abrir el formulario frmLogin como modal
            frmLogin loginForm = new frmLogin();
            this.Hide(); // Ocultar el formulario actual
            loginForm.ShowDialog();

            // Cerrar el formulario actual después de cerrar frmLogin
            this.Close();
        }
    }
}