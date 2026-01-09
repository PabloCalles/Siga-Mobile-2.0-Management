using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Softhouse.SigaMobile.Management.Models
{
    public class IndicadorModel
    {
        public int Count { get; set; }
        public string Title { get; set; }
        public decimal Value { get; set; }
        public string SubTitle { get; set; }
        public object[] CharData { get; set; }
        public List<DetalleIndicadorModel> ListData { get; set; }
        public List<DetalleIndicadorModel> ListArt { get; set; }
        public string Tipcom { get; set; }
        public string ValueStr { get; set; }
        public List<TotalesModel> Totales { get; set; }
        public int Order { get; set; }
        public bool HeaderSupport { get; set; }
        public bool OnlyHeader { get;  set; }
    }
}