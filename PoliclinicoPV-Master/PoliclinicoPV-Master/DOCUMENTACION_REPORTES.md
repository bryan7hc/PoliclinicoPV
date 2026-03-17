📊 DOCUMENTACIÓN: MÓDULO DE REPORTES
=====================================

## 1. ESTRUCTURA DEL MÓDULO

### Panel Principal (frmPanelReportes.cs)
- Interfaz visual unificada con tema azul
- Botones para acceder a cada reporte
- Descripción clara de cada reporte

### Reportes Disponibles:
1. ✅ **Reporte de Ventas** (frmReporteVentas.cs)
   - Filtros: Hoy, Esta Semana, Este Mes, Personalizado
   - Exportación a Excel
   
2. ✅ **Reporte de Stock** (frmReporteStock.cs)
   - Productos con stock bajo
   - Actualizar datos en tiempo real
   - Exportación a Excel

3. **Medicamentos por Vencer** (frmReporteMedicamentosVencer.cs)
   - PENDIENTE: Agregar filtros de fecha
   - PENDIENTE: Agregar UI de filtros

4. **Productos Vendidos** (frmReporteProductosVendidos.cs)
   - PENDIENTE: Agregar filtros de fecha
   - PENDIENTE: Agregar UI de filtros

5. ✅ **Resumen del Día** (frmResumenDia.cs)
   - Ganancias, gastos y resumen del día

---

## 2. SISTEMA DE FILTROS DE FECHA

### Helper: FiltroFechaHelper.cs
Proporciona métodos estáticos para manejar filtros:

```csharp
// Uso ejemplo:
using PoliclinicoPV.UI.Helpers;
using static PoliclinicoPV.UI.Helpers.FiltroFechaHelper;

// Obtener rango de fechas
var (desde, hasta) = ObtenerRangoFecha(TipoFiltro.Semana);

// Obtener descripción
string desc = ObtenerDescripcionFecha(TipoFiltro.Mes);

// Validar fechas
bool valido = ValidarFechas(desde, hasta);
```

### Tipos de Filtro Disponibles:
- **TipoFiltro.Dia** → Hoy
- **TipoFiltro.Semana** → Lunes a Domingo de la semana actual
- **TipoFiltro.Mes** → Primer al último día del mes
- **TipoFiltro.Personalizado** → Rango personalizado con DateTimePicker

---

## 3. CÓMO IMPLEMENTAR FILTROS EN NUEVOS REPORTES

### Paso 1: Agregar referencias
```csharp
using PoliclinicoPV.UI.Helpers;
using static PoliclinicoPV.UI.Helpers.FiltroFechaHelper;
```

### Paso 2: Crear variable para filtro actual
```csharp
private TipoFiltro _filtroActual = TipoFiltro.Mes;
```

### Paso 3: Crear UI con botones de filtro
```csharp
private Button CrearBotonFiltro(string texto, TipoFiltro tipo, Point ubicacion)
{
    var btn = new Button
    {
        Text = texto,
        Size = new Size(100, 30),
        Location = ubicacion,
        Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
        FlatStyle = FlatStyle.Flat,
        BackColor = Color.White,
        ForeColor = Color.FromArgb(70, 80, 100),
        Cursor = Cursors.Hand,
        Tag = tipo
    };
    btn.FlatAppearance.BorderSize = 1;
    btn.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 230);
    btn.Click += (s, e) => AplicarFiltro(tipo);
    return btn;
}
```

### Paso 4: Aplicar filtro
```csharp
private void AplicarFiltro(TipoFiltro tipo)
{
    _filtroActual = tipo;
    var (desde, hasta) = ObtenerRangoFecha(tipo);
    
    // Usar desde y hasta para tu búsqueda
    Buscar(desde, hasta);
}
```

### Paso 5: Usar en búsqueda
```csharp
private void Buscar(DateTime desde, DateTime hasta)
{
    try
    {
        var datos = _bll.ObtenerReportePorFecha(desde, hasta);
        dgvReporte.DataSource = datos;
        this.Text = $"Reporte — {datos.Count} registros ({desde:dd/MM/yyyy} - {hasta:dd/MM/yyyy})";
    }
    catch (Exception ex)
    {
        MessageBox.Show(ex.Message, "Error", 
            MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
```

---

## 4. COLORES UTILIZADOS (Tema Azure)

```
Color Principal:     RGB(25, 118, 210)    #196AD2
Color Claro:        RGB(66, 165, 245)    #42A5F5
Color Oscuro:       RGB(21, 101, 192)    #1565C0
Fondo:              RGB(235, 242, 255)   #EBF2FF
```

---

## 5. PASOS SIGUIENTES

### Para completar Medicamentos por Vencer:
1. Abrir frmReporteMedicamentosVencer.cs
2. Agregar las referencias del helper
3. Implementar UI con botones de filtro
4. Conectar con ReporteBLL para obtener medicamentos por vencer

### Para completar Productos Vendidos:
1. Abrir frmReporteProductosVendidos.cs
2. Agregar las referencias del helper
3. Implementar UI con botones de filtro
4. Conectar con ReporteBLL para obtener productos vendidos

### Para mejorar aún más:
- Agregar gráficos (Chart control)
- Agregar más opciones de filtro
- Agregar exportación a PDF
- Agregar impresión directa

---

## 6. REFERENCIA DE MÉTODOS (FiltroFechaHelper.cs)

### ObtenerRangoFecha(TipoFiltro tipo, DateTime? fechaBase = null)
Retorna una tupla (DateTime, DateTime) con las fechas desde y hasta.

### ObtenerDescripcionFecha(TipoFiltro tipo, DateTime? fechaBase = null)
Retorna una cadena descriptiva del rango (ej: "Semana 25/11 - 01/12/2024")

### ValidarFechas(DateTime desde, DateTime hasta)
Verifica que las fechas sean válidas y coherentes.

---

Última actualización: 2024
Estado: ✅ Completado para Ventas y Stock
