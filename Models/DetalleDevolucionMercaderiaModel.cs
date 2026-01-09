using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Softhouse.SigaMobile.Management.Models
{
    public class DetalleDevolucionMercaderiaModel
    {
        public int Id { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public DateTime? LowDate { get; set; }
        public string CodigoArticulo { get; set; }
        public string CodigoBarra { get; set; }
        public decimal Cantidad { get; set; }
        public decimal Unidades { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal CantidadBonificada { get; set; }
        public decimal Costo { get; set; }
        public decimal Total { get; set; }
        public decimal UnidadxBulto { get; set; }
        public int NumeroDevolucion { get; set; }
        public DateTime? FechaElaboracion { get; set; }
        public DateTime? FechaVencimiento { get; set; }
        public int NroItem { get; set; }
        public decimal PorcentajeIva { get; set; }
        public string NombreArticulo { get; set; }
    }
}