using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TiendaMassssss
{
    public partial class FrmMenu : Form
    {
        public FrmMenu()
        {
            InitializeComponent();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            FrmRegistrar ventana = new FrmRegistrar();
            ventana.ShowDialog();
            ActualizarContador();
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            FrmConsultar ventana = new FrmConsultar();
            ventana.ShowDialog();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FrmMenu_Load(object sender, EventArgs e)
        {
            ActualizarContador();
        }

        private void ActualizarContador()
        {
            lblTotal.Text = "Total de productos registrados: " + Datos.Total;
        }

        private void lblTotal_Click(object sender, EventArgs e)
        {

        }
    }

}
