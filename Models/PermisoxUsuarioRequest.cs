using System.Collections.Generic;

namespace Softhouse.SigaMobile.Management.Models
{
    public class PermisoxUsuarioRequest
    {
        public string IdUsuario { get; set; }
        public IList<PermisoxUsuarioModel> Permisos { get; set; }
    }
}