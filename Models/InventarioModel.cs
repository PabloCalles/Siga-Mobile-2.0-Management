using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Softhouse.SigaMobile.Management.Models
{
    public class InventarioModel
    {
        public string CodigoArticulo { get; set; }
        public decimal StockInicial { get; set; }
        public DateTime Fecha { get; set; }
        public int CodigoDeposito { get; set; }
        public decimal UnidadInicial { get; set; }
        public int IdUsuario { get; set; }
        public int IdEmpresa { get; set; }
        public int Numero { get; set; }
        public decimal StockActual { get; set; }
        public decimal StockAnterior { get; set; }
        public decimal CostoNeto { get; set; }
        public decimal CostoFinal { get; set; }
        public decimal VentaNeta { get; set; }
        public decimal VentaFinal { get; set; }
        public decimal PorcentajeIva { get; set; }
        public decimal ImpuestosInternos { get; set; }
        public bool Enviado { get; set; }
        public string NombreArticulo { get; set; }
        public string NombreDeposito { get; set; }
    }
}