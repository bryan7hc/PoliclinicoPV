using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Sockets;
using ESC_POS_USB_NET.Printer;
using PoliclinicoPV.DataAccess;
using PoliclinicoPV.Models;

namespace PoliclinicoPV.BusinessLogic
{
    /// <summary>
    /// Construye y envía el ticket térmico usando ESC-POS-USB-NET o por Red WiFi
    /// Formato: 80mm = 42 caracteres por línea en fuente normal
    /// Columnas: Descripcion(24) + Cnt(4) + P.U.(7) + Total(7) = 42
    /// Totales:  Etiqueta(30) + Valor(12) = 42
    /// </summary>
    public class TicketService
    {
        // ANCHO = 42 chars — ajustado para que cuadren todas las columnas
        private const int ANCHO = 42;
        private const int COL_DESC = 24;  // Descripcion
        private const int COL_CNT = 4;   // Cantidad
        private const int COL_PU = 7;   // Precio unitario
        private const int COL_TOTAL = 7;   // Total linea
        private const int COL_ETIQ = 28;  // Etiqueta totales
        private const int COL_VALOR = 14;  // Valor totales
        private const int PUERTO_WIFI = 9100;

        // ── Configuración de conexión ─────────────────────────────
        public string TipoImpresora { get; set; } = "USB";
        public string IpImpresora { get; set; } = "192.168.1.123";
        public int PuertoImpresora { get; set; } = PUERTO_WIFI;

        // ─────────────────────────────────────────────────────────
        // MÉTODO PRINCIPAL
        // ─────────────────────────────────────────────────────────
        public void ImprimirTicket(Venta venta, Configuracion config)
        {
            if (TipoImpresora.ToUpper() == "WIFI")
                ImprimirTicketWiFi(venta, config);
            else
                ImprimirTicketUSB(venta, config);
        }

        // ─────────────────────────────────────────────────────────
        // IMPRESIÓN POR USB
        // ─────────────────────────────────────────────────────────
        private void ImprimirTicketUSB(Venta venta, Configuracion config)
        {
            string nombreImpresora = ObtenerNombreImpresora();

            if (string.IsNullOrEmpty(nombreImpresora))
                throw new Exception(
                    "No se encontró la impresora BIENEX E802L.\n" +
                    "Verifica que esté conectada por USB y encendida.\n\n" +
                    "Si el problema persiste ve a:\n" +
                    "Panel de control → Dispositivos e impresoras\n" +
                    "y copia el nombre exacto de la impresora.");

            var printer = new Printer(nombreImpresora);

            try
            {
                ConstruirTicket(printer, venta, config);
                printer.FullPaperCut();
                printer.PrintDocument();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al imprimir ticket por USB:\n{ex.Message}");
            }
        }

        // ─────────────────────────────────────────────────────────
        // IMPRESIÓN POR WiFi (TCP/IP)
        // ─────────────────────────────────────────────────────────

        // ── COMANDOS ESC/POS DE ALINEACIÓN ───────────────────────
        // Estos bytes le dicen a la impresora dónde alinear
        private static readonly byte[] ESC_INIT = { 0x1B, 0x40 };           // Inicializar
        private static readonly byte[] ESC_CENTRAR = { 0x1B, 0x61, 0x01 };     // Centrar
        private static readonly byte[] ESC_IZQUIERDA = { 0x1B, 0x61, 0x00 };     // Izquierda
        private static readonly byte[] ESC_NEGRITA_ON = { 0x1B, 0x45, 0x01 };     // Negrita ON
        private static readonly byte[] ESC_NEGRITA_OFF = { 0x1B, 0x45, 0x00 };     // Negrita OFF
        private static readonly byte[] ESC_CORTE = { 0x1D, 0x56, 0x42, 0x00 };// Cortar papel

