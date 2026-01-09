using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Softhouse.SigaMobile.Management.Models
{
    public class DetalleIndicadorModel
    {
        public List<string> Items { get; set; }
        public string Tipo { get; set; }
        public string Cantidad { get; set; }
        public string Total { get; set; }
        public int IdValor { get; set; }
        public string Title { get; set; }
    }
}