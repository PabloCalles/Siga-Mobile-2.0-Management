using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Softhouse.SigaMobile.Management.Models
{
    public class DetalleRecepcionMercaderiaModel
    {
        public int Id { get; set; }
        public string CodigoArticulo { get; set; }
        public string CodigoBarra { get; set; }
        public decimal Cantidad { get; set; }
        public decimal Unidades { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal CantidadBonificada { get; set; }
        public decimal CantidadPedida { get; set; }
        public decimal Total { get; set; }
        public decimal UnidadxBulto { get; set; }
        public int NumeroRecepcion { get; set; }
        public DateTime? FechaElaboracion { get; set; }
        public DateTime? FechaVencimiento { get; set; }
        public int NroItem { get; set; }
        public decimal PorcentajeIva { get; set; }
        public string NombreArticulo { get; set; }
    }
}