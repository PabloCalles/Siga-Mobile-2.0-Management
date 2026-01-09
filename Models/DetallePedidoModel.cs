using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Softhouse.SigaMobile.Management.Models
{
    public class DetallePedidoModel
    {
        public int Id { get; set; }
        [JsonProperty("ip")]
        public int IdPedido { get; set; }
        [JsonProperty("ca")]
        public string CodigoArticulo { get; set; }
        [JsonProperty("cn")]
        public decimal Cantidad { get; set; }
        [JsonProperty("pu")]
        public decimal PrecioUnitario { get; set; }
        [JsonProperty("to")]
        public decimal Total { get; set; }
        [JsonProperty("co")]
        public decimal CostoNeto { get; set; }
        [JsonProperty("de")]
        public decimal Descuento { get; set; }
        [JsonProperty("ii")]
        public decimal ImpInt { get; set; }
        [JsonProperty("pi")]
        public decimal Poriva { get; set; }
        [JsonProperty("it")]
        public bool IsITF { get; set; }
        [JsonProperty("cb")]
        public string CodigoBarra { get; set; }
        [JsonProperty("na")]
        public string NombreArticulo { get;  set; }
    }
}
