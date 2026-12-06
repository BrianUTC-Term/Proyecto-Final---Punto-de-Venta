using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Drawing.Text;
using System.IO.Compression;
using System.Security;
using System.Text;
using WinFormsApp1.Modelos;

namespace WinFormsApp1.Formularios
{
    // Exporta las facturas a Excel (.xlsx) y el listado de facturas a PDF
    internal static class ExportadorFacturas
    {
        // ---------------------------------------------------------------
        // Excel
        // ---------------------------------------------------------------

        // Estilos de celda definidos en styles.xml
        private const int Normal = 0;
        private const int Negrita = 1;
        private const int Moneda = 2;
        private const int MonedaNegrita = 3;

        // Exporta una factura individual a Excel
        public static void ExcelFactura(VentaCabecera factura, string ruta)
        {
            var filas = new List<object?[]>
            {
                new object?[] { Celda("TechStore - Factura", Negrita) },
                new object?[] { Celda("N° Factura", Negrita), Celda(FrmFactura.Numero(factura.Id)) },
                new object?[] { Celda("Fecha", Negrita), Celda(factura.Fecha.ToString("dd/MM/yyyy HH:mm")) },
                new object?[] { Celda("Cliente", Negrita), Celda(factura.ClienteNombre) },
                new object?[] { },
                new object?[] { Celda("Producto", Negrita), Celda("Cantidad", Negrita), Celda("Precio unitario", Negrita), Celda("Subtotal", Negrita) }
            };

            foreach (var d in factura.Detalles)
            {
                filas.Add(new object?[]
                {
                    Celda(d.ProductoNombre),
                    Celda(d.Cantidad),
                    Celda(d.PrecioUnitario, Moneda),
                    Celda(d.Subtotal, Moneda)
                });
            }

            filas.Add(new object?[] { });
            filas.Add(new object?[] { null, null, Celda("TOTAL", Negrita), Celda(factura.Total, MonedaNegrita) });

            EscribirXlsx(ruta, "Factura " + FrmFactura.Numero(factura.Id), filas, new[] { 40, 12, 18, 18 });
        }

        // Exporta el listado de facturas a Excel
        public static void ExcelListado(List<VentaCabecera> ventas, string ruta)
        {
            var filas = new List<object?[]>
            {
                new object?[] { Celda("TechStore - Listado de facturas", Negrita) },
                new object?[] { Celda("Generado: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm")) },
                new object?[] { },
                new object?[] { Celda("N° Factura", Negrita), Celda("Fecha", Negrita), Celda("Cliente", Negrita), Celda("Total", Negrita) }
            };

            foreach (var v in ventas)
            {
                filas.Add(new object?[]
                {
                    Celda(FrmFactura.Numero(v.Id)),
                    Celda(v.Fecha.ToString("dd/MM/yyyy HH:mm")),
                    Celda(v.ClienteNombre),
                    Celda(v.Total, Moneda)
                });
            }

            filas.Add(new object?[] { });
            filas.Add(new object?[] { null, null, Celda("TOTAL GENERAL", Negrita), Celda(ventas.Sum(v => v.Total), MonedaNegrita) });

            EscribirXlsx(ruta, "Facturas", filas, new[] { 14, 20, 40, 18 });
        }

        // Valor de una celda con su estilo
        private sealed record CeldaExcel(object Valor, int Estilo);

        private static CeldaExcel Celda(object valor, int estilo = Normal) => new(valor, estilo);

