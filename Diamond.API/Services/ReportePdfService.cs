
using Diamond.API.DTOs;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Globalization;

namespace Diamond.API.Services;

public class ReportePdfService
{
    private const string Cafe = "#754E36";

    private const string CafeOscuro = "#493225";

    private const string Crema = "#F5F1EB";

    private const string Beige = "#E4D9CC";

    private const string Verde = "#426B4A";

    private const string Rojo = "#C62828";

    private readonly CultureInfo _cultura =
        new CultureInfo("es-MX");

    // Generar el documento PDF
    public byte[] GenerarReporte(
        ReporteGeneralDto reporte,
        string administrador)
    {
        return Document.Create(documento =>
        {
            documento.Page(pagina =>
            {
                pagina.Size(PageSizes.A4);

                pagina.Margin(30);

                pagina.PageColor(Colors.White);

                pagina.DefaultTextStyle(estilo =>
                    estilo.FontSize(10)
                          .FontColor(CafeOscuro));

                pagina.Header()
                    .Element(CrearEncabezado);

                pagina.Content()
                    .PaddingVertical(15)
                    .Column(columna =>
                    {
                        columna.Spacing(15);

                        columna.Item()
                            .Element(c =>
                                CrearInformacionGeneral(
                                    c,
                                    reporte,
                                    administrador));

                        columna.Item()
                            .Element(c =>
                                CrearResumen(c, reporte));

                        columna.Item()
                            .Element(c =>
                                CrearGraficaIngresos(
                                    c, reporte));

                        columna.Item()
                            .Element(c =>
                                CrearMetodosPago(
                                    c, reporte));

                        columna.Item()
                            .Element(c =>
                                CrearProductosVendidos(
                                    c, reporte));

                        columna.Item()
                            .Element(c =>
                                CrearActividadEmpleados(
                                    c, reporte));

                        columna.Item()
                            .Element(c =>
                                CrearAlertasInventario(
                                    c, reporte));
                    });

                pagina.Footer()
                    .Element(CrearPiePagina);
            });
        })
        .GeneratePdf();
    }

    // Encabezado del documento
    private void CrearEncabezado(
        IContainer contenedor)
    {
        contenedor.Column(columna =>
        {
            columna.Item()
                .Background(Cafe)
                .Padding(15)
                .Column(contenido =>
                {
                    contenido.Item()
                        .Text("DIAMOND")
                        .FontSize(28)
                        .Bold()
                        .FontColor(Colors.White);

                    contenido.Item()
                        .Text("Sistema de gestión de cafetería")
                        .FontSize(11)
                        .FontColor(Colors.White);

                    contenido.Item()
                        .PaddingTop(5)
                        .Text("REPORTE ADMINISTRATIVO")
                        .FontSize(10)
                        .FontColor(Beige);
                });
        });
    }

    // Información del periodo y administrador
    private void CrearInformacionGeneral(
        IContainer contenedor,
        ReporteGeneralDto reporte,
        string administrador)
    {
        DateTime fechaGeneracion =
            DateTime.UtcNow.AddHours(-6);

        contenedor.Column(columna =>
        {
            columna.Spacing(5);

            columna.Item()
                .Text("Reporte general de operaciones")
                .FontSize(20)
                .Bold()
                .FontColor(Cafe);

            columna.Item()
                .Text(
                    $"Periodo: {reporte.FechaInicio:dd/MM/yyyy}" +
                    $" al {reporte.FechaFin:dd/MM/yyyy}");

            columna.Item()
                .Text($"Generado por: {administrador}");

            columna.Item()
                .Text(
                    $"Fecha de generación: " +
                    $"{fechaGeneracion:dd/MM/yyyy HH:mm}");

            columna.Item()
                .Text("Moneda: pesos mexicanos (MXN)")
                .FontSize(9);

            columna.Item()
                .PaddingTop(5)
                .LineHorizontal(1)
                .LineColor(Beige);
        });
    }

