namespace TiendaMassssss
{
    partial class FrmRegistrar
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label l1, l2, l3, l4, l5, l6, l7, l8, lblResultado;
        private System.Windows.Forms.TextBox txtGuia, txtRUC, txtProveedor, txtFecha, txtCodigo, txtProducto, txtEnviada, txtRecibida;
        private System.Windows.Forms.Button btnGuardar, btnLimpiar;
        private System.Windows.Forms.Label lblTituloFormulario, lblAyuda;
        private System.Windows.Forms.Panel lineaSuperior;
        private System.Windows.Forms.GroupBox grupoGuia, grupoProducto;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            l1 = new Label(); l2 = new Label(); l3 = new Label(); l4 = new Label();
            l5 = new Label(); l6 = new Label(); l7 = new Label(); l8 = new Label();
            txtGuia = new TextBox(); txtRUC = new TextBox(); txtProveedor = new TextBox(); txtFecha = new TextBox();
            txtCodigo = new TextBox(); txtProducto = new TextBox(); txtEnviada = new TextBox(); txtRecibida = new TextBox();
            btnGuardar = new Button(); btnLimpiar = new Button(); lblResultado = new Label();
            lblTituloFormulario = new Label(); lblAyuda = new Label(); lineaSuperior = new Panel();
            grupoGuia = new GroupBox(); grupoProducto = new GroupBox();
            grupoGuia.SuspendLayout(); grupoProducto.SuspendLayout(); SuspendLayout();
            // Título
            lblTituloFormulario.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTituloFormulario.ForeColor = Color.FromArgb(26, 50, 127);
            lblTituloFormulario.Location = new Point(24, 15);
            lblTituloFormulario.Name = "lblTituloFormulario";
            lblTituloFormulario.Size = new Size(700, 35);
            lblTituloFormulario.Text = "REGISTRAR MERCADERÍA";
            lblAyuda.Font = new Font("Segoe UI", 9.5F);
            lblAyuda.ForeColor = Color.FromArgb(107, 114, 129);
            lblAyuda.Location = new Point(25, 50);
            lblAyuda.Name = "lblAyuda";
            lblAyuda.Size = new Size(700, 25);
            lblAyuda.Text = "Ingrese los datos de la guía y las cantidades recibidas.";
            lineaSuperior.BackColor = Color.FromArgb(250, 204, 19);
            lineaSuperior.Location = new Point(24, 79);
            lineaSuperior.Name = "lineaSuperior";
            lineaSuperior.Size = new Size(712, 3);
            // Grupo de guía
            grupoGuia.BackColor = Color.FromArgb(255, 251, 240);
            grupoGuia.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grupoGuia.ForeColor = Color.FromArgb(26, 50, 127);
            grupoGuia.Location = new Point(23, 98);
            grupoGuia.Name = "grupoGuia";
            grupoGuia.Size = new Size(349, 224);
            grupoGuia.TabIndex = 0;
            grupoGuia.TabStop = false;
            grupoGuia.Text = "Datos de la guía";
            // Grupo de producto
            grupoProducto.BackColor = Color.FromArgb(255, 251, 240);
            grupoProducto.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grupoProducto.ForeColor = Color.FromArgb(26, 50, 127);
            grupoProducto.Location = new Point(389, 98);
            grupoProducto.Name = "grupoProducto";
            grupoProducto.Size = new Size(348, 224);
            grupoProducto.TabIndex = 1;
            grupoProducto.TabStop = false;
            grupoProducto.Text = "Producto y cantidades";
            // Campos del proveedor y guía
            l1.Location = new Point(16, 34); l1.Size = new Size(107, 27); l1.Name = "l1"; l1.Text = "N.º Guía:";
            txtGuia.Location = new Point(131, 31); txtGuia.Size = new Size(196, 29); txtGuia.Name = "txtGuia"; txtGuia.TabIndex = 0;
            l2.Location = new Point(16, 78); l2.Size = new Size(107, 27); l2.Name = "l2"; l2.Text = "RUC (11 díg.):";
            txtRUC.Location = new Point(131, 75); txtRUC.Size = new Size(196, 29); txtRUC.Name = "txtRUC"; txtRUC.TabIndex = 1;
            l3.Location = new Point(16, 122); l3.Size = new Size(107, 27); l3.Name = "l3"; l3.Text = "Proveedor:";
            txtProveedor.Location = new Point(131, 119); txtProveedor.Size = new Size(196, 29); txtProveedor.Name = "txtProveedor"; txtProveedor.TabIndex = 2;
            l4.Location = new Point(16, 166); l4.Size = new Size(107, 27); l4.Name = "l4"; l4.Text = "Fecha:";
            txtFecha.Location = new Point(131, 163); txtFecha.Size = new Size(196, 29); txtFecha.Name = "txtFecha"; txtFecha.TabIndex = 3;
            // Campos del producto
            l5.Location = new Point(15, 34); l5.Size = new Size(121, 27); l5.Name = "l5"; l5.Text = "Cód. Producto:";
            txtCodigo.Location = new Point(140, 31); txtCodigo.Size = new Size(187, 29); txtCodigo.Name = "txtCodigo"; txtCodigo.TabIndex = 0;
            l6.Location = new Point(15, 78); l6.Size = new Size(121, 27); l6.Name = "l6"; l6.Text = "Producto:";
            txtProducto.Location = new Point(140, 75); txtProducto.Size = new Size(187, 29); txtProducto.Name = "txtProducto"; txtProducto.TabIndex = 1;
            l7.Location = new Point(15, 122); l7.Size = new Size(121, 27); l7.Name = "l7"; l7.Text = "Cant. Guía:";
            txtEnviada.Location = new Point(140, 119); txtEnviada.Size = new Size(187, 29); txtEnviada.Name = "txtEnviada"; txtEnviada.TabIndex = 2;
            l8.Location = new Point(15, 166); l8.Size = new Size(121, 27); l8.Name = "l8"; l8.Text = "Cant. Recibida:";
            txtRecibida.Location = new Point(140, 163); txtRecibida.Size = new Size(187, 29); txtRecibida.Name = "txtRecibida"; txtRecibida.TabIndex = 3;
            // Aplicar mismo estilo a etiquetas y cajas de texto
            l1.Font = new Font("Segoe UI", 9.5F);
            l1.ForeColor = Color.FromArgb(54, 63, 84);
            l2.Font = new Font("Segoe UI", 9.5F);
            l2.ForeColor = Color.FromArgb(54, 63, 84);
            l3.Font = new Font("Segoe UI", 9.5F);
            l3.ForeColor = Color.FromArgb(54, 63, 84);
            l4.Font = new Font("Segoe UI", 9.5F);
            l4.ForeColor = Color.FromArgb(54, 63, 84);
            l5.Font = new Font("Segoe UI", 9.5F);
            l5.ForeColor = Color.FromArgb(54, 63, 84);
            l6.Font = new Font("Segoe UI", 9.5F);
            l6.ForeColor = Color.FromArgb(54, 63, 84);
            l7.Font = new Font("Segoe UI", 9.5F);
            l7.ForeColor = Color.FromArgb(54, 63, 84);
            l8.Font = new Font("Segoe UI", 9.5F);
            l8.ForeColor = Color.FromArgb(54, 63, 84);
            txtGuia.Font = new Font("Segoe UI", 10F);
            txtGuia.BackColor = Color.White;
            txtGuia.BorderStyle = BorderStyle.FixedSingle;
            txtRUC.Font = new Font("Segoe UI", 10F);
            txtRUC.BackColor = Color.White;
            txtRUC.BorderStyle = BorderStyle.FixedSingle;
            txtProveedor.Font = new Font("Segoe UI", 10F);
            txtProveedor.BackColor = Color.White;
            txtProveedor.BorderStyle = BorderStyle.FixedSingle;
            txtFecha.Font = new Font("Segoe UI", 10F);
            txtFecha.BackColor = Color.White;
            txtFecha.BorderStyle = BorderStyle.FixedSingle;
            txtCodigo.Font = new Font("Segoe UI", 10F);
            txtCodigo.BackColor = Color.White;
            txtCodigo.BorderStyle = BorderStyle.FixedSingle;
            txtProducto.Font = new Font("Segoe UI", 10F);
            txtProducto.BackColor = Color.White;
            txtProducto.BorderStyle = BorderStyle.FixedSingle;
            txtEnviada.Font = new Font("Segoe UI", 10F);
            txtEnviada.BackColor = Color.White;
            txtEnviada.BorderStyle = BorderStyle.FixedSingle;
            txtRecibida.Font = new Font("Segoe UI", 10F);
            txtRecibida.BackColor = Color.White;
            txtRecibida.BorderStyle = BorderStyle.FixedSingle;
            grupoGuia.Controls.Add(l1); grupoGuia.Controls.Add(txtGuia);
            grupoGuia.Controls.Add(l2); grupoGuia.Controls.Add(txtRUC);
            grupoGuia.Controls.Add(l3); grupoGuia.Controls.Add(txtProveedor);
            grupoGuia.Controls.Add(l4); grupoGuia.Controls.Add(txtFecha);
            grupoProducto.Controls.Add(l5); grupoProducto.Controls.Add(txtCodigo);
            grupoProducto.Controls.Add(l6); grupoProducto.Controls.Add(txtProducto);
            grupoProducto.Controls.Add(l7); grupoProducto.Controls.Add(txtEnviada);
            grupoProducto.Controls.Add(l8); grupoProducto.Controls.Add(txtRecibida);
            // Acciones
            btnGuardar.BackColor = Color.FromArgb(31, 61, 156);
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(392, 343);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(164, 42);
            btnGuardar.TabIndex = 2;
            btnGuardar.Text = "GUARDAR";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            btnLimpiar.BackColor = Color.FromArgb(255, 247, 215);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.Font = new Font("Segoe UI", 10F);
            btnLimpiar.ForeColor = Color.FromArgb(26, 50, 127);
            btnLimpiar.Location = new Point(574, 343);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(163, 42);
            btnLimpiar.TabIndex = 3;
            btnLimpiar.Text = "LIMPIAR";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // Texto de resultado (actualizado desde FrmRegistrar.cs)
            lblResultado.Font = new Font("Segoe UI", 9.5F);
            lblResultado.ForeColor = Color.FromArgb(26, 50, 127);
            lblResultado.Location = new Point(24, 348);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(345, 42);
            lblResultado.TabIndex = 4;
            lblResultado.Text = "Complete los datos para registrar.";
            // Formulario
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 255, 255);
            ClientSize = new Size(762, 415);
            Controls.Add(lblTituloFormulario);
            Controls.Add(lblAyuda);
            Controls.Add(lineaSuperior);
            Controls.Add(grupoGuia);
            Controls.Add(grupoProducto);
            Controls.Add(btnGuardar);
            Controls.Add(btnLimpiar);
            Controls.Add(lblResultado);
            Font = new Font("Segoe UI", 10F);
            Name = "FrmRegistrar";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registrar Recepción";
            Load += FrmRegistrar_Load;
            grupoGuia.ResumeLayout(false); grupoGuia.PerformLayout();
            grupoProducto.ResumeLayout(false); grupoProducto.PerformLayout();
            ResumeLayout(false);
        }
    }
}
