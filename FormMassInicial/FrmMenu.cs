using System;
using System.Windows.Forms;

namespace ControlRecepcionMass
{
    public partial class FrmMenu : Form
    {
        public FrmMenu()
        {
            InitializeComponent();
        }

        // R09: abrir una ventana secundaria dentro del panel principal.
        private void AbrirFormulario(Form ventana)
        {
            if (panelContenido.Controls.Count > 0)
            {
                panelContenido.Controls[0].Dispose();
                panelContenido.Controls.Clear();
            }

            ventana.TopLevel = false;
            ventana.FormBorderStyle = FormBorderStyle.None;
            ventana.Dock = DockStyle.Fill;
            panelContenido.Controls.Add(ventana);
            ventana.Show();
        }

        private void FrmMenu_Load(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmInicio());
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmInicio());
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmRegistrar());
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmConsultar());
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