    // Indicadores generales
    private void CrearResumen(
        IContainer contenedor,
        ReporteGeneralDto reporte)
    {
        contenedor.Column(columna =>
        {
            columna.Spacing(8);

            columna.Item()
                .Element(TituloSeccion)
                .Text("01. Resumen general");

            columna.Item().Row(fila =>
            {
                fila.Spacing(8);

                fila.RelativeItem().Element(c =>
                    CrearIndicador(
                        c,
                        "Ingresos totales",
                        Moneda(reporte.TotalIngresos)));

                fila.RelativeItem().Element(c =>
                    CrearIndicador(
                        c,
                        "Ventas realizadas",
                        reporte.TotalVentas.ToString()));
            });

            columna.Item().Row(fila =>
            {
                fila.Spacing(8);

                fila.RelativeItem().Element(c =>
                    CrearIndicador(
                        c,
                        "Pedidos registrados",
                        reporte.TotalPedidos.ToString()));

                fila.RelativeItem().Element(c =>
                    CrearIndicador(
                        c,
                        "Productos vendidos",
                        reporte.TotalProductosVendidos
                            .ToString()));
            });

            columna.Item().Row(fila =>
            {
                fila.Spacing(8);

                fila.RelativeItem().Element(c =>
                    CrearIndicador(
                        c,
                        "Promedio por venta",
                        Moneda(reporte.PromedioPorVenta)));

                fila.RelativeItem().Element(c =>
                    CrearIndicador(
                        c,
                        "Insumos con stock bajo",
                        reporte.TotalInsumosStockBajo
                            .ToString()));
            });
        });
    }

    private void CrearIndicador(
        IContainer contenedor,
        string titulo,
        string valor)
    {
        contenedor
            .Background(Crema)
            .Border(1)
            .BorderColor(Beige)
            .Padding(12)
            .Column(columna =>
            {
                columna.Item()
                    .Text(titulo)
                    .FontSize(10);

                columna.Item()
                    .PaddingTop(5)
                    .Text(valor)
                    .FontSize(19)
                    .Bold()
                    .FontColor(Cafe);
            });
    }

    // Gráfica de ingresos
    private void CrearGraficaIngresos(
        IContainer contenedor,
        ReporteGeneralDto reporte)
    {
        contenedor.Column(columna =>
        {
            columna.Spacing(8);

            columna.Item()
                .Element(TituloSeccion)
                .Text("02. Ingresos por día");

            var dias = reporte.VentasPorDia
                .Where(v => v.TotalIngresos > 0)
                .OrderBy(v => v.Fecha)
                .ToList();

            if (dias.Count == 0)
            {
                columna.Item()
                    .Text("No se registraron ventas en el periodo.");

                return;
            }

            decimal maximo =
                dias.Max(v => v.TotalIngresos);

            foreach (var dia in dias)
            {
                columna.Item()
                    .ShowEntire()
                    .Column(elemento =>
                    {
                        elemento.Spacing(4);

                        elemento.Item().Row(fila =>
                        {
                            fila.RelativeItem()
                                .Text(
                                    $"{dia.Fecha:dd/MM/yyyy} - " +
                                    $"{dia.CantidadVentas} ventas");

                            fila.ConstantItem(100)
                                .AlignRight()
                                .Text(Moneda(dia.TotalIngresos))
                                .Bold();
                        });

                        elemento.Item().Element(c =>
                            CrearBarra(
                                c,
                                dia.TotalIngresos,
                                maximo,
                                Cafe));
                    });
            }
        });
    }

