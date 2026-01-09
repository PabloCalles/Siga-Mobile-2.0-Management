using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using Utils;

namespace Softhouse.SigaMobile.Management.Models
{
    public class JornadaLaboralModel
    {
        public int Id { get; set; }
        public int CodigoVendedor { get; set; }
        public  int CodigoZona { get; set; }
        public  DateTime? FechaApertura { get; set; }
        public  DateTime? FechaCierre { get; set; }
        public  int CantidadPedido { get; set; }
        public  int CantidadRecibo { get; set; }
        public  int CantidadNoCompra { get; set; }
        public  decimal MontoApertura { get; set; }
        public  decimal TotalPedido { get; set; }
        public  decimal TotalRecibo { get; set; }
        public  int IdEmpresa { get; set; }
        public int IdUsuario { get; set; }
        [JsonIgnore]
        public string NombreVendedor { get; set; }
        [JsonIgnore]
        [Display(Name = "Total Pedido")]
        public string StrTotalPedido => "$ " + AspNetUtils.ToStringDecimal(TotalPedido, true, "es-AR", 2);

    }
}