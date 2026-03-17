using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PoliclinicoPV.UI.Estilos
{
    /// <summary>
    /// Clase base para todos los formularios del sistema.
    /// Aplica tamaño fijo y configuración común.
    /// </summary>
    public partial class FormBase : Form
    {
        protected Color ColorModulo = TemaClinica.AzulMedio;

        public FormBase()
        {
            // ── Tamaño fijo — no se puede redimensionar ───────────
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            // ── Fondo ─────────────────────────────────────────────
            this.BackColor = TemaClinica.FondoPrincipal;
            this.Font = TemaClinica.FuenteNormal;
        }

        /// <summary>
        /// Aplica el tema completo al formulario.
        /// Llama a este método en el Load de cada Form.
        /// </summary>
        protected void AplicarTema(
            string titulo, string subtitulo, Color colorModulo)
        {
            ColorModulo = colorModulo;

            // Cabecera
            var cabecera = TemaClinica.CrearCabecera(
                this, titulo, subtitulo, colorModulo);
            this.Controls.Add(cabecera);
            cabecera.BringToFront();

            // Estilo de todos los controles hijos
            AplicarEstiloControles(this.Controls, colorModulo);
        }

        private void AplicarEstiloControles(
            Control.ControlCollection controls, Color colorModulo)
        {
            foreach (Control ctrl in controls)
            {
                switch (ctrl)
                {
                    case Button btn:
                        AplicarEstiloBoton(btn, colorModulo);
                        break;

                    case TextBox txt:
                        TemaClinica.EstilarTextBox(txt);
                        break;

                    case ComboBox cmb:
                        cmb.Font = TemaClinica.FuenteNormal;
                        cmb.FlatStyle = FlatStyle.Flat;
                        cmb.BackColor = Color.White;
                        break;

                    case Label lbl:
                        lbl.Font = TemaClinica.FuenteLabel;
                        lbl.ForeColor = TemaClinica.TextoOscuro;
                        break;

                    case DataGridView grid:
                        TemaClinica.EstilarGrid(grid, colorModulo);
                        break;

                    case Panel pnl:
                        // Recursivo para controles dentro de panels
                        AplicarEstiloControles(pnl.Controls, colorModulo);
                        break;

                    case GroupBox grp:
                        grp.Font = TemaClinica.FuenteSubtitulo;
                        grp.ForeColor = colorModulo;
                        AplicarEstiloControles(grp.Controls, colorModulo);
                        break;
                }
            }
        }

        private void AplicarEstiloBoton(Button btn, Color colorModulo)
        {
            string texto = btn.Text.ToUpper();

            if (texto.Contains("GUARDAR") ||
                texto.Contains("REGISTRAR") ||
                texto.Contains("GENERAR") ||
                texto.Contains("BUSCAR") ||
                texto.Contains("AGREGAR"))
            {
                TemaClinica.EstilarBotonPrimario(btn, colorModulo);
            }
            else if (texto.Contains("ELIMINAR") ||
                     texto.Contains("ANULAR"))
            {
                TemaClinica.EstilarBotonPeligro(btn);
            }
            else if (texto.Contains("REGRESAR") ||
                     texto.Contains("CANCELAR") ||
                     texto.Contains("CERRAR"))
            {
                TemaClinica.EstilarBotonSecundario(btn);
            }
            else if (texto.Contains("MODIFICAR") ||
                     texto.Contains("EDITAR"))
            {
                TemaClinica.EstilarBotonPrimario(btn,
                    TemaClinica.Naranja);
            }
            else if (texto.Contains("REPORTE") ||
                     texto.Contains("EXCEL"))
            {
                TemaClinica.EstilarBotonPrimario(btn,
                    TemaClinica.Verde);
            }
            else
            {
                TemaClinica.EstilarBotonSecundario(btn);
            }
        }
    }
}