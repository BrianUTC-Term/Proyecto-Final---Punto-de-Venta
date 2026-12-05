﻿namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitulo = new Label();
            btnFacturacion = new Button();
            btnProductos = new Button();
            btnClientes = new Button();
            btnEstadisticas = new Button();
            btnSalir = new Button();
            picLogo = new PictureBox();
            texto_mini = new Label();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(327, 143);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(104, 15);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Sistema de Ventas ";
            // 
            // btnFacturacion
            // 
            btnFacturacion.Location = new Point(101, 201);
            btnFacturacion.Name = "btnFacturacion";
            btnFacturacion.Size = new Size(240, 35);
            btnFacturacion.TabIndex = 1;
            btnFacturacion.Text = "Facturación (Punto de Venta)";
            btnFacturacion.UseVisualStyleBackColor = true;
            btnFacturacion.Click += btnFacturacion_Click;
            // 
            // btnProductos
            // 
            btnProductos.Location = new Point(430, 201);
            btnProductos.Name = "btnProductos";
            btnProductos.Size = new Size(240, 35);
            btnProductos.TabIndex = 2;
            btnProductos.Text = "Productos";
            btnProductos.UseVisualStyleBackColor = true;
            btnProductos.Click += btnProductos_Click;
            // 
            // btnClientes
            // 
            btnClientes.Location = new Point(101, 317);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(240, 35);
            btnClientes.TabIndex = 3;
            btnClientes.Text = "Clientes";
            btnClientes.UseVisualStyleBackColor = true;
            btnClientes.Click += btnClientes_Click;
            // 
            // btnEstadisticas
            // 
            btnEstadisticas.Location = new Point(430, 317);
            btnEstadisticas.Name = "btnEstadisticas";
            btnEstadisticas.Size = new Size(240, 35);
            btnEstadisticas.TabIndex = 4;
            btnEstadisticas.Text = "Estadísticas";
            btnEstadisticas.UseVisualStyleBackColor = true;
            btnEstadisticas.Click += btnEstadisticas_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(270, 403);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(240, 35);
            btnSalir.TabIndex = 5;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // picLogo
            // 
            picLogo.Image = Properties.Resources.logo_techstore;
            picLogo.Location = new Point(310, 48);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(145, 78);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 6;
            picLogo.TabStop = false;
            picLogo.Click += picLogo_Click_1;
            // 
            // texto_mini
            // 
            texto_mini.AutoSize = true;
            texto_mini.BackColor = Color.Transparent;
            texto_mini.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            texto_mini.ForeColor = Color.LightGray;
            texto_mini.Location = new Point(310, 475);
            texto_mini.Name = "texto_mini";
            texto_mini.Size = new Size(159, 13);
            texto_mini.TabIndex = 7;
            texto_mini.Text = "TechStore - Proyecto UTC 2026";
            texto_mini.TextAlign = ContentAlignment.MiddleCenter;
            texto_mini.Click += texto_mini_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.marco_fondo;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(774, 510);
            Controls.Add(texto_mini);
            Controls.Add(picLogo);
            Controls.Add(btnSalir);
            Controls.Add(btnEstadisticas);
            Controls.Add(btnClientes);
            Controls.Add(btnProductos);
            Controls.Add(btnFacturacion);
            Controls.Add(lblTitulo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema de Ventas - TechStore";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Button btnFacturacion;
        private Button btnProductos;
        private Button btnClientes;
        private Button btnEstadisticas;
        private Button btnSalir;
        private PictureBox picLogo;
        private Label texto_mini;
    }
}
