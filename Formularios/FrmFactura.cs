using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Drawing.Text;
using WinFormsApp1.Modelos;
using WinFormsApp1.Negocio;

namespace WinFormsApp1.Formularios
{
    public class FrmFactura : Form
    {
        private readonly List<int> ids;
        private int indice;
        private VentaCabecera factura = new();
        private int lineaActual;

        private readonly PrintDocument documento = new();
        private readonly PrintPreviewControl vista = new();
        private readonly Panel pnlSuperior = new();
        private readonly Label lblNumero = new();
        private readonly Button btnAnterior = new();
        private readonly Button btnSiguiente = new();
        private readonly Button btnImprimir = new();
        private readonly Button btnPdf = new();
        private readonly Button btnExcel = new();
        private readonly Button btnCerrar = new();

        private static readonly Color Azul = Color.FromArgb(37, 99, 235);
        private static readonly Color Celeste = Color.FromArgb(56, 189, 248);
        private static readonly Color Oscuro = Color.FromArgb(11, 20, 39);

        public static string Numero(int id) => id.ToString("D4");

        public static void Muestran(IWin32Window padre, int ventaId)
        {
            try
            {
                using var frm = new FrmFactura(ventaId);
                frm.ShowDialog(padre);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "La venta se registró, pero no se pudo mostrar la factura: " + ex.Message,
                    "Factura",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        public FrmFactura(int ventaId)
        {
            ids = VentaNegocio.ObtenerVentasConCliente()
                .Select(v => v.Id)
                .OrderBy(i => i)
                .ToList();

            indice = ids.IndexOf(ventaId);
            if (indice < 0)
            {
                ids.Add(ventaId);
                indice = ids.Count - 1;
            }

            ConstruyenInterfaz();

            documento.DefaultPageSettings.Margins = new Margins(50, 50, 50, 50);
            documento.BeginPrint += (s, e) => lineaActual = 0;
            documento.PrintPage += ImprimenPagina;

            CarganFactura();
        }

        private void ConstruyenInterfaz()
        {
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96F, 96F);

            var area = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1024, 768);
            Text = "Factura - TechStore";
            BackColor = Color.FromArgb(17, 24, 39);
            Font = new Font("Segoe UI", 9);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = true;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(Math.Min(900, area.Width - 60), Math.Min(820, area.Height - 100));
            MinimumSize = new Size(560, 420);

            pnlSuperior.Dock = DockStyle.Top;
            pnlSuperior.Height = 56;
            pnlSuperior.BackColor = Color.FromArgb(17, 24, 39);

            lblNumero.AutoSize = false;
            lblNumero.Location = new Point(12, 0);
            lblNumero.Size = new Size(220, 56);
            lblNumero.TextAlign = ContentAlignment.MiddleLeft;
            lblNumero.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblNumero.ForeColor = Color.FromArgb(56, 189, 248);

            ConfiguranBoton(btnAnterior, "◄ Anterior", 240);
            ConfiguranBoton(btnSiguiente, "Siguiente ►", 350);
            ConfiguranBoton(btnImprimir, "Imprimir", 460);
            ConfiguranBoton(btnPdf, "Guardar PDF", 570);
            ConfiguranBoton(btnExcel, "Guardar Excel", 680);
            ConfiguranBoton(btnCerrar, "Cerrar", 790);

            btnAnterior.Click += (s, e) => Navegan(-1);
            btnSiguiente.Click += (s, e) => Navegan(1);
            btnImprimir.Click += (s, e) => Imprimen();
            btnPdf.Click += (s, e) => GuardanPdf();
            btnExcel.Click += (s, e) => GuardanExcel();
            btnCerrar.Click += (s, e) => Close();

            pnlSuperior.Controls.Add(lblNumero);
            pnlSuperior.Controls.Add(btnAnterior);
            pnlSuperior.Controls.Add(btnSiguiente);
            pnlSuperior.Controls.Add(btnImprimir);
            pnlSuperior.Controls.Add(btnPdf);
            pnlSuperior.Controls.Add(btnExcel);
            pnlSuperior.Controls.Add(btnCerrar);

            vista.Dock = DockStyle.Fill;
            vista.Document = documento;
            vista.AutoZoom = true;
            vista.Columns = 1;
            vista.Rows = 1;
            vista.UseAntiAlias = true;
            vista.BackColor = Color.FromArgb(55, 65, 81);

            Controls.Add(vista);
            Controls.Add(pnlSuperior);

            CancelButton = btnCerrar;
        }

