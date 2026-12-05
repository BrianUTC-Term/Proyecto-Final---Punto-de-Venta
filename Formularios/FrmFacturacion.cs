using WinFormsApp1.Modelos;
using WinFormsApp1.Negocio;

namespace WinFormsApp1.Formularios
{
    // Punto de venta: seleccionar cliente, armar el carrito y finalizar la venta
    public partial class FrmFacturacion : Form
    {
        // Lineas del carrito de la venta actual.
        private readonly List<VentaDetalle> detalles = new();

        public FrmFacturacion()
        {
            InitializeComponent();

            // Aplica automaticamente el diseño visual del menu principal
            ConfigurarDiseno();
        }


        // Metodo encargado de cambiar el diseño del formulario y sus botones
        private void ConfigurarDiseno()
        {
            // Fondo y fuente general.
            this.BackColor = Color.FromArgb(17, 24, 39);
            this.Font = new Font("Segoe UI", 9);

            // Configuración de la ventana.
            this.Text = "Punto de venta - TechStore";
            this.ClientSize = new Size(684, 474);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            // Estilo de las etiquetas
            lblBuscar.ForeColor = Color.FromArgb(249, 250, 251);
            lblProducto.ForeColor = Color.FromArgb(249, 250, 251);
            lblCantidad.ForeColor = Color.FromArgb(249, 250, 251);

            lblCarrito.ForeColor = Color.FromArgb(249, 250, 251);
            lblCarrito.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Estilo de las listas desplegables
            cboCliente.Font = new Font("Segoe UI", 9);
            cboProducto.Font = new Font("Segoe UI", 9);

            cboCliente.BackColor = Color.FromArgb(55, 65, 81);
            cboCliente.ForeColor = Color.White;

            cboProducto.BackColor = Color.FromArgb(55, 65, 81);
            cboProducto.ForeColor = Color.White;

            cboCliente.BackColor = Color.FromArgb(55, 65, 81);
            cboProducto.BackColor = Color.FromArgb(55, 65, 81);

            // Estilo del campo de búsqueda
            txtBuscar.Font = new Font("Segoe UI", 9);
            txtBuscar.BackColor = Color.FromArgb(55, 65, 81);
            txtBuscar.ForeColor = Color.White;

            txtBuscar.Font = new Font("Segoe UI", 9);
            txtBuscar.BackColor = Color.FromArgb(55, 65, 81);

            // Estilo del campo de cantidad
            nudCantidad.Font = new Font("Segoe UI", 9);
            nudCantidad.BackColor = Color.FromArgb(55, 65, 81);
            nudCantidad.ForeColor = Color.White;

            nudCantidad.BackColor = Color.FromArgb(55, 65, 81);

            // Aplica el mismo diseño a todos los botones.
            ConfigurarBoton(btnNuevoCliente);
            ConfigurarBoton(btnBuscar);
            ConfigurarBoton(btnAgregar);
            ConfigurarBoton(btnQuitar);
            ConfigurarBoton(btnFinalizar);
            ConfigurarBoton(btnCancelar);

            // Configuración visual de la tabla del carrito
            dgvCarrito.BackgroundColor = Color.FromArgb(31, 41, 55);
            dgvCarrito.BorderStyle = BorderStyle.FixedSingle;
            dgvCarrito.GridColor = Color.FromArgb(75, 85, 99);

            // Estilo de los encabezados
            dgvCarrito.EnableHeadersVisualStyles = false;
            dgvCarrito.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(37, 99, 235);
            dgvCarrito.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(249, 250, 251);
            dgvCarrito.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);
            dgvCarrito.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            dgvCarrito.ColumnHeadersHeight = 35;

            // Estilo del contenido de las filas.
            dgvCarrito.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dgvCarrito.DefaultCellStyle.ForeColor =
                Color.FromArgb(249, 250, 251);
            dgvCarrito.DefaultCellStyle.BackColor = Color.FromArgb(31, 41, 55);

            // Color de la fila seleccionada
            dgvCarrito.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(56, 189, 248);
            dgvCarrito.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(17, 24, 39);

            // Alterna el color de las filas
            dgvCarrito.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(55, 65, 81);

            // Ajusta la altura de las filas.
            dgvCarrito.RowTemplate.Height = 30;

            // Destaca el total de la venta.
            lblTotal.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(56, 189, 248);
        }

        // Configura la apariencia general de los botones.
        private void ConfigurarBoton(Button boton)
        {
            // Color y fuente del botón
            boton.BackColor = Color.FromArgb(37, 99, 235);
            boton.ForeColor = Color.FromArgb(249, 250, 251);
            boton.Font = new Font("Segoe UI", 9, FontStyle.Regular);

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
        }


        private void FrmFacturacion_Load(object sender, EventArgs e)
        {
            CargarClientes();
            CargarProductos();
            MostrarCarrito();
        }

