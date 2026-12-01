using WinFormsApp1.Formularios;

namespace WinFormsApp1
{
    // Menu principal del sistema 
    public partial class Form1 : Form
    {
        public Form1()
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
            this.Font = new Font("Segoe UI", 10);

            // Configuracion del logo
            picLogo.Location = new Point(280, 15);
            picLogo.Size = new Size(220, 110);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;

            // Configuración del título principal.
            lblTitulo.AutoSize = false;
            lblTitulo.Location = new Point(190, 125);
            lblTitulo.Size = new Size(400, 45);
            lblTitulo.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(249, 250, 251);
            lblTitulo.Text = "Sistema de ventas";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;

            // Configuración de los botones
            ConfigurarBoton(btnFacturacion, 70, 195);
            btnFacturacion.Text = "Facturación (Punto de Venta)";

            ConfigurarBoton(btnProductos, 410, 195);
            btnProductos.Text = "Productos";

            ConfigurarBoton(btnClientes, 70, 285);
            btnClientes.Text = "Clientes";

            ConfigurarBoton(btnEstadisticas, 410, 285);
            btnEstadisticas.Text = "Estadísticas";

            ConfigurarBoton(btnSalir, 290, 405);
            btnSalir.Text = "Salir";
            btnSalir.Size = new Size(200, 45);
            // Diferencia visual del boton Salir.
            btnSalir.BackColor = Color.FromArgb(55, 65, 81);
            btnSalir.FlatAppearance.MouseOverBackColor = Color.FromArgb(75, 85, 99);

            // Configuración de la ventana
            this.ClientSize = new Size(780, 500);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Sistema de Ventas - TechStore";
        }

        // Configura la apariencia general de los botones.
        private void ConfigurarBoton(Button boton, int posicionX, int posicionY)
        {
            // Establece la posición y el tamaño del botón
            boton.Location = new Point(posicionX, posicionY);
            boton.Size = new Size(300, 65);

            // Color y fuente del botón
            boton.BackColor = Color.FromArgb(37, 99, 235);
            boton.ForeColor = Color.FromArgb(249, 250, 251);
            boton.Font = new Font("Segoe UI", 10, FontStyle.Regular);

            // Quita el borde predeterminado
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


        // Evento que abre el formulario de facturacion.
        private void btnFacturacion_Click(object sender, EventArgs e)
        {
            using var frm = new FrmFacturacion();
            frm.ShowDialog(this);
        }

        // Evento que abre el formulario de productos.
        private void btnProductos_Click(object sender, EventArgs e)
        {
            using var frm = new FrmProductos();
            frm.ShowDialog(this);
        }

        // Evento que abre el formulario de clientes.
        private void btnClientes_Click(object sender, EventArgs e)
        {
            using var frm = new FrmClientes();
            frm.ShowDialog(this);
        }

        // Evento que abre el formulario de estadisticas.
        private void btnEstadisticas_Click(object sender, EventArgs e)
        {
            using var frm = new FrmEstadisticas();
            frm.ShowDialog(this);
        }

        // Evento que cierra el menu principal.
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void picLogo_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        //Evento del clic sobre el logo
        private void picLogo_Click_1(object sender, EventArgs e)
        {

        }

        private void texto_mini_Click(object sender, EventArgs e)
        {

        }
    }
}
