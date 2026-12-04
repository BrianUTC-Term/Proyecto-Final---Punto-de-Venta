using WinFormsApp1.Modelos;
using WinFormsApp1.Negocio;

namespace WinFormsApp1.Formularios
{
    // Mantenimiento de clientes: listar, buscar, agregar, modificar y eliminar
    public partial class FrmClientes : Form
    {
        // Id del cliente seleccionado (0 = cliente nuevo)
        private int idSeleccionado = 0;

        public FrmClientes()
        {
            InitializeComponent();

            // Aplica automaticamente el diseño visual
            ConfigurarDiseno();
        }


        // Metodo encargado de cambiar el diseño del formulario y sus botones
        private void ConfigurarDiseno()
        {
            // Fondo y fuente general
            this.BackColor = Color.FromArgb(17, 24, 39);
            this.Font = new Font("Segoe UI", 9);

            // Configuración de la ventana
            this.Text = "Gestión de clientes - TechStore";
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

            // Estilo del grupo de datos del cliente.
            grpDatos.ForeColor = Color.FromArgb(249, 250, 251);
            grpDatos.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            grpDatos.BackColor = Color.FromArgb(31, 41, 55);

            // Estilo de las etiquetas
            lblNombre.ForeColor = Color.FromArgb(249, 250, 251);
            lblTelefono.ForeColor = Color.FromArgb(249, 250, 251);
            lblCorreo.ForeColor = Color.FromArgb(249, 250, 251);

            // Estilo de los campos de texto
            txtNombre.Font = new Font("Segoe UI", 9);
            txtTelefono.Font = new Font("Segoe UI", 9);
            txtCorreo.Font = new Font("Segoe UI", 9);

            txtNombre.BackColor = Color.FromArgb(55, 65, 81);
            txtTelefono.BackColor = Color.FromArgb(55, 65, 81);
            txtCorreo.BackColor = Color.FromArgb(55, 65, 81);

            txtNombre.ForeColor = Color.White;
            txtTelefono.ForeColor = Color.White;
            txtCorreo.ForeColor = Color.White;

            // Aplica el mismo diseño a todos los botones.
            ConfigurarBoton(btnBuscar);
            ConfigurarBoton(btnNuevo);
            ConfigurarBoton(btnGuardar);
            ConfigurarBoton(btnEliminar);
            ConfigurarBoton(btnCerrar);

            // Configuración visual de la tabla de clientes
            dgvClientes.BackgroundColor = Color.FromArgb(31, 41, 55);
            dgvClientes.BorderStyle = BorderStyle.FixedSingle;
            dgvClientes.GridColor = Color.FromArgb(75, 85, 99);

            // Estilo de los encabezados
            dgvClientes.EnableHeadersVisualStyles = false;
            dgvClientes.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(37, 99, 235);
            dgvClientes.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(249, 250, 251);
            dgvClientes.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);
            dgvClientes.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            dgvClientes.ColumnHeadersHeight = 35;

            // Estilo del contenido de las filas.
            dgvClientes.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dgvClientes.DefaultCellStyle.ForeColor =
                Color.FromArgb(249, 250, 251);
            dgvClientes.DefaultCellStyle.BackColor = Color.FromArgb(31, 41, 55);

            // Color de la fila seleccionada
            dgvClientes.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(56, 189, 248);
            dgvClientes.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(17, 24, 39);

            // Alterna el color de las filas para facilitar la lectura
            dgvClientes.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(55, 65, 81);

            // Ajusta la altura de las filas.
            dgvClientes.RowTemplate.Height = 30;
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


        private void FrmClientes_Load(object sender, EventArgs e)
        {
            CargarClientes();
        }

        // Carga la tabla con todos los clientes o con el resultado de la búsqueda.
        private void CargarClientes()
        {
            try
            {
                dgvClientes.DataSource =
                    ClienteNegocio.Buscar(txtBuscar.Text.Trim());

                dgvClientes.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar los clientes: " + ex.Message,
                    "Clientes",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarClientes();
        }

        // Al seleccionar una fila se pasan los datos a los campos.
        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvClientes.Rows[e.RowIndex].DataBoundItem is Cliente c)
            {
                idSeleccionado = c.Id;
                txtNombre.Text = c.Nombre;
                txtTelefono.Text = c.Telefono;
                txtCorreo.Text = c.Correo;
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            var cliente = new Cliente
            {
                Id = idSeleccionado,
                Nombre = txtNombre.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                Correo = txtCorreo.Text.Trim()
            };

            try
            {
                if (idSeleccionado == 0)
                {
                    ClienteNegocio.Agregar(cliente);
                    MessageBox.Show("Cliente agregado.", "Clientes");
                }
                else
                {
                    ClienteNegocio.Actualizar(cliente);
                    MessageBox.Show("Cliente actualizado.", "Clientes");
                }

                Limpiar();
                CargarClientes();
            }
            catch (NegocioException ex)
            {
                MessageBox.Show(
                    "Error: " + ex.Message,
                    "Clientes",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al guardar: " + ex.Message,
                    "Clientes",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show(
                    "Seleccione un cliente de la lista.",
                    "Clientes");

                return;
            }

            if (MessageBox.Show(
                "¿Confirmar eliminación?",
                "Clientes",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                ClienteNegocio.Eliminar(idSeleccionado);

                MessageBox.Show("Cliente eliminado.", "Clientes");

                Limpiar();
                CargarClientes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo eliminar: " + ex.Message,
                    "Clientes",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Deja los campos listos para un cliente nuevo.
        private void Limpiar()
        {
            idSeleccionado = 0;

            txtNombre.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();

            dgvClientes.ClearSelection();

            txtNombre.Focus();
        }

        private void picUsuarios_Click(object sender, EventArgs e)
        {

        }

        //Evento del clic sobre el logo
        private void picUsuarios_Click_1(object sender, EventArgs e)
        {

        }
    }
}
