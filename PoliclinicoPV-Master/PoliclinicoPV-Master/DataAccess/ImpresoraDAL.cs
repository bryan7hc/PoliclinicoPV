using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Management;          // para detectar la impresora USB
using ESC_POS_USB_NET.Printer;
using System.Drawing;
using System.Drawing.Printing;
using System.IO.Ports;

namespace PoliclinicoPV.DataAccess
{
    /// <summary>
    /// Maneja la comunicación directa con la impresora térmica BIENEX E802L
    /// a través de USB usando protocolo ESC/POS
    /// </summary>
    public class ImpresoraDAL
    {
        // Nombre como aparece en Windows → Dispositivos e impresoras
        // Cámbialo si Windows la registró con otro nombre
        private const string NOMBRE_IMPRESORA = "BIENEX E802L";

        /// <summary>
        /// Imprime un arreglo de bytes ESC/POS directo a la impresora térmica
        /// </summary>
        public void Imprimir(byte[] datos)
        {
            // Buscar la impresora por nombre en el sistema
            PrinterSettings settings = ObtenerImpresora();

            if (settings == null)
                throw new Exception(
                    $"No se encontró la impresora '{NOMBRE_IMPRESORA}'.\n" +
                    "Verifica que esté conectada y encendida.");

          
        }

        /// <summary>
        /// Verifica si la impresora está disponible
        /// </summary>
        public bool EstaDisponible()
        {
            try
            {
                return ObtenerImpresora() != null;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Devuelve todas las impresoras instaladas en el sistema
        /// (útil para configuración)
        /// </summary>
        public string[] ObtenerImpresorasInstaladas()
        {
            return PrinterSettings.InstalledPrinters
                .Cast<string>()
                .ToArray();
        }

        private PrinterSettings ObtenerImpresora()
        {
            foreach (string nombre in PrinterSettings.InstalledPrinters)
            {
                // Búsqueda flexible: contiene el nombre aunque tenga espacios extra
                if (nombre.IndexOf("BIENEX", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    nombre.IndexOf("E802", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    var settings = new PrinterSettings();
                    settings.PrinterName = nombre;
                    return settings;
                }
            }
            return null;
        }
    }
}