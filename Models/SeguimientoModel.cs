using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utils;

namespace Softhouse.SigaMobile.Management.Models
{
	public class SeguimientoModel
	{
		public int IdCliente { get; set; }
		public DateTime? FechaSeguimiento { get; set; }
		public decimal Total { get; set; }
		public decimal Latitud { get; set; }
		public decimal Longitud { get; set; }
        public string NombreCliente { get; set; }
		public string NroVendedor { get; set; }
		public string NombreVendedor { get; set; }
		public bool IsDirectSale { get; set; }
		public int IdWorkDay { get; set; }
		public string Origen { get; set; }
		public decimal LatitudCliente { get; set; }
		public decimal LongitudCliente { get; set; }
		[JsonIgnore]
		public string StrTotal => "$ " + AspNetUtils.ToStringDecimal(Total, true, "es-AR", 2);

        public string DireccionCliente { get; set; }
		public int CantidadItems { get; set; }
        public string MotivoNoCompra { get; set; }
    }
}
