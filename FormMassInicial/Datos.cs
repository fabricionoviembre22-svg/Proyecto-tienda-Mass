using System;
using System.IO;
using System.Windows.Forms;

namespace ControlRecepcionMass
{
    // Datos compartidos por los formularios. Solo usamos arreglo, for, if y métodos.
    public static class Datos
    {
        public static RegistroRecepcion[] Registros = new RegistroRecepcion[200];
        public static int Total = 0;

        public static string RutaArchivo = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "recepciones_mass.txt");

        // R03: no se repite el mismo producto dentro de la misma guía.
        public static bool ExisteClave(string guia, string codigo)
        {
            for (int i = 0; i < Total; i++)
            {
                if (Registros[i].NumeroGuia.ToUpper() == guia.ToUpper() &&
                    Registros[i].Codigo.ToUpper() == codigo.ToUpper())
                {
                    return true;
                }
            }
            return false;
        }

        // R04: método con parámetros y retorno.
        public static int CalcularFaltante(int cantidadGuia, int cantidadRecibida)
        {
            return cantidadGuia - cantidadRecibida;
        }

        public static string ObtenerEstado(int faltante)
        {
            if (faltante == 0)
                return "CONFORME";
            else
                return "CON FALTANTE";
        }

        // R07: ordenar alfabéticamente por guía y, en empate, por producto.
        public static void OrdenarRegistros()
        {
            for (int i = 0; i < Total - 1; i++)
            {
                for (int j = 0; j < Total - 1 - i; j++)
                {
                    string g1 = Registros[j].NumeroGuia.ToUpper();
                    string g2 = Registros[j + 1].NumeroGuia.ToUpper();
                    string p1 = Registros[j].Codigo.ToUpper();
                    string p2 = Registros[j + 1].Codigo.ToUpper();

                    if (g1.CompareTo(g2) > 0 ||
                        (g1 == g2 && p1.CompareTo(p2) > 0))
                    {
                        RegistroRecepcion temporal = Registros[j];
                        Registros[j] = Registros[j + 1];
                        Registros[j + 1] = temporal;
                    }
                }
            }
        }

        // R08: guardar todas las posiciones ocupadas del arreglo en un TXT.
        public static bool GuardarArchivo()
        {
            try
            {
                string[] lineas = new string[Total];
                for (int i = 0; i < Total; i++)
                {
                    RegistroRecepcion d = Registros[i];
                    lineas[i] = d.NumeroGuia + "|" + d.RUC + "|" + d.Proveedor + "|" +
                        d.Fecha + "|" + d.Codigo + "|" + d.Producto + "|" +
                        d.CantidadGuia + "|" + d.CantidadRecibida + "|" + d.Observacion;
                }
                File.WriteAllLines(RutaArchivo, lineas);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo guardar el archivo: " + ex.Message);
                return false;
            }
        }

        // R08: leer el archivo cuando se inicia la aplicación.
        public static void CargarArchivo()
        {
            if (File.Exists(RutaArchivo) == false)
                return;

            try
            {
                string[] lineas = File.ReadAllLines(RutaArchivo);
                Total = 0;
                int omitidas = 0;

                for (int i = 0; i < lineas.Length; i++)
                {
                    string[] partes = lineas[i].Split('|');
                    int cantidadGuia;
                    int cantidadRecibida;

                    if (partes.Length != 9)
                    {
                        omitidas++;
                        continue;
                    }

                    if (int.TryParse(partes[6], out cantidadGuia) == false ||
                        int.TryParse(partes[7], out cantidadRecibida) == false)
                    {
                        omitidas++;
                        continue;
                    }

                    if (Total >= 200 || partes[0] == "" || partes[1].Length != 11 ||
                        partes[2] == "" || partes[4] == "" || partes[5] == "" ||
                        cantidadGuia <= 0 || cantidadRecibida < 0 ||
                        cantidadRecibida > cantidadGuia ||
                        ExisteClave(partes[0], partes[4]))
                    {
                        omitidas++;
                        continue;
                    }

                    bool rucValido = true;
                    for (int j = 0; j < 11; j++)
                    {
                        if (partes[1][j] < '0' || partes[1][j] > '9')
                            rucValido = false;
                    }
                    if (rucValido == false)
                    {
                        omitidas++;
                        continue;
                    }

                    RegistroRecepcion d = new RegistroRecepcion();
                    d.NumeroGuia = partes[0];
                    d.RUC = partes[1];
                    d.Proveedor = partes[2];
                    d.Fecha = partes[3];
                    d.Codigo = partes[4];
                    d.Producto = partes[5];
                    d.CantidadGuia = cantidadGuia;
                    d.CantidadRecibida = cantidadRecibida;
                    d.Observacion = partes[8];
                    d.Faltante = CalcularFaltante(cantidadGuia, cantidadRecibida);
                    d.Estado = ObtenerEstado(d.Faltante);
                    Registros[Total] = d;
                    Total++;
                }

                if (omitidas > 0)
                    MessageBox.Show("Se omitieron " + omitidas + " líneas incorrectas del TXT.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo leer el archivo: " + ex.Message);
            }
        }
    }
}
