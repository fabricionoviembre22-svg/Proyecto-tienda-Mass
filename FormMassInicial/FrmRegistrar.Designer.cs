using System;
using System.Drawing;
using System.Windows.Forms;

namespace ControlRecepcionMass
{
    public partial class FrmRegistrar
    {
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.lblTitulo = new Label();
            this.lblGuia = new Label();
            this.txtGuia = new TextBox();
            this.lblRUC = new Label();
            this.txtRUC = new TextBox();
            this.lblProveedor = new Label();
            this.txtProveedor = new TextBox();
            this.lblFecha = new Label();
            this.dtpFecha = new DateTimePicker();
            this.lblCodigo = new Label();
            this.txtCodigo = new TextBox();
            this.lblProducto = new Label();
            this.txtProducto = new TextBox();
            this.lblEnviada = new Label();
            this.nudEnviada = new NumericUpDown();
            this.lblRecibida = new Label();
            this.nudRecibida = new NumericUpDown();
            this.lblObservacion = new Label();
            this.txtObservacion = new TextBox();
            this.btnGuardar = new Button();
            this.btnLimpiar = new Button();
            this.lblResultado = new Label();
            // lblTitulo
            this.lblTitulo.Location = new Point(25, 10);
            this.lblTitulo.Size = new Size(700, 37);
            this.lblTitulo.Text = "REGISTRAR RECEPCIÓN";
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.AutoSize = false;
            this.lblTitulo.ForeColor = Color.FromArgb(33,113,77);
            this.lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            // lblGuia
            this.lblGuia.Location = new Point(30, 61);
            this.lblGuia.Size = new Size(156, 25);
            this.lblGuia.Text = "Número de guía:";
            this.lblGuia.Name = "lblGuia";
            this.lblGuia.AutoSize = false;
            this.lblGuia.ForeColor = Color.FromArgb(44,62,80);
            this.lblGuia.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            // txtGuia
            this.txtGuia.Location = new Point(194, 57);
            this.txtGuia.Size = new Size(244, 30);
            this.txtGuia.Text = "";
            this.txtGuia.Name = "txtGuia";
            this.txtGuia.ForeColor = Color.FromArgb(25,43,54);
            this.txtGuia.BackColor = Color.FromArgb(255,255,255);
            this.txtGuia.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            this.txtGuia.BorderStyle = BorderStyle.FixedSingle;
            this.txtGuia.MaxLength = 25;
            // lblRUC
            this.lblRUC.Location = new Point(30, 109);
            this.lblRUC.Size = new Size(156, 25);
            this.lblRUC.Text = "RUC (11 dígitos):";
            this.lblRUC.Name = "lblRUC";
            this.lblRUC.AutoSize = false;
            this.lblRUC.ForeColor = Color.FromArgb(44,62,80);
            this.lblRUC.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            // txtRUC
            this.txtRUC.Location = new Point(194, 105);
            this.txtRUC.Size = new Size(244, 30);
            this.txtRUC.Text = "";
            this.txtRUC.Name = "txtRUC";
            this.txtRUC.ForeColor = Color.FromArgb(25,43,54);
            this.txtRUC.BackColor = Color.FromArgb(255,255,255);
            this.txtRUC.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            this.txtRUC.BorderStyle = BorderStyle.FixedSingle;
            this.txtRUC.MaxLength = 11;
            // lblProveedor
            this.lblProveedor.Location = new Point(30, 157);
            this.lblProveedor.Size = new Size(156, 25);
            this.lblProveedor.Text = "Proveedor:";
            this.lblProveedor.Name = "lblProveedor";
            this.lblProveedor.AutoSize = false;
            this.lblProveedor.ForeColor = Color.FromArgb(44,62,80);
            this.lblProveedor.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            // txtProveedor
            this.txtProveedor.Location = new Point(194, 153);
            this.txtProveedor.Size = new Size(244, 30);
            this.txtProveedor.Text = "";
            this.txtProveedor.Name = "txtProveedor";
            this.txtProveedor.ForeColor = Color.FromArgb(25,43,54);
            this.txtProveedor.BackColor = Color.FromArgb(255,255,255);
            this.txtProveedor.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            this.txtProveedor.BorderStyle = BorderStyle.FixedSingle;
            this.txtProveedor.MaxLength = 80;
            // lblFecha
            this.lblFecha.Location = new Point(30, 205);
            this.lblFecha.Size = new Size(156, 25);
            this.lblFecha.Text = "Fecha:";
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.AutoSize = false;
            this.lblFecha.ForeColor = Color.FromArgb(44,62,80);
            this.lblFecha.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            // dtpFecha
            this.dtpFecha.Location = new Point(194, 201);
            this.dtpFecha.Size = new Size(244, 30);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.dtpFecha.Format = DateTimePickerFormat.Short;
            this.dtpFecha.Value = DateTime.Today;
            // lblCodigo
            this.lblCodigo.Location = new Point(470, 61);
            this.lblCodigo.Size = new Size(160, 25);
            this.lblCodigo.Text = "Código de producto:";
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.AutoSize = false;
            this.lblCodigo.ForeColor = Color.FromArgb(44,62,80);
            this.lblCodigo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            // txtCodigo
            this.txtCodigo.Location = new Point(639, 57);
            this.txtCodigo.Size = new Size(286, 30);
            this.txtCodigo.Text = "";
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.ForeColor = Color.FromArgb(25,43,54);
            this.txtCodigo.BackColor = Color.FromArgb(255,255,255);
            this.txtCodigo.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            this.txtCodigo.BorderStyle = BorderStyle.FixedSingle;
            this.txtCodigo.MaxLength = 25;
            // lblProducto
            this.lblProducto.Location = new Point(470, 109);
            this.lblProducto.Size = new Size(160, 25);
            this.lblProducto.Text = "Producto:";
            this.lblProducto.Name = "lblProducto";
            this.lblProducto.AutoSize = false;
            this.lblProducto.ForeColor = Color.FromArgb(44,62,80);
            this.lblProducto.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            // txtProducto
            this.txtProducto.Location = new Point(639, 105);
            this.txtProducto.Size = new Size(286, 30);
            this.txtProducto.Text = "";
            this.txtProducto.Name = "txtProducto";
            this.txtProducto.ForeColor = Color.FromArgb(25,43,54);
            this.txtProducto.BackColor = Color.FromArgb(255,255,255);
            this.txtProducto.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            this.txtProducto.BorderStyle = BorderStyle.FixedSingle;
            this.txtProducto.MaxLength = 100;
            // lblEnviada
            this.lblEnviada.Location = new Point(470, 157);
            this.lblEnviada.Size = new Size(160, 25);
            this.lblEnviada.Text = "Cant. según guía:";
            this.lblEnviada.Name = "lblEnviada";
            this.lblEnviada.AutoSize = false;
            this.lblEnviada.ForeColor = Color.FromArgb(44,62,80);
            this.lblEnviada.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            // nudEnviada
            this.nudEnviada.Location = new Point(639, 153);
            this.nudEnviada.Size = new Size(286, 30);
            this.nudEnviada.Name = "nudEnviada";
            this.nudEnviada.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.nudEnviada.Minimum = 1;
            this.nudEnviada.Maximum = 100000;
            this.nudEnviada.Value = 1;
            // lblRecibida
            this.lblRecibida.Location = new Point(470, 205);
            this.lblRecibida.Size = new Size(160, 25);
            this.lblRecibida.Text = "Cant. recibida:";
            this.lblRecibida.Name = "lblRecibida";
            this.lblRecibida.AutoSize = false;
            this.lblRecibida.ForeColor = Color.FromArgb(44,62,80);
            this.lblRecibida.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            // nudRecibida
            this.nudRecibida.Location = new Point(639, 201);
            this.nudRecibida.Size = new Size(286, 30);
            this.nudRecibida.Name = "nudRecibida";
            this.nudRecibida.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.nudRecibida.Minimum = 0;
            this.nudRecibida.Maximum = 100000;
            this.nudRecibida.Value = 0;
            // lblObservacion
            this.lblObservacion.Location = new Point(30, 262);
            this.lblObservacion.Size = new Size(210, 25);
            this.lblObservacion.Text = "Observación (opcional):";
            this.lblObservacion.Name = "lblObservacion";
            this.lblObservacion.AutoSize = false;
            this.lblObservacion.ForeColor = Color.FromArgb(44,62,80);
            this.lblObservacion.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            // txtObservacion
            this.txtObservacion.Location = new Point(244, 258);
            this.txtObservacion.Size = new Size(680, 30);
            this.txtObservacion.Text = "";
            this.txtObservacion.Name = "txtObservacion";
            this.txtObservacion.ForeColor = Color.FromArgb(25,43,54);
            this.txtObservacion.BackColor = Color.FromArgb(255,255,255);
            this.txtObservacion.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            this.txtObservacion.BorderStyle = BorderStyle.FixedSingle;
            this.txtObservacion.MaxLength = 200;
            // btnGuardar
            this.btnGuardar.Location = new Point(212, 318);
            this.btnGuardar.Size = new Size(260, 47);
            this.btnGuardar.Text = "GUARDAR REGISTRO";
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.ForeColor = Color.FromArgb(255,255,255);
            this.btnGuardar.BackColor = Color.FromArgb(45,125,80);
            this.btnGuardar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.FlatStyle = FlatStyle.Flat;
            this.btnGuardar.FlatAppearance.BorderSize = 0;
            this.btnGuardar.Cursor = Cursors.Hand;
            this.btnGuardar.Click += new EventHandler(this.btnGuardar_Click);
            // btnLimpiar
            this.btnLimpiar.Location = new Point(497, 318);
            this.btnLimpiar.Size = new Size(260, 47);
            this.btnLimpiar.Text = "LIMPIAR CAMPOS";
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.ForeColor = Color.FromArgb(255,255,255);
            this.btnLimpiar.BackColor = Color.FromArgb(111,119,125);
            this.btnLimpiar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.FlatStyle = FlatStyle.Flat;
            this.btnLimpiar.FlatAppearance.BorderSize = 0;
            this.btnLimpiar.Cursor = Cursors.Hand;
            this.btnLimpiar.Click += new EventHandler(this.btnLimpiar_Click);
            // lblResultado
            this.lblResultado.Location = new Point(30, 384);
            this.lblResultado.Size = new Size(905, 40);
            this.lblResultado.Text = "Completa los datos del producto.";
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.AutoSize = false;
            this.lblResultado.ForeColor = Color.FromArgb(40,111,78);
            this.lblResultado.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblGuia);
            this.Controls.Add(this.txtGuia);
            this.Controls.Add(this.lblRUC);
            this.Controls.Add(this.txtRUC);
            this.Controls.Add(this.lblProveedor);
            this.Controls.Add(this.txtProveedor);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.dtpFecha);
            this.Controls.Add(this.lblCodigo);
            this.Controls.Add(this.txtCodigo);
            this.Controls.Add(this.lblProducto);
            this.Controls.Add(this.txtProducto);
            this.Controls.Add(this.lblEnviada);
            this.Controls.Add(this.nudEnviada);
            this.Controls.Add(this.lblRecibida);
            this.Controls.Add(this.nudRecibida);
            this.Controls.Add(this.lblObservacion);
            this.Controls.Add(this.txtObservacion);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.lblResultado);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(255,255,255);
            this.ClientSize = new Size(970, 465);
            this.Name = "FrmRegistrar";
            this.Text = "FrmRegistrar";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
        }

        // Controles creados por el diseñador de Windows Forms.
        private Label lblTitulo;
        private Label lblGuia;
        private TextBox txtGuia;
        private Label lblRUC;
        private TextBox txtRUC;
        private Label lblProveedor;
        private TextBox txtProveedor;
        private Label lblFecha;
        private DateTimePicker dtpFecha;
        private Label lblCodigo;
        private TextBox txtCodigo;
        private Label lblProducto;
        private TextBox txtProducto;
        private Label lblEnviada;
        private NumericUpDown nudEnviada;
        private Label lblRecibida;
        private NumericUpDown nudRecibida;
        private Label lblObservacion;
        private TextBox txtObservacion;
        private Button btnGuardar;
        private Button btnLimpiar;
        private Label lblResultado;
    }
}
