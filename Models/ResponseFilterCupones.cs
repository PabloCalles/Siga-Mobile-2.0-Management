using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Softhouse.SigaMobile.Management.Models
{
    public class ResponseFilterCupones
    {
        public List<DetalleIndicadorModel> Data { get; set; }
        public string Cantidad { get; set; }
        public string Total { get; set; }

    }
}