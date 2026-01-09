using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Softhouse.SigaMobile.Entities.Enums;

namespace Softhouse.SigaMobile.Management.Models
{
    public class TareaxUsuarioModel
    {
        public int Id { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Required(ErrorMessage = "Por favor, ingresa la fecha de cumplimiento de la tarea.")]
        [Display(Name = "Fecha")]
        public DateTime? Fecha { get; set; }
        [Required(ErrorMessage = "Por favor, ingresa una descripcion de la tarea a cumplir.")]
        [StringLength(100)]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }
        public bool Recurrente { get; set; }
        public EstadoTareaUsuario Estado { get; set; }
        [Display(Name = "Observación")]
        [DataType(DataType.MultilineText)]
        [StringLength(255)]
        public string ObservacionUsuario { get; set; }
        [Display(Name = "Usuario")]
        [Required(ErrorMessage = "Por favor, ingresa el usuario asignado a la tarea.")]
        public int IdUsuario { get; set; }
        public IList<RecurrenciaTareaxUsuarioModel> Recurrencias { get; set; }
        [Display(Name = "Usuario")]
        public string NombreUsuario { get; set; }
        [Display(Name = "Sucursal")]
        public int IdSucursal { get; set; }
        [Display(Name = "Empresa")]
        public int IdEmpresa { get; set; }
        public int CodigoInterno { get; set; }
        public int IdTarea { get; set; }
        public List<PhotoModel> Photos { get; set; }
    }
}
