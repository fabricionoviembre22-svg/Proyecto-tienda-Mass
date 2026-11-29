using System;
using System.Drawing;
using System.Windows.Forms;

namespace ControlRecepcionMass
{
    public partial class FrmInicio
    {
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.lblTitulo = new Label();
            this.lblDescr = new Label();
            this.lblPaso1 = new Label();
            this.lblPaso2 = new Label();
            this.lblPaso3 = new Label();
            this.lblTotal = new Label();
            this.lblNota = new Label();
            // lblTitulo
            this.lblTitulo.Location = new Point(45, 40);
            this.lblTitulo.Size = new Size(840, 48);
            this.lblTitulo.Text = "BIENVENIDO AL SISTEMA";
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.AutoSize = false;
            this.lblTitulo.ForeColor = Color.FromArgb(33,113,77);
            this.lblTitulo.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            // lblDescr
            this.lblDescr.Location = new Point(45, 101);
            this.lblDescr.Size = new Size(875, 32);
            this.lblDescr.Text = "Este programa sirve para registrar y consultar la mercadería recibida.";
            this.lblDescr.Name = "lblDescr";
            this.lblDescr.AutoSize = false;
            this.lblDescr.ForeColor = Color.FromArgb(46,64,58);
            this.lblDescr.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            // lblPaso1
            this.lblPaso1.Location = new Point(55, 166);
            this.lblPaso1.Size = new Size(860, 38);
            this.lblPaso1.Text = "1. Presiona REGISTRAR para ingresar los datos de la guía y del producto.";
            this.lblPaso1.Name = "lblPaso1";
            this.lblPaso1.AutoSize = false;
            this.lblPaso1.ForeColor = Color.FromArgb(44,62,80);
            this.lblPaso1.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            // lblPaso2
            this.lblPaso2.Location = new Point(55, 215);
            this.lblPaso2.Size = new Size(860, 38);
            this.lblPaso2.Text = "2. Presiona CONSULTAR para ver, buscar y ordenar los registros.";
            this.lblPaso2.Name = "lblPaso2";
            this.lblPaso2.AutoSize = false;
            this.lblPaso2.ForeColor = Color.FromArgb(44,62,80);
            this.lblPaso2.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            // lblPaso3
            this.lblPaso3.Location = new Point(55, 264);
            this.lblPaso3.Size = new Size(860, 38);
            this.lblPaso3.Text = "3. La información se guarda automáticamente en un archivo TXT.";
            this.lblPaso3.Name = "lblPaso3";
            this.lblPaso3.AutoSize = false;
            this.lblPaso3.ForeColor = Color.FromArgb(44,62,80);
            this.lblPaso3.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            // lblTotal
            this.lblTotal.Location = new Point(55, 338);
            this.lblTotal.Size = new Size(820, 42);
            this.lblTotal.Text = "Productos registrados: 0";
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.AutoSize = false;
            this.lblTotal.ForeColor = Color.FromArgb(33,113,77);
            this.lblTotal.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            // lblNota
            this.lblNota.Location = new Point(55, 402);
            this.lblNota.Size = new Size(850, 28);
            this.lblNota.Text = "No es un sistema oficial de la empresa: es un proyecto para el curso.";
            this.lblNota.Name = "lblNota";
            this.lblNota.AutoSize = false;
            this.lblNota.ForeColor = Color.FromArgb(96,106,108);
            this.lblNota.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblDescr);
            this.Controls.Add(this.lblPaso1);
            this.Controls.Add(this.lblPaso2);
            this.Controls.Add(this.lblPaso3);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblNota);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(255,255,255);
            this.ClientSize = new Size(970, 465);
            this.Name = "FrmInicio";
            this.Text = "FrmInicio";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Load += new EventHandler(this.FrmInicio_Load);
            this.ResumeLayout(false);
        }

        // Controles creados por el diseñador de Windows Forms.
        private Label lblTitulo;
        private Label lblDescr;
        private Label lblPaso1;
        private Label lblPaso2;
        private Label lblPaso3;
        private Label lblTotal;
        private Label lblNota;
    }
}
