using System;
using System.Windows.Forms;

namespace ControlRecepcionMass
{
    public partial class FrmRegistrar : Form
    {
        public FrmRegistrar()
        {
            InitializeComponent();
        }

        // R02: condiciones sencillas que evitan datos incorrectos.
        private bool ValidarDatos()
        {
            string guia = txtGuia.Text.Trim();
            string ruc = txtRUC.Text.Trim();
            string proveedor = txtProveedor.Text.Trim();
            string codigo = txtCodigo.Text.Trim();
            string producto = txtProducto.Text.Trim();
            string observacion = txtObservacion.Text.Trim();

            if (guia == "" || proveedor == "" || codigo == "" || producto == "")
            {
                MessageBox.Show("Completa guía, proveedor, código y producto.");
                return false;
            }

            if (ruc.Length != 11)
            {
                MessageBox.Show("El RUC debe tener 11 dígitos.");
                return false;
            }

            for (int i = 0; i < ruc.Length; i++)
            {
                if (ruc[i] < '0' || ruc[i] > '9')
                {
                    MessageBox.Show("El RUC debe contener solo números.");
                    return false;
                }
            }

            string textos = guia + proveedor + codigo + producto + observacion;
            if (textos.Contains("|") || textos.Contains("\n") || textos.Contains("\r"))
            {
                MessageBox.Show("No escribas | ni saltos de línea.");
                return false;
            }

            if (dtpFecha.Value.Date > DateTime.Today)
            {
                MessageBox.Show("La fecha no puede ser futura.");
                return false;
            }

            if (nudEnviada.Value <= 0 || nudRecibida.Value > nudEnviada.Value)
            {
                MessageBox.Show("Revisa las cantidades enviadas y recibidas.");
                return false;
            }

            return true;
        }

        // R01: almacenar un registro en el arreglo y en el TXT.
        private void RegistrarRecepcion()
        {
            if (ValidarDatos() == false)
                return;

            if (Datos.Total >= 200)
            {
                MessageBox.Show("Solo se pueden guardar 200 registros.");
                return;
            }

            if (Datos.ExisteClave(txtGuia.Text.Trim(), txtCodigo.Text.Trim()))
            {
                MessageBox.Show("Este producto ya está registrado en esa guía.");
                return;
            }

            RegistroRecepcion d = new RegistroRecepcion();
            d.NumeroGuia = txtGuia.Text.Trim();
            d.RUC = txtRUC.Text.Trim();
            d.Proveedor = txtProveedor.Text.Trim();
            d.Fecha = dtpFecha.Value.ToString("yyyy-MM-dd");
            d.Codigo = txtCodigo.Text.Trim();
            d.Producto = txtProducto.Text.Trim();
            d.CantidadGuia = (int)nudEnviada.Value;
            d.CantidadRecibida = (int)nudRecibida.Value;
            d.Observacion = txtObservacion.Text.Trim();
            d.Faltante = Datos.CalcularFaltante(d.CantidadGuia, d.CantidadRecibida);
            d.Estado = Datos.ObtenerEstado(d.Faltante);

            Datos.Registros[Datos.Total] = d;
            Datos.Total++;

            if (Datos.GuardarArchivo() == false)
            {
                Datos.Total--;
                Datos.Registros[Datos.Total] = null;
                return;
            }

            lblResultado.Text = "Estado: " + d.Estado + " | Faltantes: " + d.Faltante;
            MessageBox.Show("Registro guardado correctamente.");
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtGuia.Clear();
            txtRUC.Clear();
            txtProveedor.Clear();
            txtCodigo.Clear();
            txtProducto.Clear();
            txtObservacion.Clear();
            dtpFecha.Value = DateTime.Today;
            nudEnviada.Value = 1;
            nudRecibida.Value = 0;
            txtGuia.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            RegistrarRecepcion();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            lblResultado.Text = "Completa los datos del producto.";
        }
    }
}
