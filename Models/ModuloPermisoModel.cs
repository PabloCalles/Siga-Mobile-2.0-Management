using System;
using System.Collections.Generic;
using Softhouse.SigaMobile.Entities;

namespace Softhouse.SigaMobile.Management.Models
{
    public class ModuloPermisoModel
    {
        public int Id { get; set; }
        public string NombreModulo { get; set; }
        public virtual IList<PermisoModel> Permisos { get; set; }
    }
}