using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using Softhouse.SigaMobile.Entities;

namespace Softhouse.SigaMobile.Management.Models
{
    public class PunitoriosEmpresaRequest
    {
        public int Id { get; set; }
        [Display(Name = "Aplicar a")]
        public int DiasDesdeVencimiento { get; set; }
        [Display(Name = "Observación")]
        public string ObservacionPunitorios { get; set; }
        [Display(Name = "Porcentaje")]
        public string PorcentajePunitorios { get; set; }
        [Display(Name = "Tipo de Cálculo")]
        public int TipoCalculoPunitorios { get; set; }
    }
}