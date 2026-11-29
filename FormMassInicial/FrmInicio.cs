using System;
using System.Windows.Forms;

namespace ControlRecepcionMass
{
    public partial class FrmInicio : Form
    {
        public FrmInicio()
        {
            InitializeComponent();
        }

        private void FrmInicio_Load(object sender, EventArgs e)
        {
            lblTotal.Text = "Productos registrados: " + Datos.Total;
        }
    }
}
