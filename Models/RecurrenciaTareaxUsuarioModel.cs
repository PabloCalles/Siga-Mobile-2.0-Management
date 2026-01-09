using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Softhouse.SigaMobile.Entities.Enums;

namespace Softhouse.SigaMobile.Management.Models
{
    public class RecurrenciaTareaxUsuarioModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Por favor, ingresa la tarea a la que pertenece la recurrencia.")]
        [Display(Name = "Tarea")]
        public int IdTarea { get; set; }
        public string DescripcionTarea { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Required(ErrorMessage = "Por favor, ingresa la fecha para el estado.")]
        [Display(Name = "Fecha")]
        public DateTime? Fecha { get; set; }
        public EstadoTareaUsuario Estado { get; set; }
        [Display(Name = "Observación")]
        [DataType(DataType.MultilineText)]
        [StringLength(255)]
        public string ObservacionUsuario { get; set; }
        public string EstadoStr => Estado==EstadoTareaUsuario.Pendiente|| Estado == EstadoTareaUsuario.Cumplida ? Utils.AspNetUtils.EnumToStr((int)Estado, typeof(EstadoTareaUsuario)):"";
    }
}