    // Métodos de pago
    private void CrearMetodosPago(
        IContainer contenedor,
        ReporteGeneralDto reporte)
    {
        contenedor.Column(columna =>
        {
            columna.Spacing(8);

            columna.Item()
                .Element(TituloSeccion)
                .Text("03. Métodos de pago");

            if (reporte.VentasPorMetodo.Count == 0)
            {
                columna.Item()
                    .Text("No hay métodos de pago registrados.");

                return;
            }

            foreach (var metodo in reporte.VentasPorMetodo)
            {
                columna.Item()
                    .ShowEntire()
                    .Column(elemento =>
                    {
                        elemento.Spacing(4);

                        elemento.Item().Row(fila =>
                        {
                            fila.RelativeItem()
                                .Text(metodo.MetodoPago)
                                .Bold();

                            fila.ConstantItem(100)
                                .AlignRight()
                                .Text(
                                    $"{metodo.Porcentaje:0.##}%");
                        });

                        elemento.Item().Element(c =>
                            CrearBarra(
                                c,
                                metodo.Porcentaje,
                                100,
                                ObtenerColorMetodo(
                                    metodo.MetodoPago)));

                        elemento.Item()
                            .Text(
                                $"{metodo.CantidadVentas} ventas | " +
                                $"{Moneda(metodo.TotalIngresos)}")
                            .FontSize(9);
                    });
            }

            columna.Item().Table(tabla =>
            {
                tabla.ColumnsDefinition(columnas =>
                {
                    columnas.RelativeColumn(2);

                    columnas.RelativeColumn();

                    columnas.RelativeColumn();

                    columnas.RelativeColumn(2);
                });

                tabla.Header(encabezado =>
                {
                    encabezado.Cell()
                        .Element(CeldaEncabezado)
                        .Text("Método");

                    encabezado.Cell()
                        .Element(CeldaEncabezado)
                        .Text("Ventas");

                    encabezado.Cell()
                        .Element(CeldaEncabezado)
                        .Text("%");

                    encabezado.Cell()
                        .Element(CeldaEncabezado)
                        .Text("Ingresos");
                });

                foreach (var metodo in reporte.VentasPorMetodo)
                {
                    tabla.Cell()
                        .Element(CeldaContenido)
                        .Text(metodo.MetodoPago);

                    tabla.Cell()
                        .Element(CeldaContenido)
                        .Text(metodo.CantidadVentas.ToString());

                    tabla.Cell()
                        .Element(CeldaContenido)
                        .Text($"{metodo.Porcentaje:0.##}%");

                    tabla.Cell()
                        .Element(CeldaContenido)
                        .Text(Moneda(metodo.TotalIngresos));
                }
            });
        });
    }

    // Productos más vendidos
    private void CrearProductosVendidos(
        IContainer contenedor,
        ReporteGeneralDto reporte)
    {
        contenedor.Column(columna =>
        {
            columna.Spacing(8);

            columna.Item()
                .Element(TituloSeccion)
                .Text("04. Productos más vendidos");

            if (reporte.ProductosMasVendidos.Count == 0)
            {
                columna.Item()
                    .Text("No hay productos vendidos en el periodo.");

                return;
            }

            int maximo = reporte.ProductosMasVendidos
                .Max(p => p.CantidadVendida);

            foreach (var producto in reporte.ProductosMasVendidos)
            {
                columna.Item()
                    .ShowEntire()
                    .Column(elemento =>
                    {
                        elemento.Spacing(4);

                        elemento.Item().Row(fila =>
                        {
                            fila.RelativeItem()
                                .Text(producto.NombreProducto);

                            fila.ConstantItem(100)
                                .AlignRight()
                                .Text(
                                    $"{producto.CantidadVendida} unidades");
                        });

                        elemento.Item().Element(c =>
                            CrearBarra(
                                c,
                                producto.CantidadVendida,
                                maximo,
                                "#B89570"));
                    });
            }

            columna.Item().Table(tabla =>
            {
                tabla.ColumnsDefinition(columnas =>
                {
                    columnas.RelativeColumn(3);

                    columnas.RelativeColumn();

                    columnas.RelativeColumn(2);
                });

                tabla.Header(encabezado =>
                {
                    encabezado.Cell()
                        .Element(CeldaEncabezado)
                        .Text("Producto");

                    encabezado.Cell()
                        .Element(CeldaEncabezado)
                        .Text("Cantidad");

                    encabezado.Cell()
                        .Element(CeldaEncabezado)
                        .Text("Ingresos");
                });

                foreach (var producto in reporte.ProductosMasVendidos)
                {
                    tabla.Cell()
                        .Element(CeldaContenido)
                        .Text(producto.NombreProducto);

                    tabla.Cell()
                        .Element(CeldaContenido)
                        .Text(producto.CantidadVendida.ToString());

                    tabla.Cell()
                        .Element(CeldaContenido)
                        .Text(Moneda(producto.TotalIngresos));
                }
            });
        });
    }

