using Softhouse.SigaMobile.Entities;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Softhouse.SigaMobile.Management.Models
{
    public class UsuarioModel
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        //[Required(ErrorMessage = "Por favor, ingresa el nombre del perfil de la empresa.")]
        [StringLength(50)]
        [Display(Name = "Perfil")]
        public string Perfil { get; set; }
        [Display(Name = "Empresa")]
        public int IdEmpresa { get; set; }
        //[Required(ErrorMessage = "Por favor, ingresa la sucursal a la que pertenece el usuario.")]
        [Display(Name = "Sucursal")]
        public int IdSucursal { get; set; }
        [Required(ErrorMessage = "Por favor, ingresa una dirección de correo electrónico válida.")]
        [StringLength(50)]
        [DataType(DataType.EmailAddress)]
        [Display(Name = "E-mail")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Por favor, ingresa la contraseña.")]
        //[StringLength(15, ErrorMessage = "Longitud entre 8 y 15 caracteres.",
        //              MinimumLength = 8)]
        [Display(Name = "Contraseña")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [StringLength(15, ErrorMessage = "Longitud entre 8 y 15 caracteres.",
                      MinimumLength = 8)]
        [Display(Name = "Confirmación")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }

        [Display(Name = "Cambiar en 1º acceso")]
        public bool IsFirstAccess { get; set; }
        public Enums.EstadoUsuario Estado { get; set; }
        public string UrlApi { get;  set; }
        public bool WithoutApi { get; set; }
        public IList<PermisoxUsuarioModel> Permisos { get; set; }
        [Display(Name = "Supervisor")]
        public bool IsSuperUser { get; set; }
        public bool IsBackdoor { get; set; }
        public string NombreEmpresa { get; set; }
        public string NombreSucursal { get; set; }
        public int CodigoInternoSucursal { get; set; }
        //[Required(ErrorMessage = "Por favor, ingresa el vendedor de SIGA asociado.")]
        [StringLength(11)]
        [Display(Name = "Vendedor SIGA")]
        public string NroVendedor { get; set; }
        [Display(Name = "Lista de precios SIGA")]
        public int IdLista { get;  set; }
        [Display(Name = "Zona SIGA")]
        public int IdZona { get; set; }
        public JornadaLaboralModel OpenWorkDay { get; set; }
        [Display(Name = "Jornada Laboral Extendida (+24hs)")]
        public bool ExtendedWorkDay { get; set; }
        public string NombreZona { get; set; }
    }
}
