
using ClosedXML.Excel;
using Pedidos360.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Pedidos360.Services
{
    public class ExportacionService
    {
        public byte[] GenerarExcel(Pedido pedido)
        {
            using var libro = new XLWorkbook();

            var hoja = libro.Worksheets.Add("Pedido");

            hoja.Cell("A1").Value = "PEDIDOS360";
            hoja.Cell("A1").Style.Font.Bold = true;
            hoja.Cell("A1").Style.Font.FontSize = 18;

            hoja.Cell("A3").Value = "Número de pedido:";
            hoja.Cell("B3").Value = pedido.Id;

            hoja.Cell("A4").Value = "Fecha:";
            hoja.Cell("B4").Value = pedido.Fecha;

            hoja.Cell("B4").Style.DateFormat.Format = "dd/MM/yyyy HH:mm";

            hoja.Cell("A5").Value = "Cliente:";
            hoja.Cell("B5").Value = pedido.Cliente?.Nombre ?? "No disponible";

            hoja.Cell("A6").Value = "Usuario:";
            hoja.Cell("B6").Value = pedido.Usuario?.UserName ?? "No disponible";

            hoja.Cell("A7").Value = "Estado:";
            hoja.Cell("B7").Value = pedido.Estado.ToString();

            hoja.Cell("A9").Value = "Producto";
            hoja.Cell("B9").Value = "Cantidad";
            hoja.Cell("C9").Value = "Precio unitario";
            hoja.Cell("D9").Value = "Descuento";
            hoja.Cell("E9").Value = "Impuesto (%)";
            hoja.Cell("F9").Value = "Total";

            var encabezado = hoja.Range("A9:F9");

            encabezado.Style.Font.Bold = true;
            encabezado.Style.Fill.BackgroundColor =
                XLColor.LightBlue;

            int fila = 10;

            foreach (var detalle in pedido.Detalles)
            {
                hoja.Cell(fila, 1).Value =
                    detalle.Producto?.Nombre ?? "No disponible";

                hoja.Cell(fila, 2).Value = detalle.Cantidad;
                hoja.Cell(fila, 3).Value = detalle.PrecioUnit;
                hoja.Cell(fila, 4).Value = detalle.Descuento;
                hoja.Cell(fila, 5).Value = detalle.ImpuestoPorc;
                hoja.Cell(fila, 6).Value = detalle.TotalLinea;

                fila++;
            }

            fila += 1;

            hoja.Cell(fila, 5).Value = "Subtotal:";
            hoja.Cell(fila, 6).Value = pedido.Subtotal;

            fila++;

            hoja.Cell(fila, 5).Value = "Impuestos:";
            hoja.Cell(fila, 6).Value = pedido.Impuestos;

            fila++;

            hoja.Cell(fila, 5).Value = "TOTAL:";
            hoja.Cell(fila, 6).Value = pedido.Total;

            hoja.Cell(fila, 5).Style.Font.Bold = true;
            hoja.Cell(fila, 6).Style.Font.Bold = true;
            hoja.Cell(fila, 6).Style.Font.Strikethrough = false;
            hoja.Cell(fila, 6).Style.Font.Italic = false;
            hoja.Cell(fila, 6).Style.Font.Underline = XLFontUnderlineValues.None;

            hoja.Range("C10:D" + (fila - 3))
                .Style.NumberFormat.Format = "₡#,##0.00";

            hoja.Range("F10:F" + fila)
                .Style.NumberFormat.Format = "₡#,##0.00";

            hoja.Columns().AdjustToContents();

            using var memoria = new MemoryStream();

            libro.SaveAs(memoria);

            return memoria.ToArray();
        }
        public byte[] GenerarPdf(Pedido pedido)
        {
            var documento = Document.Create(contenedor =>
            {
                contenedor.Page(pagina =>
                {
                    pagina.Size(PageSizes.A4);
                    pagina.Margin(30);
                    pagina.DefaultTextStyle(x => x.FontSize(10));

                    pagina.Header()
                        .Column(columna =>
                        {
                            columna.Item()
                                .Text("PEDIDOS360")
                                .FontSize(22)
                                .Bold()
                                .FontColor(Colors.Blue.Medium);

                            columna.Item()
                                .Text($"Detalle del pedido #{pedido.Id}")
                                .FontSize(14)
                                .Bold();
                        });

                    pagina.Content().Column(columna =>
                    {
                        columna.Spacing(10);

                        columna.Item().Text($"Fecha: {pedido.Fecha:dd/MM/yyyy HH:mm}");
                        columna.Item().Text($"Cliente: {pedido.Cliente?.Nombre ?? "No disponible"}");
                        columna.Item().Text($"Usuario: {pedido.Usuario?.UserName ?? "No disponible"}");
                        columna.Item().Text($"Estado: {pedido.Estado}");

                        columna.Item().PaddingTop(10).Table(tabla =>
                        {
                            tabla.ColumnsDefinition(columnas =>
                            {
                                columnas.RelativeColumn(3);
                                columnas.RelativeColumn(1);
                                columnas.RelativeColumn(1.5f);
                                columnas.RelativeColumn(1.5f);
                            });

                            tabla.Header(encabezado =>
                            {
                                encabezado.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Producto").Bold();
                                encabezado.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Cantidad").Bold();
                                encabezado.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Precio").Bold();
                                encabezado.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Total").Bold();
                            });

                            foreach (var detalle in pedido.Detalles)
                            {
                                tabla.Cell().Padding(5).Text(detalle.Producto?.Nombre ?? "No disponible");
                                tabla.Cell().Padding(5).Text(detalle.Cantidad.ToString());
                                tabla.Cell().Padding(5).Text($"₡{detalle.PrecioUnit:N2}");
                                tabla.Cell().Padding(5).Text($"₡{detalle.TotalLinea:N2}");
                            }
                        });

                        columna.Item().PaddingTop(15).AlignRight().Column(totales =>
                        {
                            totales.Item().Text($"Subtotal: ₡{pedido.Subtotal:N2}");
                            totales.Item().Text($"Impuestos: ₡{pedido.Impuestos:N2}");

                            totales.Item()
                                .Text($"TOTAL: ₡{pedido.Total:N2}")
                                .Bold()
                                .FontSize(14);
                        });
                    });

                    pagina.Footer()
                        .AlignCenter()
                        .Text("Pedidos360 - Reporte de pedido");
                });
            });

            return documento.GeneratePdf();
        }
    }
    }

