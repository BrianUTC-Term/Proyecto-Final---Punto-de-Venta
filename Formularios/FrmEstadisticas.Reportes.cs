using WinFormsApp1.Modelos;
using WinFormsApp1.Negocio;

namespace WinFormsApp1.Formularios
{
    // Opciones de reporte sobre el listado de facturas (boton "Ventas"):
    // abrir la factura seleccionada y descargar el listado en PDF o Excel
    public partial class FrmEstadisticas
    {
        private readonly Button btnVerFactura = new();
        private readonly Button btnListaPdf = new();
        private readonly Button btnListaExcel = new();

        // Agrega los botones debajo de la lista de resultados
        private void AgreganBotonesReporte()
        {
            int separacion = 8;
            int anchoBoton = (lstResultados.Width - separacion * 2) / 3;
            int y = lstResultados.Bottom + 10;

            ConfiguraBotonReporte(btnVerFactura, "Ver factura", lstResultados.Left, y, anchoBoton);
            ConfiguraBotonReporte(btnListaPdf, "Lista a PDF", lstResultados.Left + anchoBoton + separacion, y, anchoBoton);
            ConfiguraBotonReporte(btnListaExcel, "Lista a Excel", lstResultados.Left + (anchoBoton + separacion) * 2, y, anchoBoton);

            btnVerFactura.Click += (s, e) => AbrenFacturaSeleccionada();
            btnListaPdf.Click += (s, e) => DescarganListado(pdf: true);
            btnListaExcel.Click += (s, e) => DescarganListado(pdf: false);

            // Doble clic sobre una factura de la lista tambien la abre
            lstResultados.DoubleClick += (s, e) => AbrenFacturaSeleccionada();
        }

        private void ConfiguraBotonReporte(Button boton, string texto, int x, int y, int ancho)
        {
            ConfigurarBoton(boton);
            boton.Text = texto;
            boton.Location = new Point(x, y);
            boton.Size = new Size(ancho, btnCerrar.Height);
            Controls.Add(boton);
        }

        // Abre la factura seleccionada en el listado de "Ventas"
        private void AbrenFacturaSeleccionada()
        {
            if (lblResultado.Text != "Ventas" || lstResultados.SelectedItem == null)
            {
                MessageBox.Show(
                    "Presione \"Ventas\" y seleccione una factura de la lista.",
                    "Reportes",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            // Cada linea empieza con el numero de factura: "0001 | fecha | cliente | total"
            string texto = lstResultados.SelectedItem.ToString() ?? "";
            if (!int.TryParse(texto.Split('|')[0].Trim(), out int ventaId))
                return;

            FrmFactura.Muestran(this, ventaId);
        }

        // Descarga el listado completo de facturas en PDF o Excel
        private void DescarganListado(bool pdf)
        {
            List<VentaCabecera> ventas;
            try
            {
                ventas = VentaNegocio.ObtenerVentasConCliente()
                    .OrderBy(v => v.Id)
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar las facturas: " + ex.Message, "Reportes",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (ventas.Count == 0)
            {
                MessageBox.Show("Todavía no hay facturas. Realiza una venta primero.", "Reportes",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialogo = new SaveFileDialog
            {
                Filter = pdf ? "Archivo PDF (*.pdf)|*.pdf" : "Libro de Excel (*.xlsx)|*.xlsx",
                FileName = $"Listado de facturas {DateTime.Now:yyyy-MM-dd}" + (pdf ? ".pdf" : ".xlsx"),
                DefaultExt = pdf ? "pdf" : "xlsx"
            };

            if (dialogo.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                if (pdf)
                    ExportadorFacturas.PdfListado(ventas, dialogo.FileName);
                else
                    ExportadorFacturas.ExcelListado(ventas, dialogo.FileName);

                MessageBox.Show("Listado guardado correctamente.", "Reportes",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo guardar el listado: " + ex.Message, "Reportes",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
