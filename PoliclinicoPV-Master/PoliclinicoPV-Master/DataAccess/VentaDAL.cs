using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using PoliclinicoPV.Models;

namespace PoliclinicoPV.DataAccess
{
    public class VentaDAL
    {
        private readonly MonturaDAL _monturaDAL = new MonturaDAL();
        private readonly MedicamentoDAL _medicDAL = new MedicamentoDAL();

        // ── REGISTRAR VENTA COMPLETA CON TRANSACCIÓN ──────────────
        // Todo o nada: si algo falla, se revierte todo
        public int RegistrarVenta(Venta venta)
        {
            using (var conn = Conexion.ObtenerConexion())
            using (var tx = conn.BeginTransaction())
            {
                try
                {
                    // 1. Obtener próximo correlativo
                    int correlativo = ObtenerSiguienteCorrelativo(conn, tx, venta.Serie);
                    venta.Correlativo = correlativo;

                    // 2. Insertar cabecera de venta
                    // Calcular estado: si cuenta >= total → COMPLETADO, sino → PENDIENTE
                    string estado = venta.Cuenta >= venta.ImporteTotal ? "COMPLETADO" : "PENDIENTE";
                    decimal saldo = venta.ImporteTotal - venta.Cuenta;

                    string sqlVenta = @"INSERT INTO ventas
                        (serie, correlativo, id_paciente, id_usuario, fecha,
                         forma_pago, monto_imponible, descuento, igv, importe_total,
                         cuenta, saldo, estado, observacion)
                        VALUES (@serie, @corr, @pac, @usr, @fecha,
                                @pago, @imponible, @desc, @igv, @total,
                                @cuenta, @saldo, @estado, @obs);
                        SELECT LAST_INSERT_ID();";

                    int idVenta;
                    using (var cmd = new MySqlCommand(sqlVenta, conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@serie", venta.Serie);
                        cmd.Parameters.AddWithValue("@corr", venta.Correlativo);
                        cmd.Parameters.AddWithValue("@pac", venta.IdPaciente);
                        cmd.Parameters.AddWithValue("@usr", venta.IdUsuario);
                        cmd.Parameters.AddWithValue("@fecha", venta.Fecha);
                        cmd.Parameters.AddWithValue("@pago", venta.FormaPago);
                        cmd.Parameters.AddWithValue("@imponible", venta.MontoImponible);
                        cmd.Parameters.AddWithValue("@desc", venta.Descuento);
                        cmd.Parameters.AddWithValue("@igv", venta.Igv);
                        cmd.Parameters.AddWithValue("@total", venta.ImporteTotal);
                        cmd.Parameters.AddWithValue("@cuenta", venta.Cuenta);
                        cmd.Parameters.AddWithValue("@saldo", saldo);
                        cmd.Parameters.AddWithValue("@estado", estado);
                        cmd.Parameters.AddWithValue("@obs", (object)venta.Observacion ?? DBNull.Value);
                        idVenta = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // 3. Insertar cada línea del detalle y descontar stock
                    foreach (var det in venta.Detalles)
                    {
                        det.IdVenta = idVenta;
                        InsertarDetalle(conn, tx, det);
                        DescontarStock(conn, tx, det, venta.IdUsuario, idVenta);
                    }

                    tx.Commit();
                    return idVenta;
                }
                catch
                {
                    tx.Rollback();
                    throw; // relanza para que el BLL lo capture
                }
            }
        }

        // ── OBTENER VENTAS CON FILTROS ─────────────────────────────
        // DESPUÉS — mostrar COMPLETADO, PENDIENTE y excluir solo ANULADA:
        public List<Venta> ObtenerPorFecha(DateTime desde, DateTime hasta)
        {
            var lista = new List<Venta>();
            string sql = @"SELECT v.*,
                   CONCAT(p.apellidos, ', ', p.nombres) AS nombre_paciente,
                   u.nombre AS nombre_usuario
                   FROM ventas v
                   INNER JOIN pacientes p ON v.id_paciente = p.id_paciente
                   INNER JOIN usuarios  u ON v.id_usuario  = u.id_usuario
                   WHERE DATE(v.fecha) BETWEEN @desde AND @hasta
                     AND v.estado <> 'ANULADA'          -- ← muestra todo excepto anuladas
                   ORDER BY v.fecha DESC";

            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@desde", desde.Date);
                cmd.Parameters.AddWithValue("@hasta", hasta.Date);
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) lista.Add(MapearVenta(r));
            }
            return lista;
        }

