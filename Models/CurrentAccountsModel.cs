using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Softhouse.SigaMobile.Management.Models
{
    public class CurrentAccountsModel
    {
        public string IdCliente { get; set; }
        public string NombreCliente { get; set; }
        public decimal ImportePagado { get; set; }
        [DataType(DataType.Date)]
        [Display(Name = "Fecha")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public string FechaComprobante { get; set; }
        public string FechaVencimiento { get; set; }
        public decimal TotalComprobante { get; set; }
        public int CodigoNegocio { get; set; }
        public string Comprobante { get; set; }
        public int NroCuota { get; set; }
        public string Tipo { get; set; }
        public string Letra { get; set; }
        public string Precom { get; set; }
        public string Numero { get; set; }
        public int IdRecibo { get; set; }
        public int Id { get; set; }
        public string Descripcion { get;  set; }
        public string Cuotas { get;  set; }
        public int IdSucursal { get;  set; }
    }
}