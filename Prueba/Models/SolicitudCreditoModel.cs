namespace Prueba.Models
{
    public class SolicitudCreditoModel
    {
        public TipoSolicitud tipoSolicitud {  get; set; }
    }

    public class DatosCredito
    {
        string monto { get; set; }
        string plazoMeses { get; set; }
        string tasaAnual { get; set; }
        string destino { get; set; }
        string moneda { get; set; }
    }

    public class TipoSolicitud
    {
        public solicitante individual { get; set; }
        public List<solicitante> grupal { get; set; }

    }

    public class solicitante
    {
        public string nombre { get; set; }
        public string rfc { get; set; }
        public string curp { get; set; }
        public string ingresoMensual { get; set; }
        public string domicilio { get; set; }
    }

}
