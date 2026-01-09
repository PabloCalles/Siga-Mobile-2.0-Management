using System;
using System.ComponentModel.DataAnnotations;
using Softhouse.SigaMobile.Entities;

namespace Softhouse.SigaMobile.Management.Models
{
    public class PermisoxUsuarioModel
    {
        public int Id { get; set; }
        public int IdUsuario { get; set; }
        public int IdPermiso { get; set; }
        [Display(Name = "Nombre")]
        public string NombrePermiso { get; set; }
        [Display(Name = " ")]
        public bool IsAwarded { get; set; }
    }
}