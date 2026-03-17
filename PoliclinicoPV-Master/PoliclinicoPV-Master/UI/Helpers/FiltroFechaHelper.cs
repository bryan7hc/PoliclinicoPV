using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PoliclinicoPV.UI.Helpers
{
    /// <summary>
    /// Helper para manejar filtros de fecha en reportes (Día, Semana, Mes)
    /// </summary>
    public static class FiltroFechaHelper
    {
        public enum TipoFiltro
        {
            Dia,
            Semana,
            Mes,
            Personalizado
        }

        /// <summary>
        /// Obtiene el rango de fechas según el tipo de filtro
        /// </summary>
        public static (DateTime desde, DateTime hasta) ObtenerRangoFecha(
            TipoFiltro tipo, DateTime? fechaBase = null)
        {
            DateTime hoy = fechaBase ?? DateTime.Today;

            switch (tipo)
            {
                case TipoFiltro.Dia:
                    return (hoy, hoy);

                case TipoFiltro.Semana:
                    // Lunes de esta semana
                    int diasDesdeInicio = (int)hoy.DayOfWeek;
                    if (diasDesdeInicio == 0) diasDesdeInicio = 7; // Domingo
                    DateTime lunes = hoy.AddDays(1 - diasDesdeInicio);
                    DateTime domingo = lunes.AddDays(6);
                    return (lunes, domingo);

                case TipoFiltro.Mes:
                    // Primer día del mes
                    DateTime primerDia = new DateTime(hoy.Year, hoy.Month, 1);
                    // Último día del mes
                    DateTime ultimoDia = primerDia.AddMonths(1).AddDays(-1);
                    return (primerDia, ultimoDia);

                default:
                    return (hoy, hoy);
            }
        }

        /// <summary>
        /// Obtiene la descripción del rango de fechas
        /// </summary>
        public static string ObtenerDescripcionFecha(
            TipoFiltro tipo, DateTime? fechaBase = null)
        {
            DateTime hoy = fechaBase ?? DateTime.Today;
            var (desde, hasta) = ObtenerRangoFecha(tipo, hoy);

            switch (tipo)
            {
                case TipoFiltro.Dia:
                    return $"Hoy ({hoy:dd/MM/yyyy})";

                case TipoFiltro.Semana:
                    return $"Semana {desde:dd/MM} - {hasta:dd/MM/yyyy}";

                case TipoFiltro.Mes:
                    return $"{hoy:MMMM yyyy}";

                default:
                    return "Personalizado";
            }
        }

        /// <summary>
        /// Valida que las fechas sean válidas
        /// </summary>
        public static bool ValidarFechas(DateTime desde, DateTime hasta)
        {
            return desde <= hasta && desde != DateTime.MinValue && hasta != DateTime.MinValue;
        }
    }
}
