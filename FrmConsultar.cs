using System;
using System.Windows.Forms;

namespace TiendaMassssss
{
    public partial class FrmConsultar : Form
    {
        public FrmConsultar()
        {
            InitializeComponent();
        }

        private void FrmConsultar_Load(object sender, EventArgs e)
        {
            MostrarTodos();
        }

        private void AgregarFilaTabla(int i)
        {
            dgvRegistros.Rows.Add(
                Datos.Guias[i],
                Datos.Rucs[i],
                Datos.Proveedores[i],
                Datos.Fechas[i],
                Datos.Codigos[i],
                Datos.Productos[i],
                Datos.CantidadesGuia[i],
                Datos.CantidadesRecibidas[i],
                Datos.Faltantes[i],
                Datos.Estados[i]
            );
        }

        private void MostrarTodos()
        {
            dgvRegistros.Rows.Clear();
            for (int i = 0; i < Datos.Total; i++)
            {
                AgregarFilaTabla(i);
            }
            lblTotal.Text = "Registros encontrados: " + dgvRegistros.Rows.Count;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string guiaBuscada = txtBuscarGuia.Text.Trim();
            if (guiaBuscada == "")
            {
                MessageBox.Show("Ingrese un número de guía.");
                return;
            }

            dgvRegistros.Rows.Clear();
            for (int i = 0; i < Datos.Total; i++)
            {
                if (Datos.Guias[i].ToUpper() == guiaBuscada.ToUpper())
                {
                    AgregarFilaTabla(i);
                }
            }

            lblTotal.Text = "Registros encontrados: " + dgvRegistros.Rows.Count;
            if (dgvRegistros.Rows.Count == 0)
            {
                MessageBox.Show("No se encontraron registros para esa guía.");
            }
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            txtBuscarGuia.Clear();
            MostrarTodos();
        }

        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            Datos.OrdenarPorGuia();
            MostrarTodos();
            MessageBox.Show("Registros ordenados alfabéticamente por guía.");
        }

        private void dgvRegistros_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtBuscarGuia_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
