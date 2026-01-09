using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Softhouse.SigaMobile.Management.Models
{
    public class NoCompraModel
    {
        public int Id { get; set; }
        public string IdCliente { get; set; }
        public string NombreCliente { get; set; }
        public int IdMotivo { get; set; }
        public string NombreMotivo { get; set; }
        public int IdUsuario { get; set; }
        [DataType(DataType.Date)]
        [Display(Name = "Fecha")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? FechaMotivo { get; set; }
        public int IdEmpresa { get; set; }
        public decimal Latitud { get; set; }
        public decimal Longitud { get; set; }
        public bool Enviado { get;  set; }
        public string Nota { get; set; }
        public int IdSucursal { get; set; }
        public string NombreUsuario { get; set; }
        public string NroVendedor { get; set; }
        [JsonIgnore]
        public string NombreVendedor { get; set; }
        public DateTime? CreateDate { get; set; }
        [JsonIgnore]
        public string HoraInicio => FechaMotivo.Value.Hour.ToString("00")
            + ":" + FechaMotivo.Value.Minute.ToString("00")
            + ":" + FechaMotivo.Value.Second.ToString("00");
        [JsonIgnore]
        public string Duracion
        {
            get
            {
                if (!CreateDate.HasValue) { CreateDate = FechaMotivo; }

                return CreateDate.Value.Subtract(FechaMotivo.Value).Hours.ToString("00")
+ ":" + CreateDate.Value.Subtract(FechaMotivo.Value).Minutes.ToString("00")
+ ":" + CreateDate.Value.Subtract(FechaMotivo.Value).Seconds.ToString("00");
            }
        }

        public bool IsDirectSale { get; set; }
        public int IdWorkDay { get; set; }
        public decimal LatitudCliente { get; set; }
        public decimal LongitudCliente { get; set; }
        [JsonIgnore]
        public string DireccionCliente { get; set; }
        public int IdZona { get; set; }
    }
}