        private void CargarClientes()
        {
            try
            {
                cboCliente.DataSource = ClienteNegocio.ObtenerTodos();
                cboCliente.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar los clientes: " + ex.Message,
                    "Facturación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Carga los productos (todos o los que coinciden con la búsqueda).
        private void CargarProductos()
        {
            try
            {
                cboProducto.DataSource =
                    ProductoNegocio.Buscar(txtBuscar.Text.Trim());

                cboProducto.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar los productos: " + ex.Message,
                    "Facturación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Muestra precio y stock en la lista de productos.
        private void cboProducto_Format(object sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is Producto p)
                e.Value = $"{p.Codigo} - {p.Nombre} - ₡ {p.Precio:#,##0.00} (Stock: {p.Stock})";
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarProductos();
        }

        // Abre el mantenimiento de clientes para registrar uno nuevo.
        private void btnNuevoCliente_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmClientes())
            {
                frm.ShowDialog(this);
            }

            CargarClientes();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (cboProducto.SelectedItem is not Producto producto)
            {
                MessageBox.Show("Seleccione un producto.", "Facturación");
                return;
            }

            int cantidad = (int)nudCantidad.Value;

            // Si el producto ya está en el carrito se suma la cantidad.
            var existente = detalles.FirstOrDefault(
                d => d.ProductoId == producto.Id);

            if (existente != null)
                existente.Cantidad += cantidad;
            else
                detalles.Add(new VentaDetalle
                {
                    ProductoId = producto.Id,
                    ProductoNombre = producto.Nombre,
                    Cantidad = cantidad,
                    PrecioUnitario = producto.Precio
                });

            nudCantidad.Value = 1;

            MostrarCarrito();
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            if (dgvCarrito.CurrentRow?.DataBoundItem is VentaDetalle detalle)
            {
                detalles.Remove(detalle);
                MostrarCarrito();
            }
            else
            {
                MessageBox.Show(
                    "Seleccione un producto del carrito.",
                    "Facturación");
            }
        }

        // Refresca la tabla del carrito y el total.
        private void MostrarCarrito()
        {
            dgvCarrito.DataSource = null;
            dgvCarrito.DataSource = detalles.ToList();

            dgvCarrito.Columns["Id"].Visible = false;
            dgvCarrito.Columns["VentaId"].Visible = false;
            dgvCarrito.Columns["ProductoId"].Visible = false;

            dgvCarrito.Columns["ProductoNombre"].HeaderText = "Producto";
            dgvCarrito.Columns["PrecioUnitario"].HeaderText = "Precio unitario";

            dgvCarrito.Columns["PrecioUnitario"].DefaultCellStyle.Format = "₡ #,##0.00";
            dgvCarrito.Columns["Subtotal"].DefaultCellStyle.Format = "₡ #,##0.00";

            decimal total = detalles.Sum(d => d.Subtotal);

            lblTotal.Text = $"Total: ₡ {total:#,##0.00}";
        }

        private void btnFinalizar_Click(object sender, EventArgs e)
        {
            if (cboCliente.SelectedItem is not Cliente cliente)
            {
                MessageBox.Show(
                    "Debes seleccionar un cliente.",
                    "Facturación");

                return;
            }

            if (detalles.Count == 0)
            {
                MessageBox.Show(
                    "El carrito está vacío.",
                    "Facturación");

                return;
            }

            var venta = new VentaCabecera
            {
                ClienteId = cliente.Id,
                Detalles = detalles.ToList()
            };

            try
            {
                VentaNegocio.Registrar(venta);

                var factura = VentaNegocio.ObtenerFactura(venta.Id);
                string productos = string.Join("\n", factura.Detalles.Select(
                    d => $"  {d.ProductoNombre}   x{d.Cantidad}   ₡ {d.Subtotal:#,##0.00}"));

                MessageBox.Show(
                    $"Fecha: {factura.Fecha:dd/MM/yyyy HH:mm}\n" +
                    $"Cliente: {factura.ClienteNombre}\n\n" +
                    $"Productos vendidos:\n{productos}\n\n" +
                    $"Total: ₡ {factura.Total:#,##0.00}",
                    "Factura",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Se limpia la venta y se recargan los productos (el stock cambió).
                detalles.Clear();
                cboCliente.SelectedIndex = -1;

                CargarProductos();
                MostrarCarrito();

                FrmFactura.Muestran(this, factura.Id);
            }
            catch (NegocioException ex)
            {
                MessageBox.Show(
                    "No se pudo generar la factura: " + ex.Message,
                    "Facturación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al registrar la venta: " + ex.Message,
                    "Facturación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (detalles.Count > 0 &&
                MessageBox.Show(
                    "¿Cancelar la venta actual?",
                    "Facturación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            Close();
        }

        //Evento del clic sobre el logo
        private void picCarrito_Click(object sender, EventArgs e)
        {

        }

        private void grpProducto_Enter(object sender, EventArgs e)
        {

        }

        private void lblCarrito_Click(object sender, EventArgs e)
        {

        }
    }
}
