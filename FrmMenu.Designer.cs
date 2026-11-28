namespace TiendaMassssss
{
    partial class FrmMenu
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnConsultar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Panel panelEncabezado;
        private System.Windows.Forms.Panel lineaAmarilla;
        private System.Windows.Forms.Panel lineaSeparadora;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblTotal = new Label();
            btnRegistrar = new Button();
            btnConsultar = new Button();
            btnSalir = new Button();
            panelEncabezado = new Panel();
            lineaAmarilla = new Panel();
            lineaSeparadora = new Panel();
            panelEncabezado.SuspendLayout();
            SuspendLayout();
            // Encabezado sencillo
            panelEncabezado.BackColor = Color.FromArgb(250, 204, 19);
            panelEncabezado.Location = new Point(0, 0);
            panelEncabezado.Name = "panelEncabezado";
            panelEncabezado.Size = new Size(550, 87);
            panelEncabezado.Controls.Add(lblTitulo);
            lblTitulo.AutoSize = false;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(26, 50, 127);
            lblTitulo.Location = new Point(29, 25);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(482, 37);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "TIENDA MASS - RECEPCIÓN";
            lineaAmarilla.BackColor = Color.FromArgb(31, 61, 156);
            lineaAmarilla.Location = new Point(0, 87);
            lineaAmarilla.Size = new Size(550, 4);
            lineaAmarilla.Name = "lineaAmarilla";
            // Contador
            lblTotal.AutoSize = false;
            lblTotal.Font = new Font("Segoe UI", 10.5F);
            lblTotal.ForeColor = Color.FromArgb(54, 63, 84);
            lblTotal.Location = new Point(30, 118);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(477, 29);
            lblTotal.TabIndex = 1;
            lblTotal.Text = "Total de productos registrados: 0";
            lblTotal.Click += lblTotal_Click;
            lineaSeparadora.BackColor = Color.FromArgb(215, 222, 239);
            lineaSeparadora.Location = new Point(30, 155);
            lineaSeparadora.Name = "lineaSeparadora";
            lineaSeparadora.Size = new Size(489, 1);
            // Botones
            btnRegistrar.BackColor = Color.FromArgb(31, 61, 156);
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.FlatAppearance.BorderSize = 0;
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRegistrar.Location = new Point(30, 177);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(237, 48);
            btnRegistrar.TabIndex = 2;
            btnRegistrar.Text = "REGISTRAR";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            btnConsultar.BackColor = Color.FromArgb(255, 247, 215);
            btnConsultar.FlatStyle = FlatStyle.Flat;
            btnConsultar.FlatAppearance.BorderColor = Color.FromArgb(250, 204, 19);
            btnConsultar.FlatAppearance.BorderSize = 1;
            btnConsultar.ForeColor = Color.FromArgb(26, 50, 127);
            btnConsultar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnConsultar.Location = new Point(282, 177);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(237, 48);
            btnConsultar.TabIndex = 3;
            btnConsultar.Text = "CONSULTAR";
            btnConsultar.UseVisualStyleBackColor = false;
            btnConsultar.Click += btnConsultar_Click;
            btnSalir.BackColor = Color.FromArgb(246, 247, 250);
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.FlatAppearance.BorderSize = 0;
            btnSalir.ForeColor = Color.FromArgb(54, 63, 84);
            btnSalir.Font = new Font("Segoe UI", 9.5F);
            btnSalir.Location = new Point(30, 244);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(489, 39);
            btnSalir.TabIndex = 4;
            btnSalir.Text = "SALIR";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // Formulario
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 255, 255);
            ClientSize = new Size(550, 310);
            Controls.Add(panelEncabezado);
            Controls.Add(lineaAmarilla);
            Controls.Add(lblTotal);
            Controls.Add(lineaSeparadora);
            Controls.Add(btnRegistrar);
            Controls.Add(btnConsultar);
            Controls.Add(btnSalir);
            Font = new Font("Segoe UI", 10F);
            Name = "FrmMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Menú Principal - Tienda Mass";
            Load += FrmMenu_Load;
            panelEncabezado.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
