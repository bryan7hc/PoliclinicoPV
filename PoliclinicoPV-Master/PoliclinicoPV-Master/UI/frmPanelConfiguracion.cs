using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PoliclinicoPV.UI.Estilos;

namespace PoliclinicoPV.UI
{
    public partial class frmPanelConfiguracion : Form
    {
        private readonly Color _colorModulo = Color.FromArgb(25, 118, 210);
        private readonly Color _colorClaro = Color.FromArgb(66, 165, 245);

        public frmPanelConfiguracion()
        {
            InitializeComponent();
        }

        private void frmPanelConfiguracion_Load(object sender, EventArgs e)
        {
            ConfigurarFormulario();
            ConstruirUI();
        }

        private void ConfigurarFormulario()
        {
            this.Text = "Configuración del Sistema";
            this.Size = new Size(700, 500);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(235, 242, 255);
            this.Font = new Font("Segoe UI", 9F);
        }

        private void ConstruirUI()
        {
            // ── CABECERA ──────────────────────────────────────────
            var pnlCabecera = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.Transparent
            };

            pnlCabecera.Paint += (s, e) =>
            {
                var rect = new Rectangle(
                    0, 0, pnlCabecera.Width, pnlCabecera.Height);
                using (var brush = new LinearGradientBrush(
                    rect, _colorModulo, _colorClaro,
                    LinearGradientMode.Horizontal))
                    e.Graphics.FillRectangle(brush, rect);

                using (var pen = new Pen(
                    Color.FromArgb(100, 200, 255), 3))
                    e.Graphics.DrawLine(pen,
                        0, pnlCabecera.Height - 1,
                        pnlCabecera.Width,
                        pnlCabecera.Height - 1);
            };

            var lblTitulo = new Label
            {
                Text = "🔧  CONFIGURACIÓN DEL SISTEMA",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 12),
                BackColor = Color.Transparent
            };

            var lblSub = new Label
            {
                Text = "Herramientas y opciones del sistema",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(200, 230, 255),
                AutoSize = true,
                Location = new Point(22, 35),
                BackColor = Color.Transparent
            };

            pnlCabecera.Controls.AddRange(new Control[]
                { lblTitulo, lblSub });
            this.Controls.Add(pnlCabecera);

