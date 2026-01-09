using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Softhouse.SigaMobile.Management.Models
{
    public class DetallePagosRecibosModel
    {
        public int CodigoPago { get;  set; }
        public string CheckNumber { get;  set; }
        public int CodigoBanco { get;  set; }
        public DateTime? FechaPago { get;  set; }
        public DateTime? FechaVencimiento { get;  set; }
        public decimal TotalPago { get; set; }
        public int Id { get; set; }
    }
}