    // Actividad de los empleados
    private void CrearActividadEmpleados(
        IContainer contenedor,
        ReporteGeneralDto reporte)
    {
        contenedor.Column(columna =>
        {
            columna.Spacing(8);

            columna.Item()
                .Element(TituloSeccion)
                .Text("05. Actividad de empleados");

            if (reporte.ActividadEmpleados.Count == 0)
            {
                columna.Item()
                    .Text("No hay actividad registrada en el periodo.");

                return;
            }

            columna.Item().Table(tabla =>
            {
                tabla.ColumnsDefinition(columnas =>
                {
                    columnas.RelativeColumn(3);

                    columnas.RelativeColumn(1.5f);

                    columnas.RelativeColumn(1.5f);

                    columnas.RelativeColumn(1.5f);

                    columnas.RelativeColumn(2);
                });

                tabla.Header(encabezado =>
                {
                    encabezado.Cell()
                        .Element(CeldaEncabezado)
                        .Text("Empleado");

                    encabezado.Cell()
                        .Element(CeldaEncabezado)
                        .Text("Registrados");

                    encabezado.Cell()
                        .Element(CeldaEncabezado)
                        .Text("Preparados");

                    encabezado.Cell()
                        .Element(CeldaEncabezado)
                        .Text("Cobrados");

                    encabezado.Cell()
                        .Element(CeldaEncabezado)
                        .Text("Importe");
                });

                foreach (var empleado in reporte.ActividadEmpleados)
                {
                    tabla.Cell()
                        .Element(CeldaContenido)
                        .Text(empleado.NombreCompleto);

                    tabla.Cell()
                        .Element(CeldaContenido)
                        .Text(
                            empleado.PedidosRegistrados.ToString());

                    tabla.Cell()
                        .Element(CeldaContenido)
                        .Text(
                            empleado.PedidosPreparados.ToString());

                    tabla.Cell()
                        .Element(CeldaContenido)
                        .Text(
                            empleado.VentasRealizadas.ToString());

                    tabla.Cell()
                        .Element(CeldaContenido)
                        .Text(Moneda(empleado.TotalVentas));
                }
            });

            columna.Item()
                .Text(
                    "Los registros sin responsable corresponden " +
                    "a operaciones sin identificación de empleado.")
                .FontSize(9);
        });
    }