        private static void ConfiguranBoton(Button boton, string texto, int x)
        {
            boton.Text = texto;
            boton.Location = new Point(x, 13);
            boton.Size = new Size(100, 30);
            boton.BackColor = Azul;
            boton.ForeColor = Color.FromArgb(249, 250, 251);
            boton.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.FlatAppearance.MouseOverBackColor = Celeste;
            boton.Cursor = Cursors.Hand;
            boton.UseVisualStyleBackColor = false;
        }

        private void Navegan(int paso)
        {
            int nuevo = indice + paso;
            if (nuevo < 0 || nuevo >= ids.Count)
                return;

            indice = nuevo;
            CarganFactura();
        }

        private void CarganFactura()
        {
            factura = VentaNegocio.ObtenerFactura(ids[indice]);
            if (factura.Id == 0)
                factura.Id = ids[indice];

            lblNumero.Text = $"Factura N° {Numero(factura.Id)}";
            btnAnterior.Enabled = indice > 0;
            btnSiguiente.Enabled = indice < ids.Count - 1;
            vista.InvalidatePreview();
        }

        private void Imprimen()
        {
            try
            {
                using var dialogo = new PrintDialog { Document = documento };
                if (dialogo.ShowDialog(this) == DialogResult.OK)
                    documento.Print();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo imprimir la factura: " + ex.Message,
                    "Factura",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void GuardanPdf()
        {
            using var dialogo = new SaveFileDialog
            {
                Filter = "Archivo PDF (*.pdf)|*.pdf",
                FileName = $"Factura {Numero(factura.Id)}.pdf",
                DefaultExt = "pdf"
            };

            if (dialogo.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                var ajustes = new PrinterSettings
                {
                    PrinterName = "Microsoft Print to PDF",
                    PrintToFile = true,
                    PrintFileName = dialogo.FileName
                };

                if (!ajustes.IsValid)
                {
                    MessageBox.Show(
                        "No se encontró la impresora \"Microsoft Print to PDF\" en este equipo.",
                        "Factura",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                using var doc = new PrintDocument { PrinterSettings = ajustes };
                doc.DefaultPageSettings.Margins = new Margins(50, 50, 50, 50);
                doc.BeginPrint += (s, e) => lineaActual = 0;
                doc.PrintPage += ImprimenPagina;
                doc.Print();

                MessageBox.Show(
                    "Factura guardada correctamente.",
                    "Factura",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo guardar el PDF: " + ex.Message,
                    "Factura",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Guarda la factura actual en un archivo de Excel (.xlsx)
        private void GuardanExcel()
        {
            using var dialogo = new SaveFileDialog
            {
                Filter = "Libro de Excel (*.xlsx)|*.xlsx",
                FileName = $"Factura {Numero(factura.Id)}.xlsx",
                DefaultExt = "xlsx"
            };

            if (dialogo.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                ExportadorFacturas.ExcelFactura(factura, dialogo.FileName);

                MessageBox.Show(
                    "Factura guardada correctamente.",
                    "Factura",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo guardar el Excel: " + ex.Message,
                    "Factura",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ImprimenPagina(object sender, PrintPageEventArgs e)
        {
            var g = e.Graphics!;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            float izq = e.MarginBounds.Left;
            float ancho = e.MarginBounds.Width;
            float der = izq + ancho;
            float y = e.MarginBounds.Top;
            bool primera = lineaActual == 0;

            using var fTitulo = new Font("Segoe UI", 24, FontStyle.Bold);
            using var fNumero = new Font("Segoe UI", 16, FontStyle.Bold);
            using var fNormal = new Font("Segoe UI", 10);
            using var fNegrita = new Font("Segoe UI", 10, FontStyle.Bold);
            using var fTotal = new Font("Segoe UI", 15, FontStyle.Bold);
            using var fPie = new Font("Segoe UI", 9, FontStyle.Italic);
            using var negro = new SolidBrush(Color.FromArgb(17, 24, 39));
            using var gris = new SolidBrush(Color.FromArgb(107, 114, 128));
            using var blanco = new SolidBrush(Color.White);
            using var azul = new SolidBrush(Azul);
            using var banda = new SolidBrush(Oscuro);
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

            if (primera)
            {
                float altoBanda = 110;
                g.FillRectangle(banda, izq, y, ancho, altoBanda);

                var logo = Properties.Resources.logo_techstore;
                float altoLogo = altoBanda - 16;
                float anchoLogo = altoLogo * logo.Width / logo.Height;
                g.DrawImage(logo, izq + 12, y + 8, anchoLogo, altoLogo);

                g.DrawString("FACTURA", fTitulo, blanco,
                    new RectangleF(izq, y + 12, ancho - 16, 45), derecha);
                using var fNumBlanco = new SolidBrush(Celeste);
                g.DrawString($"N° {Numero(factura.Id)}", fNumero, fNumBlanco,
                    new RectangleF(izq, y + 58, ancho - 16, 35), derecha);

                y += altoBanda + 25;

                g.DrawString("Fecha:", fNegrita, negro, izq, y);
                g.DrawString($"{factura.Fecha:dd/MM/yyyy HH:mm}", fNormal, negro, izq + 70, y);
                y += 26;
                g.DrawString("Cliente:", fNegrita, negro, izq, y);
                g.DrawString(factura.ClienteNombre, fNormal, negro, izq + 70, y);
                y += 40;
            }

            float colCant = izq + ancho * 0.50f;
            float colPrecio = izq + ancho * 0.64f;
            float colSub = izq + ancho * 0.82f;
            float alto = 30;

            g.FillRectangle(azul, izq, y, ancho, alto);
            g.DrawString("Producto", fNegrita, blanco,
                new RectangleF(izq + 8, y, colCant - izq - 8, alto), izquierda);
            g.DrawString("Cant.", fNegrita, blanco,
                new RectangleF(colCant, y, colPrecio - colCant - 8, alto), derecha);
            g.DrawString("Precio unit.", fNegrita, blanco,
                new RectangleF(colPrecio, y, colSub - colPrecio - 8, alto), derecha);
            g.DrawString("Subtotal", fNegrita, blanco,
                new RectangleF(colSub, y, der - colSub - 8, alto), derecha);
            y += alto;

            float limite = e.MarginBounds.Bottom - 130;
            var detalles = factura.Detalles;
            bool hayMas = false;

            while (lineaActual < detalles.Count)
            {
                if (y + alto > limite)
                {
                    hayMas = true;
                    break;
                }

                var d = detalles[lineaActual];

                if (lineaActual % 2 == 1)
                    g.FillRectangle(filaClara, izq, y, ancho, alto);

                g.DrawString(d.ProductoNombre, fNormal, negro,
                    new RectangleF(izq + 8, y, colCant - izq - 16, alto), izquierda);
                g.DrawString(d.Cantidad.ToString(), fNormal, negro,
                    new RectangleF(colCant, y, colPrecio - colCant - 8, alto), derecha);
                g.DrawString($"₡ {d.PrecioUnitario:#,##0.00}", fNormal, negro,
                    new RectangleF(colPrecio, y, colSub - colPrecio - 8, alto), derecha);
                g.DrawString($"₡ {d.Subtotal:#,##0.00}", fNormal, negro,
                    new RectangleF(colSub, y, der - colSub - 8, alto), derecha);

                y += alto;
                lineaActual++;
            }

            g.DrawLine(linea, izq, y, der, y);

            if (hayMas)
            {
                g.DrawString("Continúa en la siguiente página...", fPie, gris,
                    new RectangleF(izq, y + 8, ancho, 24), derecha);
                e.HasMorePages = true;
                return;
            }

            y += 18;
            float anchoCaja = 260;
            g.FillRectangle(banda, der - anchoCaja, y, anchoCaja, 48);
            g.DrawString("TOTAL", fNegrita, blanco,
                new RectangleF(der - anchoCaja + 14, y, 90, 48), izquierda);
            g.DrawString($"₡ {factura.Total:#,##0.00}", fTotal, blanco,
                new RectangleF(der - anchoCaja, y, anchoCaja - 14, 48), derecha);

            var centro = new StringFormat { Alignment = StringAlignment.Center };
            g.DrawString("¡Gracias por su compra!", fNegrita, negro,
                new RectangleF(izq, e.MarginBounds.Bottom - 50, ancho, 24), centro);
            g.DrawString("TechStore - Sistema de ventas", fPie, gris,
                new RectangleF(izq, e.MarginBounds.Bottom - 26, ancho, 22), centro);

            e.HasMorePages = false;
        }
    }
}
