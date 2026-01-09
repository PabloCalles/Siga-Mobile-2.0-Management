using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Softhouse.SigaMobile.Management.Models
{
    public class TotalesModel
    {
        public string NombreValor { get; set; }

        public decimal Valor { get; set; }

        public decimal Participacion { get; set; }

        public string Valorstr { get; set; }

        public string Participacionstr { get; set; }

        public List<TotalesModel> Child { get; set; }

        public decimal IdValor { get; set; }
        public int Count { get; set; }

        public int ColumnOrder { get; set; }
        public string ColumnSucName { get; set; }
        public decimal TotalGral { get; set; }
        public string TotalGralStr { get; set; }
        public string NombreTotalGral { get; set; }
        public string NombreAbreviadoValor { get; set; }
        public string ChildJson { get; set; }
    }
}