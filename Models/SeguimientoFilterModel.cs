using PagedList;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Softhouse.SigaMobile.Entities
{
    public class SeguimientoFilterModel<T>
    {
        public List<T> Items { get; set; }
        [DataType(DataType.Date)]
        [Display(Name = "Fecha")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime FechaDesde { get; set; }
        [DataType(DataType.Date)]
        [Display(Name = "Fecha")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime FechaHasta { get; set; }
        public int IdEmpresa { get; set; }
        public int IdCliente { get; set; }
        public int IdVendedor { get; set; }
        public int IdMotivo { get; set; }
        public int IdZona { get; set; }
        public decimal TotalPedidos { get; set; }
        public decimal TotalRecibos { get; set; }
        public int CantidadPedidos { get; set; }
        public int CantidadRecibos { get; set; }
        public int CantidadNoCompras { get; set; }
        [DefaultValue(true)]
        public bool ShowOrders { get; set; }
        [DefaultValue(true)]
        public bool ShowPayments { get; set; }
        [DefaultValue(true)]
        public bool ShowNotBuy { get; set; }
        [DefaultValue(true)]
        public bool ShowUbiCliente { get; set; }
        public decimal LatitudEmpresa { get; set; }
        public decimal LongitudEmpresa { get; set; }
        public int ClientesNoVisitados { get; set; }
    }
}
