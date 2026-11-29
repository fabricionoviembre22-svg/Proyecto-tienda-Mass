using System;
using System.Windows.Forms;

namespace ControlRecepcionMass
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

        // R05: muestra todas las posiciones usadas del arreglo.
        private void MostrarTodos()
        {
            dgvRegistros.Rows.Clear();
            for (int i = 0; i < Datos.Total; i++)
            {
                AgregarFila(Datos.Registros[i]);
            }
            lblTotal.Text = "Registros guardados: " + Datos.Total;
            lblMostrando.Text = "Filas visibles: " + dgvRegistros.Rows.Count;
        }

        private void AgregarFila(RegistroRecepcion d)
        {
            dgvRegistros.Rows.Add(d.NumeroGuia, d.RUC, d.Proveedor, d.Fecha,
                d.Codigo, d.Producto, d.CantidadGuia, d.CantidadRecibida,
                d.Faltante, d.Estado, d.Observacion);
        }

        // R06: búsqueda secuencial con for e if.
        private void BuscarPorGuia(string guia)
        {
            dgvRegistros.Rows.Clear();
            int encontrados = 0;
            for (int i = 0; i < Datos.Total; i++)
            {
                if (Datos.Registros[i].NumeroGuia.ToUpper() == guia.ToUpper())
                {
                    AgregarFila(Datos.Registros[i]);
                    encontrados++;
                }
            }
            lblMostrando.Text = "Filas visibles: " + encontrados;
            if (encontrados == 0)
                MessageBox.Show("No se encontró la guía " + guia);
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string guia = txtBuscarGuia.Text.Trim();
            if (guia == "")
            {
                MessageBox.Show("Ingresa una guía para buscar.");
                return;
            }
            BuscarPorGuia(guia);
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            txtBuscarGuia.Clear();
            MostrarTodos();
        }

        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            Datos.OrdenarRegistros();
            if (Datos.GuardarArchivo() == true)
            {
                txtBuscarGuia.Clear();
                MostrarTodos();
                MessageBox.Show("Registros ordenados por número de guía.");
            }
        }
    }
}
