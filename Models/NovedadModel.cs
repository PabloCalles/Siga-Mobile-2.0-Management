using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Softhouse.SigaMobile.Management.Models
{
    public class NovedadModel
    {
        public int Id { get; set; }
        [Display(Name = "Empresa")]
        public int IdEmpresa { get; set; }
        [Display(Name = "Sucursal")]
        public int IdSucursal { get; set; }
        public int IdDeposito{ get; set; }
        [Display(Name = "Usuario")]
        public int IdUsuario { get; set; }
        [Required(ErrorMessage = "Por favor, ingresa el título de la novedad.")]
        [StringLength(50)]
        [Display(Name = "Título")]
        public string Titulo { get; set; }
        [Required(ErrorMessage = "Por favor, ingresa la novedad.")]
        [DataType(DataType.MultilineText)]
        [StringLength(512)]
        [Display(Name = "Novedad")]
        public string Detalle { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Fecha desde")]
        public Nullable<DateTime> FechaDesde { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Fecha hasta")]
        public Nullable<DateTime> FechaHasta { get; set; }
        [DataType(DataType.ImageUrl)]
        [Display(Name = "Imágen")]
        public string Imagen { get; set; }
        public HttpPostedFileBase ImageFile { get; set; }
    }
}