            // ── PANEL PRINCIPAL ───────────────────────────────────
            var pnlContenedor = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding = new Padding(20)
            };

            // ── TARJETA BACKUP ────────────────────────────────────
            var pnlBackup = new Panel
            {
                Size = new Size(660, 280),
                Location = new Point(20, 80),
                BackColor = Color.White
            };

            pnlBackup.Paint += (s, e) =>
            {
                using (var pen = new Pen(
                    Color.FromArgb(210, 220, 240), 1))
                    e.Graphics.DrawRectangle(pen,
                        new Rectangle(
                            0, 0,
                            pnlBackup.Width - 1,
                            pnlBackup.Height - 1));
                using (var brush = new SolidBrush(_colorModulo))
                    e.Graphics.FillRectangle(brush,
                        new Rectangle(0, 0, pnlBackup.Width, 4));
            };

            // Título de la tarjeta
            var lblCardTitulo = new Label
            {
                Text = "💾  COPIA DE SEGURIDAD",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = _colorModulo,
                Location = new Point(20, 20),
                AutoSize = true
            };
            pnlBackup.Controls.Add(lblCardTitulo);

            // Descripción
            var lblDescripcion = new Label
            {
                Text = "Crea una copia de seguridad de la base de datos del sistema.\n" +
                       "Esta copia se guardará en la carpeta de Documentos.\n\n" +
                       "Se recomienda realizar backups regularmente para proteger\n" +
                       "la información del sistema.",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(70, 80, 120),
                Location = new Point(20, 55),
                Size = new Size(620, 80),
                AutoSize = false
            };
            pnlBackup.Controls.Add(lblDescripcion);

            // Botón Generar BackUp
            var btnBackup = new Button
            {
                Text = "📥  Generar Copia de Seguridad",
                Size = new Size(200, 45),
                Location = new Point(20, 155),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = _colorModulo,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnBackup.FlatAppearance.BorderSize = 0;
            btnBackup.FlatAppearance.MouseOverBackColor = _colorClaro;
            btnBackup.Click += btnGenerarBackup_Click;
            pnlBackup.Controls.Add(btnBackup);

            // Información adicional
            var lblInfo = new Label
            {
                Text = "✓ Ubicación: Mis Documentos\\PoliclinicoPV\\Backups\\",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(100, 100, 120),
                Location = new Point(20, 220),
                AutoSize = false,
                Size = new Size(620, 45)
            };
            pnlBackup.Controls.Add(lblInfo);

            this.Controls.Add(pnlBackup);

            // ── BOTÓN REGRESAR ────────────────────────────────────
            var btnRegresar = new Button
            {
                Text = "⬅  REGRESAR",
                Size = new Size(160, 36),
                Location = new Point((700 - 160) / 2, 420),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = _colorModulo,
                Cursor = Cursors.Hand
            };
            btnRegresar.FlatAppearance.BorderSize = 2;
            btnRegresar.FlatAppearance.BorderColor = _colorModulo;
            btnRegresar.FlatAppearance.MouseOverBackColor = Color.FromArgb(235, 242, 255);
            btnRegresar.Click += (s, e) => this.Close();
            this.Controls.Add(btnRegresar);
        }

        private void btnGenerarBackup_Click(object sender, EventArgs e)
        {
            try
            {
                string carpetaBackups = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "PoliclinicoPV", "Backups");

                if (!Directory.Exists(carpetaBackups))
                    Directory.CreateDirectory(carpetaBackups);

                string nombreBackup =
                    $"Backup_PoliclinicoPV_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.sql";
                string rutaBackup = Path.Combine(carpetaBackups, nombreBackup);

                GenerarBackupMySQL(
                    servidor: "localhost",
                    usuario: "root",
                    contraseña: "Administrador7845//",
                    baseDatos: "policlinico_pv",
                    puerto: "3306",
                    rutaArchivo: rutaBackup);

                MessageBox.Show(
                    $"✅ Copia de seguridad generada exitosamente.\n\n" +
                    $"Archivo: {nombreBackup}\n" +
                    $"Ubicación: {carpetaBackups}",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                var resp = MessageBox.Show(
                    "¿Deseas abrir la carpeta de backups?",
                    "Confirmación", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resp == DialogResult.Yes)
                    System.Diagnostics.Process.Start(carpetaBackups);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al generar la copia de seguridad:\n{ex.Message}\n\n" +
                    $"Verifica que MySQL esté ejecutándose y las credenciales sean correctas.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerarBackupMySQL(string servidor, string usuario,
            string contraseña, string baseDatos, string puerto, string rutaArchivo)
        {
            string rutaMySqlDump = ObtenerRutaMySqlDump();

            if (string.IsNullOrEmpty(rutaMySqlDump))
                throw new Exception(
                    "No se encontró mysqldump.exe.\n" +
                    "Verifica que MySQL esté instalado correctamente.");

            // ✅ Usar archivo temporal de credenciales (más seguro y evita
            //    problemas con contraseñas que tienen caracteres especiales)
            string archivoOpciones = Path.GetTempFileName();
            try
            {
                // Escribir credenciales en archivo temporal
                File.WriteAllText(archivoOpciones,
                    $"[client]\nuser={usuario}\npassword={contraseña}\nhost={servidor}\nport={puerto}\n",
                    Encoding.UTF8);

                string argumentos =
                    $"--defaults-file=\"{archivoOpciones}\" " +
                    $"--single-transaction " +
                    $"--routines " +
                    $"--triggers " +
                    $"{baseDatos}";

                var processInfo = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = rutaMySqlDump,
                    Arguments = argumentos,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                using (var process = System.Diagnostics.Process.Start(processInfo))
                {
                    // Leer output y error en paralelo para evitar deadlocks
                    string output = "";
                    string errors = "";

                    var taskOut = System.Threading.Tasks.Task.Run(
                        () => output = process.StandardOutput.ReadToEnd());
                    var taskErr = System.Threading.Tasks.Task.Run(
                        () => errors = process.StandardError.ReadToEnd());

                    process.WaitForExit();
                    System.Threading.Tasks.Task.WaitAll(taskOut, taskErr);

                    // Filtrar solo errores reales (ignorar warnings de MySQL 8)
                    bool hayError = !string.IsNullOrEmpty(errors) &&
                                    errors.Contains("[ERROR]");

                    if (hayError)
                        throw new Exception(errors);

                    if (string.IsNullOrEmpty(output) ||
                        !output.Contains("CREATE TABLE") &&
                        !output.Contains("-- MySQL dump"))
                        throw new Exception(
                            "El backup se generó vacío.\n" +
                            "Verifica que la base de datos exista y tenga tablas.");

                    File.WriteAllText(rutaArchivo, output, Encoding.UTF8);
                }
            }
            finally
            {
                // Eliminar archivo temporal de credenciales
                if (File.Exists(archivoOpciones))
                    File.Delete(archivoOpciones);
            }
        }

        private string ObtenerRutaMySqlDump()
        {
            string[] rutasPosibles = new[]
            {
        // ✅ MySQL Installer oficial — versiones más comunes
        @"C:\Program Files\MySQL\MySQL Server 8.4\bin\mysqldump.exe",
        @"C:\Program Files\MySQL\MySQL Server 8.3\bin\mysqldump.exe",
        @"C:\Program Files\MySQL\MySQL Server 8.2\bin\mysqldump.exe",
        @"C:\Program Files\MySQL\MySQL Server 8.1\bin\mysqldump.exe",
        @"C:\Program Files\MySQL\MySQL Server 8.0\bin\mysqldump.exe",
        @"C:\Program Files\MySQL\MySQL Server 5.7\bin\mysqldump.exe",
        @"C:\Program Files (x86)\MySQL\MySQL Server 8.0\bin\mysqldump.exe",
        @"C:\Program Files (x86)\MySQL\MySQL Server 5.7\bin\mysqldump.exe",
    };

            foreach (var ruta in rutasPosibles)
                if (File.Exists(ruta)) return ruta;

            // Buscar cualquier versión instalada dinámicamente
            string baseDir = @"C:\Program Files\MySQL";
            if (Directory.Exists(baseDir))
            {
                foreach (var dir in Directory.GetDirectories(baseDir, "MySQL Server*"))
                {
                    string candidato = Path.Combine(dir, "bin", "mysqldump.exe");
                    if (File.Exists(candidato)) return candidato;
                }
            }

            // Último recurso: buscar en PATH
            try
            {
                var pi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "where",
                    Arguments = "mysqldump",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    CreateNoWindow = true
                };
                using (var p = System.Diagnostics.Process.Start(pi))
                {
                    string output = p.StandardOutput.ReadToEnd().Trim()
                                     .Split('\n')[0].Trim();
                    p.WaitForExit();
                    if (File.Exists(output)) return output;
                }
            }
            catch { }

            return null;
        }

        private string ObtenerRutaBaseDatos()
        {
            // Esta función ya no se usa con MySQL
            return null;
        }
    }
}
