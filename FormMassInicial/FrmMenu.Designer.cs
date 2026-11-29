using System;
using System.Drawing;
using System.Windows.Forms;

namespace ControlRecepcionMass
{
    public partial class FrmMenu
    {
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.lblMarca = new Label();
            this.lblSub = new Label();
            this.btnInicio = new Button();
            this.btnRegistrar = new Button();
            this.btnConsultar = new Button();
            this.btnSalir = new Button();
            this.panelContenido = new Panel();
            this.lblPie = new Label();
            // lblMarca
            this.lblMarca.Location = new Point(24, 16);
            this.lblMarca.Size = new Size(650, 40);
            this.lblMarca.Text = "TIENDA MASS | Sistema académico";
            this.lblMarca.Name = "lblMarca";
            this.lblMarca.AutoSize = false;
            this.lblMarca.ForeColor = Color.FromArgb(25,86,57);
            this.lblMarca.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            // lblSub
            this.lblSub.Location = new Point(24, 54);
            this.lblSub.Size = new Size(700, 25);
            this.lblSub.Text = "CONTROL DE RECEPCIÓN DE MERCADERÍA";
            this.lblSub.Name = "lblSub";
            this.lblSub.AutoSize = false;
            this.lblSub.ForeColor = Color.FromArgb(75,96,91);
            this.lblSub.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            // btnInicio
            this.btnInicio.Location = new Point(20, 99);
            this.btnInicio.Size = new Size(180, 45);
            this.btnInicio.Text = "INICIO";
            this.btnInicio.Name = "btnInicio";
            this.btnInicio.ForeColor = Color.FromArgb(255,255,255);
            this.btnInicio.BackColor = Color.FromArgb(51,121,84);
            this.btnInicio.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnInicio.UseVisualStyleBackColor = false;
            this.btnInicio.FlatStyle = FlatStyle.Flat;
            this.btnInicio.FlatAppearance.BorderSize = 0;
            this.btnInicio.Cursor = Cursors.Hand;
            this.btnInicio.Click += new EventHandler(this.btnInicio_Click);
            // btnRegistrar
            this.btnRegistrar.Location = new Point(215, 99);
            this.btnRegistrar.Size = new Size(180, 45);
            this.btnRegistrar.Text = "REGISTRAR";
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.ForeColor = Color.FromArgb(255,255,255);
            this.btnRegistrar.BackColor = Color.FromArgb(51,121,84);
            this.btnRegistrar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnRegistrar.UseVisualStyleBackColor = false;
            this.btnRegistrar.FlatStyle = FlatStyle.Flat;
            this.btnRegistrar.FlatAppearance.BorderSize = 0;
            this.btnRegistrar.Cursor = Cursors.Hand;
            this.btnRegistrar.Click += new EventHandler(this.btnRegistrar_Click);
            // btnConsultar
            this.btnConsultar.Location = new Point(410, 99);
            this.btnConsultar.Size = new Size(180, 45);
            this.btnConsultar.Text = "CONSULTAR";
            this.btnConsultar.Name = "btnConsultar";
            this.btnConsultar.ForeColor = Color.FromArgb(255,255,255);
            this.btnConsultar.BackColor = Color.FromArgb(51,121,84);
            this.btnConsultar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnConsultar.UseVisualStyleBackColor = false;
            this.btnConsultar.FlatStyle = FlatStyle.Flat;
            this.btnConsultar.FlatAppearance.BorderSize = 0;
            this.btnConsultar.Cursor = Cursors.Hand;
            this.btnConsultar.Click += new EventHandler(this.btnConsultar_Click);
            // btnSalir
            this.btnSalir.Location = new Point(785, 99);
            this.btnSalir.Size = new Size(205, 45);
            this.btnSalir.Text = "SALIR";
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.ForeColor = Color.FromArgb(255,255,255);
            this.btnSalir.BackColor = Color.FromArgb(89,102,100);
            this.btnSalir.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.FlatStyle = FlatStyle.Flat;
            this.btnSalir.FlatAppearance.BorderSize = 0;
            this.btnSalir.Cursor = Cursors.Hand;
            this.btnSalir.Click += new EventHandler(this.btnSalir_Click);
            // panelContenido
            this.panelContenido.Location = new Point(20, 164);
            this.panelContenido.Size = new Size(970, 465);
            this.panelContenido.Name = "panelContenido";
            this.panelContenido.BackColor = Color.FromArgb(255,255,255);
            this.panelContenido.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            // lblPie
            this.lblPie.Location = new Point(25, 642);
            this.lblPie.Size = new Size(920, 26);
            this.lblPie.Text = "Fundamentos de Programación  •  C# / Windows Forms / .NET 10  •  Prototipo educativo";
            this.lblPie.Name = "lblPie";
            this.lblPie.AutoSize = false;
            this.lblPie.ForeColor = Color.FromArgb(104,116,112);
            this.lblPie.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.Controls.Add(this.lblMarca);
            this.Controls.Add(this.lblSub);
            this.Controls.Add(this.btnInicio);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.btnConsultar);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.panelContenido);
            this.Controls.Add(this.lblPie);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(245,248,247);
            this.ClientSize = new Size(1016, 685);
            this.Name = "FrmMenu";
            this.Text = "FrmMenu";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Load += new EventHandler(this.FrmMenu_Load);
            this.ResumeLayout(false);
        }

        // Controles creados por el diseñador de Windows Forms.
        private Label lblMarca;
        private Label lblSub;
        private Button btnInicio;
        private Button btnRegistrar;
        private Button btnConsultar;
        private Button btnSalir;
        private Panel panelContenido;
        private Label lblPie;
    }
}
