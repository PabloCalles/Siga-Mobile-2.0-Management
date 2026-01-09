using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Softhouse.SigaMobile.Management.Models
{
    public class RecepcionMercaderiaModel
    {
        public int Id { get; set; }
        public int CodigoProveedor { get; set; }
        public string Tipo { get; set; }
        public string Letra { get; set; }
        public int Precom { get; set; }
        public int Numero { get; set; }
        public DateTime Fecha { get; set; }
        public int NumeroOrden { get; set; }
        public int IdUsuario { get; set; }
        public string HoraEntrega { get; set; }
        public int NumeroRecepcion { get; set; }
        public int IdSucursal { get; set; }
        public decimal TotalNeto { get; set; }
        public decimal ImporteIVA { get; set; }
        public decimal Total { get; set; }
        public int CodigoDeposito { get; set; }
        public DateTime? FechaRecepcion { get; set; }
        public string OrigenRecepcion { get; set; }
        public IList<DetalleRecepcionMercaderiaModel> Items { get; set; }
        public DateTime? CreateDate { get; set; }
        public bool Enviado { get; set; }
        public int IdEmpresa { get; set; }
        public string NombreDeposito { get; set; }
        public string NombreProveedor { get; set; }
        public string Destino { get; set; }
    }
}