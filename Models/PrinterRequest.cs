using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using Softhouse.SigaMobile.Entities;

namespace Softhouse.SigaMobile.Management.Models
{
    public class PrinterRequest
    {
        public int Id { get; set; }
        [Display(Name = "Imprimir pedido en una impresora térmica")]
        public bool PrinterMobile { get; set; }
        [Display(Name = "Nombre bluetooth para la impresora térmica"
            , Description = "Nombre bluetooth para la impresora térmica.\n" +
                            "Debe ser el mismo que el del dispositivo a emparejar")]
        public string PrinterMobileName { get; set; }
        [Display(Name = "Cantidad de copias a imprimir")]
        public int PrinterQuantityCopies { get; set; }
        [DataType(DataType.MultilineText)]
        [Display(Name = "Encabezado de impresión")]
        public string HeaderText { get; set; }
        [DataType(DataType.MultilineText)]
        [Display(Name = "Pie de impresión")]
        public string FooterText { get; set; }
        public string FontSequence { get; set; }
    }
}