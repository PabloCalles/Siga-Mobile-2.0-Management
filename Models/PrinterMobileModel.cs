using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using Softhouse.SigaMobile.Entities;

namespace Softhouse.SigaMobile.Management.Models
{
    public class PrinterMobileModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Por favor, ingresa el nombre bluetooth de la impresora.")]
        [StringLength(100)]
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
        [Display(Name = "Empresa")]
        public int IdEmpresa { get; set; }
        public string NombreEmpresa { get; set; }
        [Display(Name = "Tamaño de fuente")]
        public string FontSequence { get; set; }
        public int FontSizeId { get; set; }

        public static List<FontSizeOption> GetFontSizeOptions()
        {
            return new List<FontSizeOption>
            {
                new FontSizeOption { Id = 1, Nombre = "Normal", Ancho = 1, Alto = 1, Secuencia = "-x1d-x21-x00" },
                new FontSizeOption { Id = 2, Nombre = "Doble alto", Ancho = 1, Alto = 2, Secuencia = "-x1d-x21-x01" },
                new FontSizeOption { Id = 3, Nombre = "Doble ancho", Ancho = 2, Alto = 1, Secuencia = "-x1d-x21-x10" },
                new FontSizeOption { Id = 4, Nombre = "Doble ancho y doble alto", Ancho = 2, Alto = 2, Secuencia = "-x1d-x21-x11" },
                new FontSizeOption { Id = 5, Nombre = "Triple ancho", Ancho = 3, Alto = 1, Secuencia = "-x1d-x21-x20" },
                new FontSizeOption { Id = 6, Nombre = "Triple ancho, doble alto", Ancho = 3, Alto = 2, Secuencia = "-x1d-x21-x21" },
                new FontSizeOption { Id = 7, Nombre = "Cuádruple ancho", Ancho = 4, Alto = 1, Secuencia = "-x1d-x21-x30" },
                new FontSizeOption { Id = 8, Nombre = "Cuádruple ancho y alto", Ancho = 4, Alto = 4, Secuencia = "-x1d-x21-x33" },
                new FontSizeOption { Id = 9, Nombre = "Máximo ancho y alto", Ancho = 8, Alto = 8, Secuencia = "-x1d-x21-x77" }
            };
        }

    }
}