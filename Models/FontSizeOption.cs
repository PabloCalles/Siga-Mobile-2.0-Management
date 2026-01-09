using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Softhouse.SigaMobile.Management.Models
{
    public class FontSizeOption
    {
        public int Id { get; set; }
        public string Nombre { get; set; } 
        public string Secuencia { get; set; }
        public int Ancho { get; set; }
        public int Alto { get; set; }
    }
}