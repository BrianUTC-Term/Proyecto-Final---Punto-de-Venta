using WinFormsApp1.Modelos;
using WinFormsApp1.Negocio;

namespace WinFormsApp1.Formularios
{
    // Mantenimiento de productos: listar, buscar, agregar, modificar y eliminar
    public partial class FrmProductos : Form
    {
        // Id del producto seleccionado (0 = producto nuevo)
        private int idSeleccionado = 0;

        public FrmProductos()
        {
            InitializeComponent();

            // Aplica automaticamente el diseño visual del menu principal
            ConfigurarDiseno();
        }

        // Metodo encargado de cambiar el diseño del formulario y sus botones
        private void ConfigurarDiseno()
        {
            // Fondo y fuente general
            this.BackColor = Color.FromArgb(17, 24, 39);
            this.Font = new Font("Segoe UI", 9);

            // Configuración de la ventana
            this.Text = "Gestión de productos - TechStore";
            this.ClientSize = new Size(840, 440);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            // Estilo del texto de búsqueda
            lblBuscar.ForeColor = Color.FromArgb(249, 250, 251);
            lblBuscar.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            txtBuscar.Font = new Font("Segoe UI", 9);
            txtBuscar.BackColor = Color.FromArgb(55, 65, 81);
            txtBuscar.ForeColor = Color.White;

            // Estilo del grupo de datos del producto
            grpDatos.ForeColor = Color.FromArgb(249, 250, 251);
            grpDatos.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            grpDatos.BackColor = Color.FromArgb(31, 41, 55);

            // Estilo de las etiquetas
            lblCodigo.ForeColor = Color.FromArgb(249, 250, 251);
            lblNombre.ForeColor = Color.FromArgb(249, 250, 251);
            lblDescripcion.ForeColor = Color.FromArgb(249, 250, 251);
            lblPrecio.ForeColor = Color.FromArgb(249, 250, 251);
            lblStock.ForeColor = Color.FromArgb(249, 250, 251);

            // Estilo de los campos de texto
            txtCodigo.Font = new Font("Segoe UI", 9);
            txtNombre.Font = new Font("Segoe UI", 9);
            txtDescripcion.Font = new Font("Segoe UI", 9);

            txtCodigo.BackColor = Color.FromArgb(55, 65, 81);
            txtNombre.BackColor = Color.FromArgb(55, 65, 81);
            txtDescripcion.BackColor = Color.FromArgb(55, 65, 81);

            txtCodigo.ForeColor = Color.White;
            txtNombre.ForeColor = Color.White;
            txtDescripcion.ForeColor = Color.White;

            // Estilo de los campos numéricos.
            nudPrecio.Font = new Font("Segoe UI", 9);
            nudStock.Font = new Font("Segoe UI", 9);

            nudPrecio.BackColor = Color.FromArgb(55, 65, 81);
            nudStock.BackColor = Color.FromArgb(55, 65, 81);

            nudPrecio.ForeColor = Color.White;
            nudStock.ForeColor = Color.White;

            nudPrecio.BackColor = Color.FromArgb(55, 65, 81);
            nudStock.BackColor = Color.FromArgb(55, 65, 81);

            // Aplica el mismo diseño a todos los botones.
            ConfigurarBoton(btnBuscar);
            ConfigurarBoton(btnNuevo);
            ConfigurarBoton(btnGuardar);
            ConfigurarBoton(btnEliminar);
            ConfigurarBoton(btnCerrar);

            // Configuración visual de la tabla de productos
            dgvProductos.BackgroundColor = Color.FromArgb(31, 41, 55);
            dgvProductos.BorderStyle = BorderStyle.FixedSingle;
            dgvProductos.GridColor = Color.FromArgb(75, 85, 99);

            // Estilo de los encabezados
            dgvProductos.EnableHeadersVisualStyles = false;
            dgvProductos.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(37, 99, 235);
            dgvProductos.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(249, 250, 251);
            dgvProductos.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);
            dgvProductos.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            dgvProductos.ColumnHeadersHeight = 35;

            // Estilo del contenido de las filas.
            dgvProductos.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dgvProductos.DefaultCellStyle.ForeColor =
                Color.FromArgb(249, 250, 251);
            dgvProductos.DefaultCellStyle.BackColor = Color.FromArgb(31, 41, 55);

            // Color de la fila seleccionada
            dgvProductos.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(56, 189, 248);
            dgvProductos.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(17, 24, 39);

            // Alterna el color de las filas para facilitar la lectura
            dgvProductos.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(55, 65, 81);

            // Ajusta la altura de las filas.
            dgvProductos.RowTemplate.Height = 30;
        }

        // Configura la apariencia general de los botones.
        private void ConfigurarBoton(Button boton)
        {
            // Color y fuente del botón.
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


        private void FrmProductos_Load(object sender, EventArgs e)
        {
            CargarProductos();
        }

        // Carga la tabla con todos los productos o con el resultado de la búsqueda.
        private void CargarProductos()
        {
            try
            {
                dgvProductos.DataSource =
                    ProductoNegocio.Buscar(txtBuscar.Text.Trim());

                dgvProductos.Columns["Precio"].DefaultCellStyle.Format = "₡ #,##0.00";

                dgvProductos.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar los productos: " + ex.Message,
                    "Productos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarProductos();
        }

        // Al seleccionar una fila se pasan los datos a los campos.
        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvProductos.Rows[e.RowIndex].DataBoundItem is Producto p)
            {
                idSeleccionado = p.Id;
                txtCodigo.Text = p.Codigo;
                txtNombre.Text = p.Nombre;
                txtDescripcion.Text = p.Descripcion;

                nudPrecio.Value = Math.Min(
                    Math.Max(p.Precio, nudPrecio.Minimum),
                    nudPrecio.Maximum);

                nudStock.Value = Math.Min(
                    Math.Max(p.Stock, nudStock.Minimum),
                    nudStock.Maximum);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            var producto = new Producto
            {
                Id = idSeleccionado,
                Codigo = txtCodigo.Text.Trim(),
                Nombre = txtNombre.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim(),
                Precio = nudPrecio.Value,
                Stock = (int)nudStock.Value
            };

            try
            {
                if (idSeleccionado == 0)
                {
                    ProductoNegocio.Agregar(producto);
                    MessageBox.Show("Producto agregado.", "Productos");
                }
                else
                {
                    ProductoNegocio.Actualizar(producto);
                    MessageBox.Show("Producto actualizado.", "Productos");
                }

                Limpiar();
                CargarProductos();
            }
            catch (NegocioException ex)
            {
                MessageBox.Show(
                    "Error: " + ex.Message,
                    "Productos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al guardar: " + ex.Message,
                    "Productos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show(
                    "Seleccione un producto de la lista.",
                    "Productos");

                return;
            }

            if (MessageBox.Show(
                "¿Confirmar eliminación?",
                "Productos",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                ProductoNegocio.Eliminar(idSeleccionado);

                MessageBox.Show("Producto eliminado.", "Productos");

                Limpiar();
                CargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo eliminar: " + ex.Message,
                    "Productos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Deja los campos listos para un producto nuevo.
        private void Limpiar()
        {
            idSeleccionado = 0;

            txtCodigo.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();

            nudPrecio.Value = 0;
            nudStock.Value = 0;

            dgvProductos.ClearSelection();

            txtCodigo.Focus();
        }

        //Evento del clic sobre el logo
        private void picEtiqueta_Click(object sender, EventArgs e)
        {

        }
    }
}
