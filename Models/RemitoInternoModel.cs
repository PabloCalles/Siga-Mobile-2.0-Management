using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Softhouse.SigaMobile.Management.Models
{
    public class RemitoInternoModel
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Tipo { get; set; }
        public string Letra { get; set; }
        public int Precom { get; set; }
        public int Numero { get; set; }
        public int DepositoDestino { get; set; }
        public int DepositoOrigen { get; set; }
        public int IdUsuario { get; set; }
        public int IdEmpresa { get; set; }
        public IList<DetalleRemitoInternoModel> Items { get; set; }
        public string NombreDepositoOrigen { get; set; }
        public string NombreDepositoDestino { get; set; }
        public  decimal TotalNeto { get; set; }
        public  decimal TotalIva { get; set; }
        public  decimal Total { get; set; }
        public  int CountRecord { get; set; }
        public  decimal TotalCantidad { get; set; }
        public  string NroLink { get; set; }
        public virtual string Observacion { get; set; }
        public  bool Enviado { get; set; }

    }
}