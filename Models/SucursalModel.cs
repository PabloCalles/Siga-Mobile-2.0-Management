using System;
using System.ComponentModel.DataAnnotations;
using Softhouse.SigaMobile.Entities;

namespace Softhouse.SigaMobile.Management.Models
{
    public class SucursalModel
    {
        public int Id { get; set; }
        public int CodigoInterno { get; set; }
        public string Nombre { get; set; }
        public int IdEmpresa { get; set; }
        public Enums.EstadoEntidad Estado { get; set; }
        [Display(Name = " ")]
        public bool IsEnabled { get; set; }
    }
}