        public List<DetalleVenta> ObtenerDetalle(int idVenta)
        {
            var lista = new List<DetalleVenta>();
            string sql = "SELECT * FROM detalle_ventas WHERE id_venta = @id";
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", idVenta);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        lista.Add(new DetalleVenta
                        {
                            IdDetalle = Convert.ToInt32(r["id_detalle"]),
                            IdVenta = Convert.ToInt32(r["id_venta"]),
                            TipoItem = r["tipo_item"].ToString(),
                            IdItem = Convert.ToInt32(r["id_item"]),
                            Descripcion = r["descripcion"].ToString(),
                            Cantidad = Convert.ToInt32(r["cantidad"]),
                            UnidadMedida = r["unidad_medida"].ToString(),
                            PrecioUnitario = Convert.ToDecimal(r["precio_unitario"]),
                            DescuentoLinea = Convert.ToDecimal(r["descuento_linea"]),
                            Subtotal = Convert.ToDecimal(r["subtotal"])
                        });
            }
            return lista;
        }

        public bool Anular(int idVenta, int idUsuario)
        {
            string sql = "UPDATE ventas SET estado = 'ANULADA' WHERE id_venta = @id";
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", idVenta);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ── ACTUALIZAR PAGO POSTERIOR ─────────────────────────────
        /// <summary>
        /// Actualiza el pago de una venta PENDIENTE a COMPLETADO
        /// </summary>
        public bool ActualizarPago(int idVenta, decimal montoPagado)
        {
            string sql = @"UPDATE ventas 
                           SET cuenta = @cuenta, 
                               saldo = GREATEST(0, importe_total - @cuenta),
                               estado = IF(@cuenta >= importe_total, 'COMPLETADO', 'PENDIENTE')
                           WHERE id_venta = @id";

            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", idVenta);
                cmd.Parameters.AddWithValue("@cuenta", montoPagado);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ── PRIVADOS ──────────────────────────────────────────────
        private int ObtenerSiguienteCorrelativo(MySqlConnection conn,
                                                MySqlTransaction tx, string serie)
        {
            string sql = @"SELECT COALESCE(MAX(correlativo), 0) + 1
                           FROM ventas WHERE serie = @serie";
            using (var cmd = new MySqlCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@serie", serie);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private void InsertarDetalle(MySqlConnection conn, MySqlTransaction tx,
                                     DetalleVenta d)
        {
            string sql = @"INSERT INTO detalle_ventas
                           (id_venta, tipo_item, id_item, descripcion, cantidad,
                            unidad_medida, precio_unitario, descuento_linea, subtotal)
                           VALUES (@venta, @tipo, @item, @desc, @cant,
                                   @um, @precio, @dto, @sub)";
            using (var cmd = new MySqlCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@venta", d.IdVenta);
                cmd.Parameters.AddWithValue("@tipo", d.TipoItem);
                cmd.Parameters.AddWithValue("@item", d.IdItem);
                cmd.Parameters.AddWithValue("@desc", d.Descripcion);
                cmd.Parameters.AddWithValue("@cant", d.Cantidad);
                cmd.Parameters.AddWithValue("@um", d.UnidadMedida);
                cmd.Parameters.AddWithValue("@precio", d.PrecioUnitario);
                cmd.Parameters.AddWithValue("@dto", d.DescuentoLinea);
                cmd.Parameters.AddWithValue("@sub", d.Subtotal);
                cmd.ExecuteNonQuery();
            }
        }

        private void DescontarStock(MySqlConnection conn, MySqlTransaction tx,
                                    DetalleVenta det, int idUsuario, int idVenta)
        {
            if (det.TipoItem == "MONTURA")
            {
                string sqlStock = "SELECT stock_actual FROM monturas WHERE id_montura = @id";
                int stockActual;
                using (var cmd = new MySqlCommand(sqlStock, conn, tx))
                {
                    cmd.Parameters.AddWithValue("@id", det.IdItem);
                    stockActual = Convert.ToInt32(cmd.ExecuteScalar());
                }
                int nuevoStock = stockActual - det.Cantidad;
                _monturaDAL.ActualizarStock(conn, tx, det.IdItem, nuevoStock);
                RegistrarMovimientoStock(conn, tx, "MONTURA", det.IdItem,
                    idUsuario, "SALIDA", det.Cantidad, stockActual, nuevoStock,
                    $"Venta #{idVenta}");
            }
            else if (det.TipoItem == "MEDICAMENTO")
            {
                string sqlStock = "SELECT stock_actual FROM medicamentos WHERE id_medicamento = @id";
                int stockActual;
                using (var cmd = new MySqlCommand(sqlStock, conn, tx))
                {
                    cmd.Parameters.AddWithValue("@id", det.IdItem);
                    stockActual = Convert.ToInt32(cmd.ExecuteScalar());
                }
                int nuevoStock = stockActual - det.Cantidad;
                _medicDAL.ActualizarStock(conn, tx, det.IdItem, nuevoStock);
                RegistrarMovimientoStock(conn, tx, "MEDICAMENTO", det.IdItem,
                    idUsuario, "SALIDA", det.Cantidad, stockActual, nuevoStock,
                    $"Venta #{idVenta}");
            }
            // SERVICIO no tiene stock
        }

        private void RegistrarMovimientoStock(MySqlConnection conn, MySqlTransaction tx,
            string tipoProducto, int idItem, int idUsuario, string tipoMov,
            int cantidad, int anterior, int nuevo, string motivo)
        {
            string sql = @"INSERT INTO historial_stock
                           (tipo_producto, id_item, id_usuario, tipo_movimiento,
                            cantidad, stock_anterior, stock_nuevo, motivo)
                           VALUES (@tp, @item, @usr, @mov, @cant, @ant, @nvo, @mot)";
            using (var cmd = new MySqlCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@tp", tipoProducto);
                cmd.Parameters.AddWithValue("@item", idItem);
                cmd.Parameters.AddWithValue("@usr", idUsuario);
                cmd.Parameters.AddWithValue("@mov", tipoMov);
                cmd.Parameters.AddWithValue("@cant", cantidad);
                cmd.Parameters.AddWithValue("@ant", anterior);
                cmd.Parameters.AddWithValue("@nvo", nuevo);
                cmd.Parameters.AddWithValue("@mot", motivo);
                cmd.ExecuteNonQuery();
            }
        }

        private Venta MapearVenta(MySqlDataReader r) => new Venta
        {
            IdVenta = Convert.ToInt32(r["id_venta"]),
            Serie = r["serie"].ToString(),
            Correlativo = Convert.ToInt32(r["correlativo"]),
            IdPaciente = Convert.ToInt32(r["id_paciente"]),
            IdUsuario = Convert.ToInt32(r["id_usuario"]),
            Fecha = Convert.ToDateTime(r["fecha"]),
            FormaPago = r["forma_pago"].ToString(),
            MontoImponible = Convert.ToDecimal(r["monto_imponible"]),
            Descuento = Convert.ToDecimal(r["descuento"]),
            Igv = Convert.ToDecimal(r["igv"]),
            ImporteTotal = Convert.ToDecimal(r["importe_total"]),
            Cuenta = Convert.ToDecimal(r["cuenta"]),
            Saldo = Convert.ToDecimal(r["saldo"]),
            Estado = r["estado"].ToString(),
            NombrePaciente = r["nombre_paciente"].ToString(),
            NombreUsuario = r["nombre_usuario"].ToString()
        };
    }
}
