using System;
using System.Collections.Generic;
using System.Text;

namespace TiendaMassssss
{
    public static class Datos
    {
        public const int MAX = 300;
        public static string[] Guias = new string[MAX];
        public static string[] Rucs = new string[MAX];
        public static string[] Proveedores = new string[MAX];
        public static string[] Fechas = new string[MAX];
        public static string[] Codigos = new string[MAX];
        public static string[] Productos = new string[MAX];
        public static int[] CantidadesGuia = new int[MAX];
        public static int[] CantidadesRecibidas = new int[MAX];
        public static int[] Faltantes = new int[MAX];
        public static string[] Estados = new string[MAX];

        public static int Total = 0;

        public static bool EsSoloNumeros(string texto)
        {
            if (texto == "")
                return false;

            for (int i = 0; i < texto.Length; i++)
            {
                if (texto[i] < '0' || texto[i] > '9')
                {
                    return false;
                }
            }
            return true;
        }

        public static bool ExisteProductoEnGuia(string guia, string codigo)
        {
            for (int i = 0; i < Total; i++)
            {
                if (Guias[i].ToUpper() == guia.ToUpper() &&
                    Codigos[i].ToUpper() == codigo.ToUpper())
                {
                    return true;
                }
            }
            return false;
        }

        public static int CalcularFaltante(int enviada, int recibida)
        {
            return enviada - recibida;
        }

        public static string DeterminarEstado(int faltante)
        {
            if (faltante == 0)
                return "CONFORME";
            else
                return "CON FALTANTE";
        }

        public static void AgregarRegistro(string guia, string ruc, string proveedor,
            string fecha, string codigo, string producto, int cantGuia, int cantRecibida)
        {
            int faltante = CalcularFaltante(cantGuia, cantRecibida);
            string estado = DeterminarEstado(faltante);

            Guias[Total] = guia;
            Rucs[Total] = ruc;
            Proveedores[Total] = proveedor;
            Fechas[Total] = fecha;
            Codigos[Total] = codigo;
            Productos[Total] = producto;
            CantidadesGuia[Total] = cantGuia;
            CantidadesRecibidas[Total] = cantRecibida;
            Faltantes[Total] = faltante;
            Estados[Total] = estado;

            Total++;
        }

        public static void OrdenarPorGuia()
        {
            for (int i = 0; i < Total - 1; i++)
            {
                for (int j = 0; j < Total - 1 - i; j++)
                {
                    if (Guias[j].ToUpper().CompareTo(Guias[j + 1].ToUpper()) > 0)
                    {
                        Intercambiar(j, j + 1);
                    }
                }
            }
        }

        private static void Intercambiar(int a, int b)
        {
            string tempStr;
            int tempInt;

            tempStr = Guias[a]; Guias[a] = Guias[b]; Guias[b] = tempStr;
            tempStr = Rucs[a]; Rucs[a] = Rucs[b]; Rucs[b] = tempStr;
            tempStr = Proveedores[a]; Proveedores[a] = Proveedores[b]; Proveedores[b] = tempStr;
            tempStr = Fechas[a]; Fechas[a] = Fechas[b]; Fechas[b] = tempStr;
            tempStr = Codigos[a]; Codigos[a] = Codigos[b]; Codigos[b] = tempStr;
            tempStr = Productos[a]; Productos[a] = Productos[b]; Productos[b] = tempStr;
            tempStr = Estados[a]; Estados[a] = Estados[b]; Estados[b] = tempStr;

            tempInt = CantidadesGuia[a]; CantidadesGuia[a] = CantidadesGuia[b]; CantidadesGuia[b] = tempInt;
            tempInt = CantidadesRecibidas[a]; CantidadesRecibidas[a] = CantidadesRecibidas[b]; CantidadesRecibidas[b] = tempInt;
            tempInt = Faltantes[a]; Faltantes[a] = Faltantes[b]; Faltantes[b] = tempInt;
        }
    }
}