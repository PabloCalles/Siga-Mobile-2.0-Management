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
	public class PedidoModel
	{
        [Display(Name = "Número")]
        public int Id { get; set; }
		[JsonProperty("cl")]
		public int IdCliente { get; set; }
		[DataType(DataType.Date)]
		[Display(Name = "Fecha")]
		[DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
		[JsonProperty("fe")]
		public DateTime? FechaPedido { get; set; }
		[JsonProperty("tn")]
		public decimal TotalNeto { get; set; }
		[JsonProperty("su")]
		public int IdSucursal { get; set; }
		[JsonProperty("ii")]
		public decimal Impint { get; set; }
		[JsonProperty("tc")]
		public decimal TotalComprobante { get; set; }
		[JsonProperty("iu")]
		public int IdUsuario { get; set; }
		[JsonProperty("cv")]
        public string Codvta { get; set; }
        [Display(Name = "Condición de Venta")]
        public string CodvtaStr => Codvta == "2" ? "Cuenta Corriente" : "Contado";

        [JsonProperty("td")]
		public decimal TotalDescuento { get; set; }
		[JsonProperty("en")]
		public bool Enviado { get; set; }
		[JsonProperty("no")]
		public string Nota { get; set; }
		[JsonProperty("dn")]
		public string Destino { get; set; }
        [Display(Name = "Destino")]
        public string DestinoStr => Destino=="2"? "Depósito": "Transporte";
        [JsonProperty("ti")]
		public decimal TotalItems { get; set; }
		[JsonProperty("tr")]
		public decimal TotalRecargo { get; set; }
		[JsonProperty("ep")]
		public string EmailProporcionado { get; set; }
		[JsonProperty("tp")]
		public string TelefonoProporcionado { get; set; }
		[JsonProperty("la")]
		public decimal Latitud { get; set; }
		[JsonProperty("lo")]
		public decimal Longitud { get; set; }
		[JsonProperty("dt")]
		public IList<DetallePedidoModel> Items { get; set; }
		[JsonProperty("ie")]
		public int IdEmpresa { get; set; }
		[JsonProperty("il")]
		public int IdLista { get; set; }
		[JsonProperty("nc")]
        [Display(Name = "Nombre Cliente")]
        public string NombreCliente { get; set; }
		public string NombreUsuario { get; set; }
		[JsonProperty("ve")]
		public string NroVendedor { get; set; }
		[JsonIgnore]
        [Display(Name = "Total Pedido")]
        public string StrTotal => "$ " + AspNetUtils.ToStringDecimal(TotalComprobante, true, "es-AR", 2);
		[JsonIgnore]
        [Display(Name = "Cantidad de Items")]
        public string CountItems => Items.Count().ToString();
		[JsonIgnore]
        [Display(Name = "Vendedor")]
        public string NombreVendedor { get; set; }
		public DateTime? CreateDate { get; set; }
		[JsonIgnore]
        [Display(Name = "Inicio")]
        public string HoraInicio => FechaPedido.Value.Hour.ToString("00")
			+ ":" + FechaPedido.Value.Minute.ToString("00")
			+ ":" + FechaPedido.Value.Second.ToString("00");
        [JsonIgnore]
        public string Duracion
        {
            get
            {
                if (!CreateDate.HasValue) { CreateDate = FechaPedido; }
                return CreateDate.Value.Subtract(FechaPedido.Value).Hours.ToString("00")
+ ":" + CreateDate.Value.Subtract(FechaPedido.Value).Minutes.ToString("00")
+ ":" + CreateDate.Value.Subtract(FechaPedido.Value).Seconds.ToString("00");
            }
        }

		[JsonProperty("ds")]
		public bool IsDirectSale { get; set; }
		[JsonProperty("iw")]
		public int IdWorkDay { get; set; }
		[JsonProperty("lac")]
		public decimal LatitudCliente { get; set; }
		[JsonProperty("loc")]
		public decimal LongitudCliente { get; set; }
        [JsonIgnore]
        [Display(Name = "Dirección Cliente")]
        public string DireccionCliente { get; set; }
        public int IdZona { get; set; }
        [JsonProperty("to")]
        public string Token { get; set; }
        [JsonIgnore]
        [Display(Name = "Zona")]
        public string NombreZona { get; set; }
        [JsonProperty("ipi")]
        public decimal ImpperIIBB { get; set; }
        [JsonProperty("ppi")]
        public decimal PorperIIBB { get; set; }

    }
}
