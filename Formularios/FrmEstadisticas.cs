using WinFormsApp1.Negocio;
using System.Drawing;

namespace WinFormsApp1.Formularios
{
    // Estadisticas: mismas consultas LINQ que MenuEstadisticas de la consola
    public partial class FrmEstadisticas : Form
    {
        private const int UmbralStockBajo = 10;

        public FrmEstadisticas()
        {
            InitializeComponent();

            // Aplica automaticamente el diseño visual
            ConfigurarDiseno();
        }


        // Metodo encargado de cambiar el diseño del formulario y sus botones
        private void ConfigurarDiseno()
        {
            // Fondo y fuente general
            BackColor = Color.FromArgb(17, 24, 39);
            Font = new Font("Segoe UI", 9F);

            // Configuración de la ventana
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;

            // Estilo de las etiquetas
            lblResultado.ForeColor = Color.FromArgb(249, 250, 251);
            lblResultado.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            // Estilo de la lista de resultados
            lstResultados.BackColor = Color.FromArgb(31, 41, 55);
            lstResultados.ForeColor = Color.FromArgb(249, 250, 251);
            lstResultados.Font = new Font("Segoe UI", 10F);
            lstResultados.BorderStyle = BorderStyle.FixedSingle;
            lstResultados.IntegralHeight = false;

            // Aplica el mismo diseño a todos los botones.
            ConfigurarBoton(btnMasVendidos);
            ConfigurarBoton(btnClientesFrecuentes);
            ConfigurarBoton(btnStockBajo);
            ConfigurarBoton(btnCerrar);
        }

        // Configura la apariencia general de los botones.
        private void ConfigurarBoton(Button boton)
        {
            // Color y fuente del botón.
            boton.BackColor = Color.FromArgb(37, 99, 235);
            boton.ForeColor = Color.FromArgb(249, 250, 251);
            boton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            // Quitamos el borde predeterminado
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;

            // Establece el color que aparece al pasar el mouse por encima
            boton.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(56, 189, 248);

            // Cambia el cursor cuando se coloca sobre el boton (mano)
            boton.Cursor = Cursors.Hand;

            // Evita que se utilice el estilo visual predeterminado de Windows
            boton.UseVisualStyleBackColor = false;

            boton.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(29, 78, 216);
        }


        // Ventas: muestra facturas registradas con número, fecha, cliente y total.
        private void btnMasVendidos_Click(object sender, EventArgs e)
        {
            lblResultado.Text = "Ventas";
            lstResultados.Items.Clear();

            try
            {
                var ventas = VentaNegocio.ObtenerVentasConCliente()
                    .OrderBy(v => v.Id)
                    .ToList();

                if (ventas.Count == 0)
                {
                    lstResultados.Items.Add("Aún no hay facturas registradas.");
                    return;
                }
                
                foreach (var venta in ventas)
                {
                    lstResultados.Items.Add(
                    /*$"Factura #{venta.Id:D4} | Fecha: {venta.Fecha:dd/MM/yyyy HH:mm} | Cliente: {venta.ClienteNombre} | Total: ₡ {venta.Total:#,##0.00}");*/
                    $"{venta.Id:D4} | {venta.Fecha:dd/MM/yyyy} | {venta.ClienteNombre} | ₡ {venta.Total:#,##0.00}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Estadísticas",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Clientes mas frecuentes: se agrupan con LINQ las ventas por cliente
        private void btnClientesFrecuentes_Click(object sender, EventArgs e)
        {
            lblResultado.Text = "Clientes más frecuentes";
            lstResultados.Items.Clear();

            try
            {
                var top = VentaNegocio.ObtenerVentasConCliente()
                    .GroupBy(v => v.ClienteNombre)
                    .Select(g => new { Cliente = g.Key, Compras = g.Count() })
                    .OrderByDescending(x => x.Compras)
                    .Take(5)
                    .ToList();

                if (top.Count == 0)
                {
                    lstResultados.Items.Add("Aún no hay ventas registradas.");
                    return;
                }

                foreach (var item in top)
                    lstResultados.Items.Add($"{item.Cliente}: {item.Compras} compra(s)");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Estadísticas",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Productos con stock bajo: alerta para contactar al proveedor
        private void btnStockBajo_Click(object sender, EventArgs e)
        {
            lblResultado.Text = "Productos con stock bajo";
            lstResultados.Items.Clear();

            try
            {
                var bajoStock = ProductoNegocio.ObtenerTodos()
                    .Where(p => p.Stock <= UmbralStockBajo)
                    .OrderBy(p => p.Stock)
                    .ToList();

                if (bajoStock.Count == 0)
                {
                    lstResultados.Items.Add("No hay productos con stock bajo.");
                    return;
                }

                foreach (var p in bajoStock)
                    lstResultados.Items.Add($"{p.Nombre} - Stock: {p.Stock}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Estadísticas",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FrmEstadisticas_Load(object sender, EventArgs e)
        {
            // Botones para abrir facturas y descargar el listado (FrmEstadisticas.Reportes.cs)
            AgreganBotonesReporte();
        }

        //Evento del clic sobre el logo
        private void picEstadistica_Click(object sender, EventArgs e)
        {

        }
    }
}