        // Arma el archivo .xlsx (es un zip con archivos XML) sin librerias externas
        private static void EscribirXlsx(string ruta, string nombreHoja, List<object?[]> filas, int[] anchos)
        {
            if (File.Exists(ruta))
                File.Delete(ruta);

            using var zip = ZipFile.Open(ruta, ZipArchiveMode.Create);

            Agregar(zip, "[Content_Types].xml",
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">" +
                "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>" +
                "<Default Extension=\"xml\" ContentType=\"application/xml\"/>" +
                "<Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/>" +
                "<Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>" +
                "<Override PartName=\"/xl/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/>" +
                "</Types>");

            Agregar(zip, "_rels/.rels",
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
                "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/>" +
                "</Relationships>");

            Agregar(zip, "xl/workbook.xml",
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                "<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">" +
                "<sheets><sheet name=\"" + Escapar(nombreHoja) + "\" sheetId=\"1\" r:id=\"rId1\"/></sheets>" +
                "</workbook>");

            Agregar(zip, "xl/_rels/workbook.xml.rels",
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
                "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet1.xml\"/>" +
                "<Relationship Id=\"rId2\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" Target=\"styles.xml\"/>" +
                "</Relationships>");

            // Estilos: 0 normal, 1 negrita, 2 moneda, 3 moneda en negrita
            Agregar(zip, "xl/styles.xml",
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                "<styleSheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">" +
                "<numFmts count=\"1\"><numFmt numFmtId=\"164\" formatCode=\"&quot;₡ &quot;#,##0.00\"/></numFmts>" +
                "<fonts count=\"2\"><font><sz val=\"11\"/><name val=\"Calibri\"/></font><font><b/><sz val=\"11\"/><name val=\"Calibri\"/></font></fonts>" +
                "<fills count=\"2\"><fill><patternFill patternType=\"none\"/></fill><fill><patternFill patternType=\"gray125\"/></fill></fills>" +
                "<borders count=\"1\"><border><left/><right/><top/><bottom/><diagonal/></border></borders>" +
                "<cellStyleXfs count=\"1\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\"/></cellStyleXfs>" +
                "<cellXfs count=\"4\">" +
                "<xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\"/>" +
                "<xf numFmtId=\"0\" fontId=\"1\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyFont=\"1\"/>" +
                "<xf numFmtId=\"164\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\"/>" +
                "<xf numFmtId=\"164\" fontId=\"1\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyFont=\"1\" applyNumberFormat=\"1\"/>" +
                "</cellXfs>" +
                "<cellStyles count=\"1\"><cellStyle name=\"Normal\" xfId=\"0\" builtinId=\"0\"/></cellStyles>" +
                "</styleSheet>");

            // Hoja con los datos
            var hoja = new StringBuilder();
            hoja.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            hoja.Append("<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">");

            hoja.Append("<cols>");
            for (int c = 0; c < anchos.Length; c++)
                hoja.Append($"<col min=\"{c + 1}\" max=\"{c + 1}\" width=\"{anchos[c]}\" customWidth=\"1\"/>");
            hoja.Append("</cols>");

            hoja.Append("<sheetData>");
            for (int f = 0; f < filas.Count; f++)
            {
                int numFila = f + 1;
                hoja.Append($"<row r=\"{numFila}\">");

                for (int c = 0; c < filas[f].Length; c++)
                {
                    if (filas[f][c] is not CeldaExcel celda)
                        continue;

                    string referencia = $"{(char)('A' + c)}{numFila}";

                    if (celda.Valor is decimal or int or double)
                    {
                        string numero = Convert.ToString(celda.Valor, System.Globalization.CultureInfo.InvariantCulture)!;
                        hoja.Append($"<c r=\"{referencia}\" s=\"{celda.Estilo}\"><v>{numero}</v></c>");
                    }
                    else
                    {
                        hoja.Append($"<c r=\"{referencia}\" s=\"{celda.Estilo}\" t=\"inlineStr\"><is><t>{Escapar(celda.Valor.ToString() ?? "")}</t></is></c>");
                    }
                }

                hoja.Append("</row>");
            }
            hoja.Append("</sheetData>");
            hoja.Append("</worksheet>");

            Agregar(zip, "xl/worksheets/sheet1.xml", hoja.ToString());
        }

        private static void Agregar(ZipArchive zip, string nombre, string contenido)
        {
            var entrada = zip.CreateEntry(nombre);
            using var escritor = new StreamWriter(entrada.Open(), new UTF8Encoding(false));
            escritor.Write(contenido);
        }

        private static string Escapar(string texto) => SecurityElement.Escape(texto) ?? "";

        // ---------------------------------------------------------------
        // PDF del listado (misma impresora que usa FrmFactura)
        // ---------------------------------------------------------------

        public static void PdfListado(List<VentaCabecera> ventas, string ruta)
        {
            var ajustes = new PrinterSettings
            {
                PrinterName = "Microsoft Print to PDF",
                PrintToFile = true,
                PrintFileName = ruta
            };

            if (!ajustes.IsValid)
                throw new InvalidOperationException("No se encontró la impresora \"Microsoft Print to PDF\" en este equipo.");

            int filaActual = 0;
            using var doc = new PrintDocument { PrinterSettings = ajustes };
            doc.DefaultPageSettings.Margins = new Margins(50, 50, 50, 50);
            doc.BeginPrint += (s, e) => filaActual = 0;
            doc.PrintPage += (s, e) => filaActual = DibujarPaginaListado(e, ventas, filaActual);
            doc.Print();
        }

        // Dibuja una pagina del listado y devuelve la siguiente fila a imprimir
        private static int DibujarPaginaListado(PrintPageEventArgs e, List<VentaCabecera> ventas, int filaActual)
        {
            var g = e.Graphics!;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            float izq = e.MarginBounds.Left;
            float ancho = e.MarginBounds.Width;
            float der = izq + ancho;
            float y = e.MarginBounds.Top;

            using var fTitulo = new Font("Segoe UI", 20, FontStyle.Bold);
            using var fNormal = new Font("Segoe UI", 10);
            using var fNegrita = new Font("Segoe UI", 10, FontStyle.Bold);
            using var fPie = new Font("Segoe UI", 9, FontStyle.Italic);
            using var negro = new SolidBrush(Color.FromArgb(17, 24, 39));
            using var gris = new SolidBrush(Color.FromArgb(107, 114, 128));
            using var blanco = new SolidBrush(Color.White);
            using var azul = new SolidBrush(Color.FromArgb(37, 99, 235));
            using var banda = new SolidBrush(Color.FromArgb(11, 20, 39));
            using var filaClara = new SolidBrush(Color.FromArgb(243, 244, 246));
            using var linea = new Pen(Color.FromArgb(209, 213, 219), 1);

            var derecha = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
            var izquierda = new StringFormat
            {
                Alignment = StringAlignment.Near,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            };

            // Encabezado (solo en la primera pagina)
            if (filaActual == 0)
            {
                float altoBanda = 90;
                g.FillRectangle(banda, izq, y, ancho, altoBanda);

                var logo = Properties.Resources.logo_techstore;
                float altoLogo = altoBanda - 16;
                float anchoLogo = altoLogo * logo.Width / logo.Height;
                g.DrawImage(logo, izq + 12, y + 8, anchoLogo, altoLogo);

                g.DrawString("LISTADO DE FACTURAS", fTitulo, blanco,
                    new RectangleF(izq, y + 10, ancho - 16, 40), derecha);
                g.DrawString($"Generado: {DateTime.Now:dd/MM/yyyy HH:mm}", fNormal, blanco,
                    new RectangleF(izq, y + 52, ancho - 16, 24), derecha);

                y += altoBanda + 20;
            }

            float colFecha = izq + ancho * 0.16f;
            float colCliente = izq + ancho * 0.40f;
            float colTotal = izq + ancho * 0.76f;
            float alto = 28;

            // Encabezado de la tabla
            g.FillRectangle(azul, izq, y, ancho, alto);
            g.DrawString("N° Factura", fNegrita, blanco, new RectangleF(izq + 8, y, colFecha - izq - 8, alto), izquierda);
            g.DrawString("Fecha", fNegrita, blanco, new RectangleF(colFecha, y, colCliente - colFecha, alto), izquierda);
            g.DrawString("Cliente", fNegrita, blanco, new RectangleF(colCliente, y, colTotal - colCliente, alto), izquierda);
            g.DrawString("Total", fNegrita, blanco, new RectangleF(colTotal, y, der - colTotal - 8, alto), derecha);
            y += alto;

            float limite = e.MarginBounds.Bottom - 90;

            while (filaActual < ventas.Count)
            {
                if (y + alto > limite)
                {
                    g.DrawLine(linea, izq, y, der, y);
                    g.DrawString("Continúa en la siguiente página...", fPie, gris,
                        new RectangleF(izq, y + 8, ancho, 24), derecha);
                    e.HasMorePages = true;
                    return filaActual;
                }

                var v = ventas[filaActual];
                if (filaActual % 2 == 1)
                    g.FillRectangle(filaClara, izq, y, ancho, alto);

                g.DrawString(FrmFactura.Numero(v.Id), fNormal, negro, new RectangleF(izq + 8, y, colFecha - izq - 8, alto), izquierda);
                g.DrawString(v.Fecha.ToString("dd/MM/yyyy HH:mm"), fNormal, negro, new RectangleF(colFecha, y, colCliente - colFecha, alto), izquierda);
                g.DrawString(v.ClienteNombre, fNormal, negro, new RectangleF(colCliente, y, colTotal - colCliente - 8, alto), izquierda);
                g.DrawString($"₡ {v.Total:#,##0.00}", fNormal, negro, new RectangleF(colTotal, y, der - colTotal - 8, alto), derecha);

                y += alto;
                filaActual++;
            }

            // Total general al final del listado
            g.DrawLine(linea, izq, y, der, y);
            y += 12;
            g.FillRectangle(banda, der - 300, y, 300, 40);
            g.DrawString("TOTAL GENERAL", fNegrita, blanco, new RectangleF(der - 290, y, 140, 40), izquierda);
            g.DrawString($"₡ {ventas.Sum(x => x.Total):#,##0.00}", fNegrita, blanco, new RectangleF(der - 300, y, 290, 40), derecha);

            g.DrawString($"{ventas.Count} factura(s)", fPie, gris, new RectangleF(izq, y, 300, 40), izquierda);

            var centro = new StringFormat { Alignment = StringAlignment.Center };
            g.DrawString("TechStore - Sistema de ventas", fPie, gris,
                new RectangleF(izq, e.MarginBounds.Bottom - 26, ancho, 22), centro);

            e.HasMorePages = false;
            return filaActual;
        }
    }
}
