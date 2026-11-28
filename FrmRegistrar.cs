using System;
using System.Windows.Forms;

namespace TiendaMassssss
{
    public partial class FrmRegistrar : Form
    {
        public FrmRegistrar()
        {
            InitializeComponent();
        }

        private bool ValidarCampos()
        {
            string guia = txtGuia.Text.Trim();
            string ruc = txtRUC.Text.Trim();
            string proveedor = txtProveedor.Text.Trim();
            string fecha = txtFecha.Text.Trim();
            string codigo = txtCodigo.Text.Trim();
            string producto = txtProducto.Text.Trim();
            string strEnviada = txtEnviada.Text.Trim();
            string strRecibida = txtRecibida.Text.Trim();

            if (guia == "" || proveedor == "" || fecha == "" || codigo == "" || producto == "")
            {
                MessageBox.Show("Todos los campos son obligatorios.");
                return false;
            }

            if (ruc.Length != 11 || Datos.EsSoloNumeros(ruc) == false)
            {
                MessageBox.Show("El RUC debe tener exactamente 11 números.");
                return false;
            }

            if (Datos.EsSoloNumeros(strEnviada) == false || Datos.EsSoloNumeros(strRecibida) == false)
            {
                MessageBox.Show("Las cantidades deben ser números enteros positivos.");
                return false;
            }

            int enviada = int.Parse(strEnviada);
            int recibida = int.Parse(strRecibida);

            if (enviada <= 0)
            {
                MessageBox.Show("La cantidad según guía debe ser mayor a 0.");
                return false;
            }

            if (recibida > enviada)
            {
                MessageBox.Show("La cantidad recibida no puede ser mayor a la enviada.");
                return false;
            }

            if (Datos.ExisteProductoEnGuia(guia, codigo) == true)
            {
                MessageBox.Show("Ese producto ya fue registrado en esta guía.");
                return false;
            }

            return true;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (Datos.Total >= Datos.MAX)
            {
                MessageBox.Show("Se alcanzó el límite máximo de registros.");
                return;
            }

            if (ValidarCampos() == false)
            {
                return;
            }

            string guia = txtGuia.Text.Trim();
            string ruc = txtRUC.Text.Trim();
            string proveedor = txtProveedor.Text.Trim();
            string fecha = txtFecha.Text.Trim();
            string codigo = txtCodigo.Text.Trim();
            string producto = txtProducto.Text.Trim();
            int enviada = int.Parse(txtEnviada.Text.Trim());
            int recibida = int.Parse(txtRecibida.Text.Trim());

            Datos.AgregarRegistro(guia, ruc, proveedor, fecha, codigo, producto, enviada, recibida);

            int faltante = Datos.CalcularFaltante(enviada, recibida);
            string estado = Datos.DeterminarEstado(faltante);

            lblResultado.Text = "Estado: " + estado + " | Faltantes: " + faltante;
            MessageBox.Show("Registro guardado con éxito.");
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtGuia.Clear();
            txtRUC.Clear();
            txtProveedor.Clear();
            txtFecha.Clear();
            txtCodigo.Clear();
            txtProducto.Clear();
            txtEnviada.Clear();
            txtRecibida.Clear();
            txtGuia.Focus();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            lblResultado.Text = "Complete los datos para registrar.";
        }

        private void FrmRegistrar_Load(object sender, EventArgs e)
        {

        }
    }
}
