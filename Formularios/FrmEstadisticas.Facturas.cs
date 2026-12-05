using WinFormsApp1.Negocio;

namespace WinFormsApp1.Formularios
{
    public partial class FrmEstadisticas
    {
        private readonly Button btnFacturas = new();

        private void AgreganBotonFacturas()
        {
            ConfigurarBoton(btnFacturas);
            int separacion = btnStockBajo.Top - btnClientesFrecuentes.Bottom;
            btnFacturas.Size = btnStockBajo.Size;
            btnFacturas.Location = new Point(btnStockBajo.Left, btnStockBajo.Bottom + separacion);
            btnFacturas.Text = "Facturas";
            btnFacturas.Click += btnFacturas_Click;
            Controls.Add(btnFacturas);

            picEstadisitica.Top = btnFacturas.Bottom + (btnCerrar.Top - btnFacturas.Bottom - picEstadisitica.Height) / 2;
        }

        private void btnFacturas_Click(object? sender, EventArgs e)
        {
            try
            {
                var ventas = VentaNegocio.ObtenerVentasConCliente();

                if (ventas.Count == 0)
                {
                    MessageBox.Show(
                        "Todavía no hay facturas. Realiza una venta primero.",
                        "Facturas",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                FrmFactura.Muestran(this, ventas.Max(v => v.Id));
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar las facturas: " + ex.Message,
                    "Facturas",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
