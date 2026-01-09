using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Softhouse.SigaMobile.Management.Models
{
    public class DetalleRemitoInternoModel
    {
        public int Id { get; set; }
        public string CodigoArticulo { get; set; }
        public string CodigoBarra { get; set; }
        public decimal Cantidad { get; set; }
        public decimal Unidades { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Neto { get; set; }
        public decimal PorcentajeIva { get; set; }
        public decimal ImporteIva { get; set; }
        public decimal Total { get; set; }
        public int IdRemito { get; set; }
        public DateTime? FechaElaboracion { get; set; }
        public DateTime? FechaVencimiento { get; set; }
        public string NombreArticulo { get; set; }
    }
}