    // Alertas del inventario
    private void CrearAlertasInventario(
        IContainer contenedor,
        ReporteGeneralDto reporte)
    {
        contenedor.Column(columna =>
        {
            columna.Spacing(8);

            columna.Item()
                .Element(TituloSeccion)
                .Text("06. Alertas de inventario");

            columna.Item()
                .Text(
                    "Existencias actuales al momento de la consulta.")
                .FontSize(9);

            if (reporte.InsumosStockBajo.Count == 0)
            {
                columna.Item()
                    .Background(Crema)
                    .Padding(12)
                    .Text(
                        "No hay insumos con existencias bajas.")
                    .FontColor(Verde)
                    .Bold();

                return;
            }

            columna.Item()
                .Text(
                    $"Hay {reporte.TotalInsumosStockBajo} " +
                    "insumos que requieren atención.")
                .FontColor(Rojo)
                .Bold();

            columna.Item().Table(tabla =>
            {
                tabla.ColumnsDefinition(columnas =>
                {
                    columnas.RelativeColumn(2);

                    columnas.RelativeColumn();

                    columnas.RelativeColumn();

                    columnas.RelativeColumn();

                    columnas.RelativeColumn();
                });

                tabla.Header(encabezado =>
                {
                    encabezado.Cell()
                        .Element(CeldaEncabezado)
                        .Text("Insumo");

                    encabezado.Cell()
                        .Element(CeldaEncabezado)
                        .Text("Unidad");

                    encabezado.Cell()
                        .Element(CeldaEncabezado)
                        .Text("Existencia");

                    encabezado.Cell()
                        .Element(CeldaEncabezado)
                        .Text("Mínimo");

                    encabezado.Cell()
                        .Element(CeldaEncabezado)
                        .Text("Faltante");
                });

                foreach (var insumo in reporte.InsumosStockBajo)
                {
                    tabla.Cell()
                        .Element(CeldaContenido)
                        .Text(insumo.NombreInsumo);

                    tabla.Cell()
                        .Element(CeldaContenido)
                        .Text(insumo.UnidadMedida);

                    tabla.Cell()
                        .Element(CeldaContenido)
                        .Text($"{insumo.Existencia:N3}");

                    tabla.Cell()
                        .Element(CeldaContenido)
                        .Text($"{insumo.StockMinimo:N3}");

                    tabla.Cell()
                        .Element(CeldaContenido)
                        .Text($"{insumo.CantidadFaltante:N3}")
                        .FontColor(Rojo)
                        .Bold();
                }
            });
        });
    }

    // Crear barras proporcionales
    private void CrearBarra(
        IContainer contenedor,
        decimal valor,
        decimal maximo,
        string color)
    {
        float proporcion = maximo > 0
            ? (float)(valor / maximo)
            : 0;

        proporcion = Math.Clamp(
            proporcion, 0f, 1f);

        contenedor.Height(12).Row(fila =>
        {
            if (proporcion > 0)
            {
                fila.RelativeItem(proporcion)
                    .Background(color);
            }

            if (proporcion < 1)
            {
                fila.RelativeItem(1 - proporcion)
                    .Background(Beige);
            }
        });
    }

    private string ObtenerColorMetodo(
        string metodo)
    {
        return metodo switch
        {
            "Efectivo" => Cafe,

            "Tarjeta" => "#B89570",

            "Transferencia" => Verde,

            _ => "#79543C"
        };
    }

    private static IContainer TituloSeccion(
        IContainer contenedor)
    {
        return contenedor
            .PaddingTop(5)
            .PaddingBottom(5)
            .DefaultTextStyle(estilo =>
                estilo.FontSize(15)
                      .Bold()
                      .FontColor(Cafe));
    }

    private static IContainer CeldaEncabezado(
        IContainer contenedor)
    {
        return contenedor
            .Background(Cafe)
            .Padding(7)
            .DefaultTextStyle(estilo =>
                estilo.Bold()
                      .FontSize(9)
                      .FontColor(Colors.White));
    }

    private static IContainer CeldaContenido(
        IContainer contenedor)
    {
        return contenedor
            .BorderBottom(1)
            .BorderColor(Beige)
            .Padding(7)
            .DefaultTextStyle(estilo =>
                estilo.FontSize(9));
    }

    private string Moneda(decimal cantidad)
    {
        return cantidad.ToString(
            "C2", _cultura);
    }

    // Pie de página y numeración
    private void CrearPiePagina(
        IContainer contenedor)
    {
        contenedor.Column(columna =>
        {
            columna.Item()
                .LineHorizontal(1)
                .LineColor(Cafe);

            columna.Item()
                .PaddingTop(8)
                .Row(fila =>
                {
                    fila.RelativeItem()
                        .Text("Diamond | Reporte administrativo")
                        .FontSize(9)
                        .FontColor(Cafe);

                    fila.RelativeItem()
                        .AlignRight()
                        .Text(texto =>
                        {
                            texto.Span("Página ");

                            texto.CurrentPageNumber();

                            texto.Span(" de ");

                            texto.TotalPages();
                        });
                });
        });
    }
}
