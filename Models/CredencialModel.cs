using Softhouse.SigaMobile.Entities;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Softhouse.SigaMobile.Management.Models
{
    public class CredencialModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public int IdEmpresa { get; set; }
    }
}
