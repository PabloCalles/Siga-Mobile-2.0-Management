using Softhouse.SigaMobile.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utils;

namespace Softhouse.SigaMobile.Management.Models
{
    public class ObjetivoxSucursalModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Por favor, ingresa el objetivo a alcanzar.")]
        [Display(Name = "Objetivo a Alcanzar")]
        //[DataType(DataType.Currency)]
        [RegularExpression(@"^(((\d{1,3})(,\d{3})*)|(\d+))(.\d+)?$", ErrorMessage = "Por favor, ingresa el objetivo a alcanzar, sin separador de miles")]
        public string Valor { get; set; }
        [Required(ErrorMessage = "Por favor, ingresa el mes del año para el objetivo a alcanzar.")]
        [Display(Name = "Mes")]
        public int Mes { get; set; }
        [Required(ErrorMessage = "Por favor, ingresa el año para el objetivo a alcanzar.")]
        [Display(Name = "Año")]
        public int Anio { get; set; }
        [Required(ErrorMessage = "Por favor, ingresa la empresa para el objetivo a alcanzar.")]
        [Display(Name = "Empresa")]
        public int IdEmpresa { get; set; }
        [Display(Name = "Sucursal")]
        public int IdSucursal { get; set; }
        [Display(Name = "Sucursal")]
        public string NombreSucursal { get; set; }
        public string Periodo => Mes.ToString("00") + "/" + Anio.ToString("0000");
        [Display(Name = "Vendedor")]
        public int IdVendedor { get; set; }
        [Display(Name = "Vendedor")]
        public string NombreVendedor { get; set; }
        [Display(Name = "Zona")]
        public int IdZona { get; set; }
        [Display(Name = "Zona")]
        public string NombreZona { get; set; }
        [Display(Name = "Departamento")]
        public int IdDepartamento { get; set; }
        [Display(Name = "Departamento")]
        public string NombreDepartamento { get; set; }
        [Required(ErrorMessage = "Por favor, ingresa el tipo de objetivo a alcanzar.")]
        [Display(Name = "Tipo")]
        public Enums.TipoObjetivoxSucursal Tipo { get; set; }
        [Display(Name = "Tipo")]
        public string TipoStr => Utils.AspNetUtils.EnumToStr((int)Tipo, typeof(Enums.TipoObjetivoxSucursal));

    }
}
