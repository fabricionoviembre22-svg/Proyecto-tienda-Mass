using System;
using System.Drawing;
using System.Windows.Forms;

namespace ControlRecepcionMass
{
    public partial class FrmConsultar
    {
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.lblTitulo = new Label();
            this.lblBuscar = new Label();
            this.txtBuscarGuia = new TextBox();
            this.btnBuscar = new Button();
            this.btnMostrar = new Button();
            this.btnOrdenar = new Button();
            this.dgvRegistros = new DataGridView();
            this.lblTotal = new Label();
            this.lblMostrando = new Label();
            // lblTitulo
            this.lblTitulo.Location = new Point(25, 10);
            this.lblTitulo.Size = new Size(800, 35);
            this.lblTitulo.Text = "CONSULTAR RECEPCIONES";
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.AutoSize = false;
            this.lblTitulo.ForeColor = Color.FromArgb(33,113,77);
            this.lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            // lblBuscar
            this.lblBuscar.Location = new Point(25, 58);
            this.lblBuscar.Size = new Size(205, 27);
            this.lblBuscar.Text = "Buscar por N.º de guía:";
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.AutoSize = false;
            this.lblBuscar.ForeColor = Color.FromArgb(44,62,80);
            this.lblBuscar.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            // txtBuscarGuia
            this.txtBuscarGuia.Location = new Point(230, 54);
            this.txtBuscarGuia.Size = new Size(205, 33);
            this.txtBuscarGuia.Text = "";
            this.txtBuscarGuia.Name = "txtBuscarGuia";
            this.txtBuscarGuia.ForeColor = Color.FromArgb(25,43,54);
            this.txtBuscarGuia.BackColor = Color.FromArgb(255,255,255);
            this.txtBuscarGuia.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            this.txtBuscarGuia.BorderStyle = BorderStyle.FixedSingle;
            this.txtBuscarGuia.MaxLength = 25;
            // btnBuscar
            this.btnBuscar.Location = new Point(446, 54);
            this.btnBuscar.Size = new Size(140, 35);
            this.btnBuscar.Text = "BUSCAR";
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.ForeColor = Color.FromArgb(255,255,255);
            this.btnBuscar.BackColor = Color.FromArgb(45,125,80);
            this.btnBuscar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnBuscar.UseVisualStyleBackColor = false;
            this.btnBuscar.FlatStyle = FlatStyle.Flat;
            this.btnBuscar.FlatAppearance.BorderSize = 0;
            this.btnBuscar.Cursor = Cursors.Hand;
            this.btnBuscar.Click += new EventHandler(this.btnBuscar_Click);
            // btnMostrar
            this.btnMostrar.Location = new Point(598, 54);
            this.btnMostrar.Size = new Size(176, 35);
            this.btnMostrar.Text = "MOSTRAR TODOS";
            this.btnMostrar.Name = "btnMostrar";
            this.btnMostrar.ForeColor = Color.FromArgb(255,255,255);
            this.btnMostrar.BackColor = Color.FromArgb(79,104,116);
            this.btnMostrar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnMostrar.UseVisualStyleBackColor = false;
            this.btnMostrar.FlatStyle = FlatStyle.Flat;
            this.btnMostrar.FlatAppearance.BorderSize = 0;
            this.btnMostrar.Cursor = Cursors.Hand;
            this.btnMostrar.Click += new EventHandler(this.btnMostrar_Click);
            // btnOrdenar
            this.btnOrdenar.Location = new Point(786, 54);
            this.btnOrdenar.Size = new Size(160, 35);
            this.btnOrdenar.Text = "ORDENAR";
            this.btnOrdenar.Name = "btnOrdenar";
            this.btnOrdenar.ForeColor = Color.FromArgb(255,255,255);
            this.btnOrdenar.BackColor = Color.FromArgb(79,104,116);
            this.btnOrdenar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnOrdenar.UseVisualStyleBackColor = false;
            this.btnOrdenar.FlatStyle = FlatStyle.Flat;
            this.btnOrdenar.FlatAppearance.BorderSize = 0;
            this.btnOrdenar.Cursor = Cursors.Hand;
            this.btnOrdenar.Click += new EventHandler(this.btnOrdenar_Click);
            // dgvRegistros
            this.dgvRegistros.Location = new Point(25, 108);
            this.dgvRegistros.Size = new Size(920, 279);
            this.dgvRegistros.Name = "dgvRegistros";
            this.dgvRegistros.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.dgvRegistros.AllowUserToAddRows = false;
            this.dgvRegistros.AllowUserToDeleteRows = false;
            this.dgvRegistros.ReadOnly = true;
            this.dgvRegistros.RowHeadersVisible = false;
            this.dgvRegistros.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvRegistros.MultiSelect = false;
            this.dgvRegistros.BackgroundColor = Color.White;
            this.dgvRegistros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            this.dgvRegistros.Columns.Add("NumeroGuia", "N.º guía");
            this.dgvRegistros.Columns.Add("RUC", "RUC");
            this.dgvRegistros.Columns.Add("Proveedor", "Proveedor");
            this.dgvRegistros.Columns.Add("Fecha", "Fecha");
            this.dgvRegistros.Columns.Add("Codigo", "Código");
            this.dgvRegistros.Columns.Add("Producto", "Producto");
            this.dgvRegistros.Columns.Add("CantidadGuia", "En guía");
            this.dgvRegistros.Columns.Add("CantidadRecibida", "Recibida");
            this.dgvRegistros.Columns.Add("Faltante", "Faltante");
            this.dgvRegistros.Columns.Add("Estado", "Estado");
            this.dgvRegistros.Columns.Add("Observacion", "Observación");
            // lblTotal
            this.lblTotal.Location = new Point(25, 400);
            this.lblTotal.Size = new Size(390, 33);
            this.lblTotal.Text = "Registros guardados: 0";
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.AutoSize = false;
            this.lblTotal.ForeColor = Color.FromArgb(33,113,77);
            this.lblTotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            // lblMostrando
            this.lblMostrando.Location = new Point(480, 400);
            this.lblMostrando.Size = new Size(430, 33);
            this.lblMostrando.Text = "Filas visibles: 0";
            this.lblMostrando.Name = "lblMostrando";
            this.lblMostrando.AutoSize = false;
            this.lblMostrando.ForeColor = Color.FromArgb(44,62,80);
            this.lblMostrando.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblBuscar);
            this.Controls.Add(this.txtBuscarGuia);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.btnMostrar);
            this.Controls.Add(this.btnOrdenar);
            this.Controls.Add(this.dgvRegistros);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblMostrando);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(255,255,255);
            this.ClientSize = new Size(970, 465);
            this.Name = "FrmConsultar";
            this.Text = "FrmConsultar";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Load += new EventHandler(this.FrmConsultar_Load);
            this.ResumeLayout(false);
        }

        // Controles creados por el diseñador de Windows Forms.
        private Label lblTitulo;
        private Label lblBuscar;
        private TextBox txtBuscarGuia;
        private Button btnBuscar;
        private Button btnMostrar;
        private Button btnOrdenar;
        private DataGridView dgvRegistros;
        private Label lblTotal;
        private Label lblMostrando;
    }
}
