using System;
using System.Collections.Generic;
using System.Text;

namespace Softhouse.SigaMobile.Management.Models
{
    public class EtiquetaModel
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string CodigoArticulo { get; set; }
        public string CodigoBarra { get; set; }
        public string DescripcionArticulo { get; set; }
        public int Cantidad { get; set; }
        public DateTime FechaRecepcion { get; set; }
        public DateTime FechaElaboracion { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public int IdDeposito { get; set; }
        public string NombreDeposito { get; set; }
        public int IdUsuario { get; set; }
        public bool Impresa { get; set; }
        public decimal Total { get; set; }
        public int IdLista { get;  set; }
        public int CodigoSucursal { get; set; }
    }
}
