namespace ControlRecepcionMass
{
    // Un objeto representa un producto recibido dentro de una guía.
    public class RegistroRecepcion
    {
        public string NumeroGuia = "";
        public string RUC = "";
        public string Proveedor = "";
        public string Fecha = "";
        public string Codigo = "";
        public string Producto = "";
        public int CantidadGuia;
        public int CantidadRecibida;
        public int Faltante;
        public string Estado = "";
        public string Observacion = "";
    }
}
