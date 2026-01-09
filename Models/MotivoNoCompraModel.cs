using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Softhouse.SigaMobile.Management.Models
{
    public class MotivoNoCompraModel
    {
        public int IdMotivo { get;  set; }
        [Required(ErrorMessage = "Por favor, ingresa el nombre del motivo.")]
        [StringLength(60)]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; }
        [Required(ErrorMessage = "Por favor, ingresa la empresa para el notivo.")]
        [Display(Name = "Empresa")]
        public int IdEmpresa { get; set; }
        public string NombreEmpresa { get; set; }
    }
}