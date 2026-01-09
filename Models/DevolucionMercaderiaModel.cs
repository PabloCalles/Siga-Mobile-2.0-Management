using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Softhouse.SigaMobile.Management.Models
{
    public class DevolucionMercaderiaModel
    {
        public int Id { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public DateTime? LowDate { get; set; }
        public int CodigoProveedor { get; set; }
        public string Tipo { get; set; }
        public string Letra { get; set; }
        public int Precom { get; set; }
        public int Numero { get; set; }
        public DateTime Fecha { get; set; }
        public int NumeroOrden { get; set; }
        public int IdUsuario { get; set; }
        public int NumeroDevolucion { get; set; }
        public string TipoNC { get; set; }
        public string LetraNC { get; set; }
        public int PrecomNC { get; set; }
        public int NumeroNC { get; set; }
        public int IdSucursal { get; set; }
        public int IdEmpresa { get; set; }
        public decimal TotalNeto { get; set; }
        public decimal ImporteIVA { get; set; }
        public decimal Total { get; set; }
        public int CodigoDeposito { get; set; }
        public string NombreDeposito { get; set; }
        public DateTime? FechaDevolucion { get; set; }
        public string Observacion { get; set; }
        public string OrigenDevolucion { get; set; }
        public bool Enviado { get; set; }
        public string NombreProveedor { get; set; }

        public IList<DetalleDevolucionMercaderiaModel> Items { get; set; }
        public string Destino { get; set; }
    }
}