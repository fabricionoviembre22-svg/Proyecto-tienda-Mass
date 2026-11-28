namespace TiendaMassssss
{
    partial class FrmConsultar
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblBuscar, lblTotal;
        private System.Windows.Forms.TextBox txtBuscarGuia;
        private System.Windows.Forms.Button btnBuscar, btnMostrar, btnOrdenar;
        private System.Windows.Forms.DataGridView dgvRegistros;
        private System.Windows.Forms.Label lblTituloFormulario, lblAyuda;
        private System.Windows.Forms.Panel lineaSuperior;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblBuscar = new Label(); txtBuscarGuia = new TextBox();
            btnBuscar = new Button(); btnMostrar = new Button(); btnOrdenar = new Button();
            dgvRegistros = new DataGridView(); lblTotal = new Label();
            lblTituloFormulario = new Label(); lblAyuda = new Label(); lineaSuperior = new Panel();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn10 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvRegistros).BeginInit();
            SuspendLayout();
            // Encabezado
            lblTituloFormulario.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTituloFormulario.ForeColor = Color.FromArgb(26, 50, 127);
            lblTituloFormulario.Location = new Point(24, 16);
            lblTituloFormulario.Name = "lblTituloFormulario";
            lblTituloFormulario.Size = new Size(800, 35);
            lblTituloFormulario.Text = "CONSULTAR MERCADERÍA";
            lblAyuda.Font = new Font("Segoe UI", 9.5F);
            lblAyuda.ForeColor = Color.FromArgb(107, 114, 129);
            lblAyuda.Location = new Point(25, 52);
            lblAyuda.Name = "lblAyuda";
            lblAyuda.Size = new Size(850, 25);
            lblAyuda.Text = "Busque por guía o revise todos los registros.";
            lineaSuperior.BackColor = Color.FromArgb(250, 204, 19);
            lineaSuperior.Location = new Point(24, 82);
            lineaSuperior.Name = "lineaSuperior";
            lineaSuperior.Size = new Size(930, 3);
            // Filtro
            lblBuscar.Font = new Font("Segoe UI", 9.5F);
            lblBuscar.ForeColor = Color.FromArgb(54, 63, 84);
            lblBuscar.Location = new Point(24, 114);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(101, 27);
            lblBuscar.TabIndex = 0;
            lblBuscar.Text = "N.º de guía:";
            txtBuscarGuia.BorderStyle = BorderStyle.FixedSingle;
            txtBuscarGuia.Font = new Font("Segoe UI", 10F);
            txtBuscarGuia.BackColor = Color.White;
            txtBuscarGuia.Location = new Point(126, 108);
            txtBuscarGuia.Name = "txtBuscarGuia";
            txtBuscarGuia.Size = new Size(203, 29);
            txtBuscarGuia.TabIndex = 1;
            txtBuscarGuia.TextChanged += txtBuscarGuia_TextChanged;
            // Botones: no se elimina ninguno
            btnBuscar.BackColor = Color.FromArgb(31, 61, 156);
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBuscar.Location = new Point(349, 104);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(118, 38);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "BUSCAR";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            btnMostrar.BackColor = Color.FromArgb(255, 247, 215);
            btnMostrar.FlatStyle = FlatStyle.Flat;
            btnMostrar.FlatAppearance.BorderSize = 0;
            btnMostrar.ForeColor = Color.FromArgb(26, 50, 127);
            btnMostrar.Font = new Font("Segoe UI", 9.5F);
            btnMostrar.Location = new Point(481, 104);
            btnMostrar.Name = "btnMostrar";
            btnMostrar.Size = new Size(171, 38);
            btnMostrar.TabIndex = 3;
            btnMostrar.Text = "MOSTRAR TODOS";
            btnMostrar.UseVisualStyleBackColor = false;
            btnMostrar.Click += btnMostrar_Click;
            btnOrdenar.BackColor = Color.White;
            btnOrdenar.FlatStyle = FlatStyle.Flat;
            btnOrdenar.FlatAppearance.BorderColor = Color.FromArgb(31, 61, 156);
            btnOrdenar.FlatAppearance.BorderSize = 1;
            btnOrdenar.ForeColor = Color.FromArgb(26, 50, 127);
            btnOrdenar.Font = new Font("Segoe UI", 9.5F);
            btnOrdenar.Location = new Point(667, 104);
            btnOrdenar.Name = "btnOrdenar";
            btnOrdenar.Size = new Size(125, 38);
            btnOrdenar.TabIndex = 4;
            btnOrdenar.Text = "ORDENAR";
            btnOrdenar.UseVisualStyleBackColor = false;
            btnOrdenar.Click += btnOrdenar_Click;
            // Tabla
            dgvRegistros.AllowUserToAddRows = false;
            dgvRegistros.AllowUserToDeleteRows = false;
            dgvRegistros.BackgroundColor = Color.White;
            dgvRegistros.BorderStyle = BorderStyle.FixedSingle;
            dgvRegistros.ColumnHeadersHeight = 36;
            dgvRegistros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRegistros.EnableHeadersVisualStyles = false;
            dgvRegistros.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 61, 156);
            dgvRegistros.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(255, 255, 255);
            dgvRegistros.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvRegistros.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvRegistros.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 247, 215);
            dgvRegistros.DefaultCellStyle.SelectionForeColor = Color.FromArgb(26, 50, 127);
            dgvRegistros.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 247, 250);
            dgvRegistros.GridColor = Color.FromArgb(215, 222, 239);
            dgvRegistros.RowHeadersVisible = false;
            dgvRegistros.RowTemplate.Height = 29;
            dgvRegistros.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRegistros.MultiSelect = false;
            dgvRegistros.ReadOnly = true;
            dgvRegistros.Columns.AddRange(new DataGridViewColumn[] {
                dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3,
                dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5, dataGridViewTextBoxColumn6,
                dataGridViewTextBoxColumn7, dataGridViewTextBoxColumn8, dataGridViewTextBoxColumn9,
                dataGridViewTextBoxColumn10 });
            dgvRegistros.Location = new Point(24, 161);
            dgvRegistros.Name = "dgvRegistros";
            dgvRegistros.Size = new Size(930, 282);
            dgvRegistros.TabIndex = 5;
            dgvRegistros.CellContentClick += dgvRegistros_CellContentClick;
            // Columnas originales en el mismo orden
            dataGridViewTextBoxColumn1.HeaderText = "Guía"; dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1"; dataGridViewTextBoxColumn1.ReadOnly = true; dataGridViewTextBoxColumn1.Width = 82;
            dataGridViewTextBoxColumn2.HeaderText = "RUC"; dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2"; dataGridViewTextBoxColumn2.ReadOnly = true; dataGridViewTextBoxColumn2.Width = 111;
            dataGridViewTextBoxColumn3.HeaderText = "Proveedor"; dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3"; dataGridViewTextBoxColumn3.ReadOnly = true; dataGridViewTextBoxColumn3.Width = 123;
            dataGridViewTextBoxColumn4.HeaderText = "Fecha"; dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4"; dataGridViewTextBoxColumn4.ReadOnly = true; dataGridViewTextBoxColumn4.Width = 91;
            dataGridViewTextBoxColumn5.HeaderText = "Código"; dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5"; dataGridViewTextBoxColumn5.ReadOnly = true; dataGridViewTextBoxColumn5.Width = 76;
            dataGridViewTextBoxColumn6.HeaderText = "Producto"; dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6"; dataGridViewTextBoxColumn6.ReadOnly = true; dataGridViewTextBoxColumn6.Width = 119;
            dataGridViewTextBoxColumn7.HeaderText = "En Guía"; dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7"; dataGridViewTextBoxColumn7.ReadOnly = true; dataGridViewTextBoxColumn7.Width = 71;
            dataGridViewTextBoxColumn8.HeaderText = "Recibida"; dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8"; dataGridViewTextBoxColumn8.ReadOnly = true; dataGridViewTextBoxColumn8.Width = 73;
            dataGridViewTextBoxColumn9.HeaderText = "Faltante"; dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9"; dataGridViewTextBoxColumn9.ReadOnly = true; dataGridViewTextBoxColumn9.Width = 71;
            dataGridViewTextBoxColumn10.HeaderText = "Estado"; dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10"; dataGridViewTextBoxColumn10.ReadOnly = true; dataGridViewTextBoxColumn10.Width = 109;
            // Contador
            lblTotal.Font = new Font("Segoe UI", 10F);
            lblTotal.ForeColor = Color.FromArgb(26, 50, 127);
            lblTotal.Location = new Point(24, 459);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(400, 28);
            lblTotal.TabIndex = 6;
            lblTotal.Text = "Registros encontrados: 0";
            // Formulario
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 255, 255);
            ClientSize = new Size(980, 500);
            Controls.Add(lblTituloFormulario);
            Controls.Add(lblAyuda);
            Controls.Add(lineaSuperior);
            Controls.Add(lblBuscar);
            Controls.Add(txtBuscarGuia);
            Controls.Add(btnBuscar);
            Controls.Add(btnMostrar);
            Controls.Add(btnOrdenar);
            Controls.Add(dgvRegistros);
            Controls.Add(lblTotal);
            Font = new Font("Segoe UI", 10F);
            Name = "FrmConsultar";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Consultar Recepciones";
            Load += FrmConsultar_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRegistros).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