        private void ImprimirTicketWiFi(Venta venta, Configuracion config)
        {
            try
            {
                using (var cliente = new TcpClient())
                {
                    IAsyncResult resultado = cliente.BeginConnect(
                        IpImpresora, PuertoImpresora, null, null);
                    bool ok = resultado.AsyncWaitHandle
                        .WaitOne(TimeSpan.FromSeconds(5));

                    if (!ok || !cliente.Connected)
                        throw new Exception(
                            $"No se pudo conectar a la impresora WiFi en " +
                            $"{IpImpresora}:{PuertoImpresora}\n\n" +
                            $"Verifica que:\n" +
                            $"1. La impresora esté encendida\n" +
                            $"2. La IP sea correcta (actual: {IpImpresora})\n" +
                            $"3. Ambos dispositivos estén en la misma red WiFi");

                    cliente.EndConnect(resultado);
                    var stream = cliente.GetStream();

                    // Construir ticket con comandos ESC/POS
                    var bytes = ConstruirBytesTicketWiFi(venta, config);
                    stream.Write(bytes, 0, bytes.Length);
                    stream.Write(ESC_CORTE, 0, ESC_CORTE.Length);
                    stream.Flush();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(
                    $"Error al imprimir ticket por WiFi:\n{ex.Message}");
            }
        }

        private byte[] ConstruirBytesTicketWiFi(
            Venta venta, Configuracion config)
        {
            var buf = new List<byte>();

            // Helper para agregar texto con salto de línea
            void Texto(string texto)
            {
                buf.AddRange(
                    Encoding.GetEncoding("cp850").GetBytes(texto + "\n"));
            }

            void Centrar() => buf.AddRange(ESC_CENTRAR);
            void Izquierda() => buf.AddRange(ESC_IZQUIERDA);
            void NegritaOn() => buf.AddRange(ESC_NEGRITA_ON);
            void NegritaOff() => buf.AddRange(ESC_NEGRITA_OFF);

            // Inicializar impresora
            buf.AddRange(ESC_INIT);

            // ── ENCABEZADO ────────────────────────────────────────
            Centrar();
            NegritaOn();
            Texto(config.NombreClinica ?? "POLICLINICO");
            NegritaOff();

            foreach (string linea in
                PartirTexto(config.Direccion ?? "", ANCHO))
                Texto(Centrar2(linea));

            Texto(Centrar2($"RUC: {config.Ruc}"));
            Texto(Linea('-'));

            // ── COMPROBANTE ───────────────────────────────────────
            NegritaOn();
            Texto(Centrar2("NOTA DE VENTA ELECTRONICA"));
            Texto(Centrar2(venta.NumeroComprobante));
            NegritaOff();
            Texto(Linea('-'));

            // ── DATOS DEL CLIENTE ─────────────────────────────────
            Izquierda();  // ← forzar izquierda aquí
            Texto($"CLIENTE  : {venta.NombrePaciente}");
            Texto($"F.EMISION: {venta.Fecha:dd/MM/yyyy HH:mm}");
            Texto($"FORMA PAGO: {venta.FormaPago}");
            Texto($"VENDEDOR : {venta.NombreUsuario}");
            Texto(Linea('-'));

            // ── CABECERA DE TABLA ─────────────────────────────────
            Izquierda();
            NegritaOn();
            Texto(
                $"{"Descripcion",-COL_DESC}" +
                $"{"Cnt",COL_CNT}" +
                $"{"P.U.",COL_PU}" +
                $"{"Total",COL_TOTAL}");
            NegritaOff();
            Texto(Linea('-'));

            // ── DETALLE ───────────────────────────────────────────
            Izquierda();
            foreach (var det in venta.Detalles)
            {
                string desc = det.Descripcion ?? "";
                if (desc.Length <= COL_DESC)
                {
                    Texto(
                        $"{desc,-COL_DESC}" +
                        $"{det.Cantidad,COL_CNT}" +
                        $"{det.PrecioUnitario,COL_PU:F2}" +
                        $"{det.Subtotal,COL_TOTAL:F2}");
                }
                else
                {
                    Texto(TruncatarTexto(desc, ANCHO));
                    Texto(
                        $"{"",COL_DESC}" +
                        $"{det.Cantidad,COL_CNT}" +
                        $"{det.PrecioUnitario,COL_PU:F2}" +
                        $"{det.Subtotal,COL_TOTAL:F2}");
                }
            }

            // ── TOTALES ───────────────────────────────────────────
            Izquierda();
            Texto(Linea('-'));
            Texto(
                $"{"Monto imponible:",-COL_ETIQ}" +
                $"{venta.MontoImponible,COL_VALOR:F2}");
            Texto(
                $"{"Descuento:",-COL_ETIQ}" +
                $"{venta.Descuento,COL_VALOR:F2}");
            Texto(Linea('='));

            NegritaOn();
            Texto(
                $"{"IMPORTE TOTAL S/",-COL_ETIQ}" +
                $"{venta.ImporteTotal,COL_VALOR:F2}");
            NegritaOff();
            Texto(Linea('='));

            Texto(
                $"{"Monto a Cuenta:",-COL_ETIQ}" +
                $"{venta.Cuenta,COL_VALOR:F2}");

            if (venta.Saldo > 0)
                Texto(
                    $"{"SALDO PENDIENTE:",-COL_ETIQ}" +
                    $"{venta.Saldo,COL_VALOR:F2}");

            Texto(
                $"{"Estado:",-COL_ETIQ}" +
                $"{venta.Estado ?? ""}");

            // ── PIE ───────────────────────────────────────────────
            Texto(Linea('-'));
            Centrar();
            Texto(Centrar2("Gracias por su visita!"));
            Texto(Centrar2(
                $"Impreso: {DateTime.Now:dd/MM/yyyy HH:mm:ss}"));
            Texto("");
            Texto("");
            Texto("");

            return buf.ToArray();
        }

        // Centrar texto manualmente (para WiFi que no tiene método)
        private string Centrar2(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return "";
            if (texto.Length >= ANCHO) return texto;
            int esp = (ANCHO - texto.Length) / 2;
            return new string(' ', esp) + texto;
        }
        // ─────────────────────────────────────────────────────────
        // CONSTRUIR TICKET (USB — usa Printer)
        // ─────────────────────────────────────────────────────────
        private void ConstruirTicket(
            Printer printer, Venta venta, Configuracion config)
        {
            // ── ENCABEZADO ────────────────────────────────────────
            printer.AlignCenter();
            printer.BoldMode(config.NombreClinica ?? "POLICLINICO");

            // Dirección partida si es larga
            foreach (string linea in PartirTexto(config.Direccion ?? "", ANCHO))
                printer.Append(linea);

            printer.Append($"RUC: {config.Ruc}");
            printer.Append(Linea('-'));

            printer.AlignCenter();
            // ── COMPROBANTE ───────────────────────────────────────
            printer.Append("NOTA DE VENTA ELECTRONICA");
            printer.Append(venta.NumeroComprobante);
            printer.Append(Linea('-'));
            printer.AlignLeft();

            // ── DATOS DEL CLIENTE ─────────────────────────────────
            printer.AlignLeft();
            printer.Append($"CLIENTE  : {venta.NombrePaciente}");
            printer.Append($"F.EMISION: {venta.Fecha:dd/MM/yyyy HH:mm}");
            printer.Append($"FORMA PAGO: {venta.FormaPago}");
            printer.Append($"VENDEDOR : {venta.NombreUsuario}");
            printer.Append(Linea('-'));

            printer.AlignLeft();

            // ── CABECERA DE TABLA ─────────────────────────────────
            // Desc(24) Cnt(4) P.U.(7) Total(7) = 42
            printer.Append(
                $"{"Descripcion",-COL_DESC}" +
                $"{"Cnt",COL_CNT}" +
                $"{"P.U.",COL_PU}" +
                $"{"Total",COL_TOTAL}");
            printer.Append(Linea('-'));

            // ── DETALLE DE PRODUCTOS ──────────────────────────────
            foreach (var det in venta.Detalles)
            {
                string desc = det.Descripcion ?? "";

                if (desc.Length <= COL_DESC)
                {
                    printer.Append(
                        $"{desc,-COL_DESC}" +
                        $"{det.Cantidad,COL_CNT}" +
                        $"{det.PrecioUnitario,COL_PU:F2}" +
                        $"{det.Subtotal,COL_TOTAL:F2}");
                }
                else
                {
                    // Nombre largo: primera línea descripción
                    printer.Append(TruncatarTexto(desc, ANCHO));
                    // Segunda línea: cantidades alineadas
                    printer.Append(
                        $"{"",COL_DESC}" +
                        $"{det.Cantidad,COL_CNT}" +
                        $"{det.PrecioUnitario,COL_PU:F2}" +
                        $"{det.Subtotal,COL_TOTAL:F2}");
                }
            }

            // ── TOTALES ───────────────────────────────────────────
            // Etiqueta(28) + Valor(14) = 42
            printer.Append(Linea('-'));
            printer.Append(
                $"{"Monto imponible:",-COL_ETIQ}" +
                $"{venta.MontoImponible,COL_VALOR:F2}");
            printer.Append(
                $"{"Descuento:",-COL_ETIQ}" +
                $"{venta.Descuento,COL_VALOR:F2}");
            printer.Append(Linea('='));

            // Total en negrita
            printer.BoldMode(
                $"{"IMPORTE TOTAL S/",-COL_ETIQ}" +
                $"{venta.ImporteTotal,COL_VALOR:F2}");
            printer.Append(Linea('='));

            // Monto a cuenta y estado
            printer.Append(
                $"{"Monto a Cuenta:",-COL_ETIQ}" +
                $"{venta.Cuenta,COL_VALOR:F2}");

            if (venta.Saldo > 0)
                printer.Append(
                    $"{"SALDO PENDIENTE:",-COL_ETIQ}" +
                    $"{venta.Saldo,COL_VALOR:F2}");

            printer.Append(
                $"{"Estado:",-COL_ETIQ}" +
                $"{venta.Estado ?? ""}");

            // ── PIE ───────────────────────────────────────────────
            printer.Append(Linea('-'));
            printer.AlignCenter();
            printer.Append("");
            printer.Append("Gracias por su visita!");
            printer.Append(
                $"Impreso: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
            printer.Append("");
            printer.Append("");
            printer.Append("");
        }

        // ─────────────────────────────────────────────────────────
        // GENERAR CONTENIDO TEXTO (WiFi y Preview)
        // ─────────────────────────────────────────────────────────
        private string GenerarContenidoTexto(Venta venta, Configuracion config)
        {
            var sb = new StringBuilder();

            // ── ENCABEZADO ────────────────────────────────────────
            sb.AppendLine(Centrar(config.NombreClinica ?? "POLICLINICO"));
            foreach (string linea in PartirTexto(config.Direccion ?? "", ANCHO))
                sb.AppendLine(Centrar(linea));
            sb.AppendLine(Centrar($"RUC: {config.Ruc}"));
            sb.AppendLine(Linea('-'));

            // ── COMPROBANTE ───────────────────────────────────────
            sb.AppendLine(Centrar("NOTA DE VENTA ELECTRONICA"));
            sb.AppendLine(Centrar(venta.NumeroComprobante));
            sb.AppendLine(Linea('-'));

            // ── DATOS DEL CLIENTE ─────────────────────────────────
            sb.AppendLine($"CLIENTE  : {venta.NombrePaciente}");
            sb.AppendLine($"F.EMISION: {venta.Fecha:dd/MM/yyyy HH:mm}");
            sb.AppendLine($"FORMA PAGO: {venta.FormaPago}");
            sb.AppendLine($"VENDEDOR : {venta.NombreUsuario}");
            sb.AppendLine(Linea('-'));

            // ── CABECERA DE TABLA ─────────────────────────────────
            sb.AppendLine(
                $"{"Descripcion",-COL_DESC}" +
                $"{"Cnt",COL_CNT}" +
                $"{"P.U.",COL_PU}" +
                $"{"Total",COL_TOTAL}");
            sb.AppendLine(Linea('-'));

            // ── DETALLE ───────────────────────────────────────────
            foreach (var det in venta.Detalles)
            {
                string desc = det.Descripcion ?? "";

                if (desc.Length <= COL_DESC)
                {
                    sb.AppendLine(
                        $"{desc,-COL_DESC}" +
                        $"{det.Cantidad,COL_CNT}" +
                        $"{det.PrecioUnitario,COL_PU:F2}" +
                        $"{det.Subtotal,COL_TOTAL:F2}");
                }
                else
                {
                    sb.AppendLine(TruncatarTexto(desc, ANCHO));
                    sb.AppendLine(
                        $"{"",COL_DESC}" +
                        $"{det.Cantidad,COL_CNT}" +
                        $"{det.PrecioUnitario,COL_PU:F2}" +
                        $"{det.Subtotal,COL_TOTAL:F2}");
                }
            }

            // ── TOTALES ───────────────────────────────────────────
            sb.AppendLine(Linea('-'));
            sb.AppendLine(
                $"{"Monto imponible:",-COL_ETIQ}" +
                $"{venta.MontoImponible,COL_VALOR:F2}");
            sb.AppendLine(
                $"{"Descuento:",-COL_ETIQ}" +
                $"{venta.Descuento,COL_VALOR:F2}");
            sb.AppendLine(Linea('='));
            sb.AppendLine(
                $"{"IMPORTE TOTAL S/",-COL_ETIQ}" +
                $"{venta.ImporteTotal,COL_VALOR:F2}");
            sb.AppendLine(Linea('='));
            sb.AppendLine(
                $"{"Monto a Cuenta:",-COL_ETIQ}" +
                $"{venta.Cuenta,COL_VALOR:F2}");

            if (venta.Saldo > 0)
                sb.AppendLine(
                    $"{"SALDO PENDIENTE:",-COL_ETIQ}" +
                    $"{venta.Saldo,COL_VALOR:F2}");

            sb.AppendLine(
                $"{"Estado:",-COL_ETIQ}" +
                $"{venta.Estado ?? ""}");

            // ── PIE ───────────────────────────────────────────────
            sb.AppendLine(Linea('-'));
            sb.AppendLine(Centrar("Gracias por su visita!"));
            sb.AppendLine(
                Centrar($"Impreso: {DateTime.Now:dd/MM/yyyy HH:mm:ss}"));
            sb.AppendLine("");
            sb.AppendLine("");

            return sb.ToString();
        }

        // ─────────────────────────────────────────────────────────
        // PREVIEW EN PANTALLA
        // ─────────────────────────────────────────────────────────
        public string GenerarPreview(Venta venta, Configuracion config)
            => GenerarContenidoTexto(venta, config);

        // ─────────────────────────────────────────────────────────
        // DETECTAR IMPRESORA USB
        // ─────────────────────────────────────────────────────────
        public string ObtenerNombreImpresora()
        {
            foreach (string nombre in
                System.Drawing.Printing.PrinterSettings.InstalledPrinters)
            {
                if (nombre.IndexOf("BIENEX", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    nombre.IndexOf("E802", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    nombre.IndexOf("thermal", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    nombre.IndexOf("POS", StringComparison.OrdinalIgnoreCase) >= 0)
                    return nombre;
            }
            return null;
        }

        public List<string> ListarImpresorasInstaladas()
        {
            var lista = new List<string>();
            foreach (string nombre in
                System.Drawing.Printing.PrinterSettings.InstalledPrinters)
                lista.Add(nombre);
            return lista;
        }

        // ─────────────────────────────────────────────────────────
        // HELPERS DE FORMATO
        // ─────────────────────────────────────────────────────────
        private string Linea(char c)
            => new string(c, ANCHO);

        private string Centrar(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return "";
            if (texto.Length >= ANCHO) return texto;
            int esp = (ANCHO - texto.Length) / 2;
            return new string(' ', esp) + texto;
        }

        private string TruncatarTexto(string texto, int max)
        {
            if (string.IsNullOrEmpty(texto)) return "";
            return texto.Length <= max
                ? texto
                : texto.Substring(0, max - 3) + "...";
        }

        private IEnumerable<string> PartirTexto(string texto, int ancho)
        {
            if (string.IsNullOrEmpty(texto)) { yield return ""; yield break; }
            for (int i = 0; i < texto.Length; i += ancho)
                yield return texto.Substring(i, Math.Min(ancho, texto.Length - i));
        }
    }
}