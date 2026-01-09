using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Softhouse.SigaMobile.Management.Models
{
    public class CobranzaModel
    {
        [Display(Name = "ID Cliente")]
        public int IdCliente { get; set; }
        [Display(Name = "Nombre Cliente")]
        public string NombreCliente { get; set; }
        [Display(Name = "Cuit Cliente")]
        public string CuitCliente { get; set; }
        [DataType(DataType.Date)]
        [Display(Name = "Fecha")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? FechaRecibo { get; set; }
        public int IdUsuario { get; set; }
        public IList<CurrentAccountsModel> Details { get; set; }
        public IList<DetallePagosRecibosModel> Payments { get; set; }
        public int IdSucursal { get;  set; }
        public int IdEmpresa { get;  set; }
        public decimal Latitud { get;  set; }
        public decimal Longitud { get;  set; }
        public decimal TotalRecibo { get;  set; }
        public int Id { get; set; }
        public bool Enviado { get; set; }
        public string NombreUsuario { get; set; }
        [Display(Name = "Numero Siga")]
        public string NumeroSiga { get; set; }
        public string NroVendedor { get; set; }
        [JsonIgnore]
        [Display(Name = "Total Recibo")]
        public string StrTotal => "$ " + Utils.AspNetUtils.ToStringDecimal(TotalRecibo, true, "es-AR", 2);
        [JsonIgnore]
        [Display(Name = "Cantidad de Items")]
        public string CountItems => Details.Count().ToString();
        [JsonIgnore]
        [Display(Name = "Vendedor")]
        public string NombreVendedor { get; set; }
        public DateTime? CreateDate { get; set; }
        [JsonIgnore]
        [Display(Name = "Inicio")]
        public string HoraInicio => FechaRecibo.Value.Hour.ToString("00")
            + ":" + FechaRecibo.Value.Minute.ToString("00")
            + ":" + FechaRecibo.Value.Second.ToString("00");
        [JsonIgnore]
        public string Duracion
        {
            get
            {
                if (!CreateDate.HasValue) { CreateDate = FechaRecibo; }
                return CreateDate.Value.Subtract(FechaRecibo.Value).Hours.ToString("00")
+ ":" + CreateDate.Value.Subtract(FechaRecibo.Value).Minutes.ToString("00")
+ ":" + CreateDate.Value.Subtract(FechaRecibo.Value).Seconds.ToString("00");
            }
        }

        public string Observacion { get; set; }
        public bool IsDirectSale { get; set; }
        public int IdWorkDay { get; set; }
        public decimal LatitudCliente { get; set; }
        public decimal LongitudCliente { get; set; }
        [JsonIgnore]
        [Display(Name = "Dirección Cliente")]
        public string DireccionCliente { get; set; }
        [Display(Name = "Recargo")]
        public decimal RecargoPunitorio { get; set; }
        [Display(Name = "Descuento")]
        public decimal DescuentoOtorgado { get; set; }
        public int IdZona { get; set; }
    }
}