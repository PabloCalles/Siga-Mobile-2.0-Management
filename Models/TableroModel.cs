using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Softhouse.SigaMobile.Management.Models
{
    public class TableroModel
    {
        public int IdSucursal { get; set; }
        public int IdSucursalDestino { get; set; }
        public int IdDeposito{ get; set; }
        public int IdDepositoDestino { get; set; }
        public int IdUsuario { get; set; }
        [DataType(DataType.Date)]
        [Display(Name = "Fecha desde")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? FechaDesde { get; set; }
        [DataType(DataType.Date)]
        [Display(Name = "Fecha hasta")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? FechaHasta { get; set; }
        public List<IndicadorModel> Indicadores { get; set; }
        public int IdEmpresa { get; set; }
        public int IdMedioPago { get;  set; }
        public int[] Sucursales { get; set; }
        public int[] SucursalesDestino { get; set; }
        public int ValorizeStockWith { get; set; }
        public ComparativoModel FiltroComparativo { get; set; }
        public FilterPreventModel FiltroPreventa { get; set; }
        public FilterZFaltanteModel FilterZFaltante { get; set; }
        public bool OptimizationProcess { get; set; }
    }
    public class ComparativoModel
    {
        [DataType(DataType.Date)]
        [Display(Name = "Fecha desde")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? Fecha1Desde { get; set; }
        [DataType(DataType.Date)]
        [Display(Name = "Fecha hasta")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? Fecha1Hasta { get; set; }
        [DataType(DataType.Date)]
        [Display(Name = "Fecha desde")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? Fecha2Desde { get; set; }
        [DataType(DataType.Date)]
        [Display(Name = "Fecha hasta")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? Fecha2Hasta { get; set; }
        public int IdDepartamento { get; set; }
        public int IdVendedor { get; set; }
        public string CodigoArticulo { get; set; }

    }
    public class FilterPreventModel
    {
        [DataType(DataType.Date)]
        [Display(Name = "Fecha desde")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? FechaDesde { get; set; }
        [DataType(DataType.Date)]
        [Display(Name = "Fecha hasta")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? FechaHasta { get; set; }
        [DataType(DataType.Date)]
        [Display(Name = "Fecha desde")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public int IdCliente { get; set; }
        public int IdVendedor { get; set; }
        public int IdZona { get; set; }
        public int IdDepartamento { get; set; }
    }
    public class FilterZFaltanteModel
    {
        [DataType(DataType.Date)]
        [Display(Name = "Fecha desde")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? FechaDesde { get; set; }
        [DataType(DataType.Date)]
        [Display(Name = "Fecha hasta")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? FechaHasta { get; set; }
        public int PuntoDeVenta { get; set; }
        public int IdSucursal { get; set; }
    }
}