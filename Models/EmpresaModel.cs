using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web;
using Newtonsoft.Json;
using Softhouse.SigaMobile.Entities;

namespace Softhouse.SigaMobile.Management.Models
{
    public class EmpresaModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Por favor, ingresa el nombre de la empresa.")]
        [StringLength(50)]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; }
        public string ConnectionString { get; set; }
        //[Required(ErrorMessage = "Por favor, ingresa una dirección URL válida.")]
        [StringLength(255)]
        //[DataType(DataType.Url)]
        [Display(Name = "Url Acceso Datos SIGA", Description = "Url de la API para la integración con Datos SIGA")]
        public string UrlApi { get; set; }
        //[Required(ErrorMessage = "Por favor, ingresa una dirección de correo electrónico válida.")]
        [StringLength(50)]
        [DataType(DataType.EmailAddress)]
        [Display(Name = "Correo Super User")]
        public string EmailSuperUser { get; set; }
        //[Required(ErrorMessage = "Por favor, ingresa la contraseña.")]
        //[StringLength(16, ErrorMessage = "Longitud entre 8 y 16 caracteres.",
        //              MinimumLength = 8)]
        [Display(Name = "Contraseña Super User")]
        [DataType(DataType.Password)]
        public string PassSuperUser { get; set; }
        [Display(Name = "Unificar descipción de articulos con la de la unidad de medida")]
        public bool WithUnitOfMeasure { get; set; }
        [Display(Name = "Sin IP pública fija o sin acceso remoto")]
        public bool WithoutApi { get; set; }
        [Display(Name = "Afecta APP")]
        public bool WithoutApiAPP { get; set; }
        [Display(Name = "Afecta Tablero")]
        public bool WithoutApiPanel { get; set; }
        public Enums.EstadoEntidad Estado { get; set; }
        public virtual IList<SucursalModel> Sucursales { get; set; }
        public  DateTime CreateDate { get; set; }
        [Required(ErrorMessage = "Por favor, ingresa el nombre del perfil de la empresa.")]
        [StringLength(50)]
        [Display(Name = "Perfil")]
        public string Perfil { get; set; }
        [Display(Name = "No mostrar saldo negativo de proveedores")]
        public bool ShowNegativesBalances { get; set; }
        [Display(Name = "Valorizar stock con")]
        public Enums.TipoValorizadoStock ValorizeStockWith { get; set; }
        //[Required(ErrorMessage = "Por favor, ingresa el número de deposito de SIGA para pre venta.")]
        [StringLength(11)]
        [Display(Name = "Depósito de SIGA para pre venta")]
        public string PresaleDeposit { get; set; }
        [Display(Name = "Lista de precios SIGA por defecto")]
        public int IdLista { get;  set; }
        [Display(Name = "Permite realizar adelantos")]
        public bool AllowMoneyAdvance { get; set; }
        [Display(Name = "Visualizar clientes por dia de visita")]
        public bool ShowClientsPerDaysOfVisit { get; set; }
        [Display(Name = "Url Logo")]
        public string Logo { get; set; }
        [Display(Name = "Web Site")]
        public string UrlSite { get; set; }
        public string Latitud { get; set; }
        public string Longitud { get; set; }
        [Display(Name = "Aplicar a")]
        public int DiasDesdeVencimiento { get; set; }
        [Display(Name = "Observación")]
        public string ObservacionPunitorios { get; set; }
        [Display(Name = "Porcentaje")]
        public string PorcentajePunitorios { get; set; }
        [Display(Name = "Tipo de Cálculo")]
        public int TipoCalculoPunitorios { get; set; }
        [Display(Name = "Precio x Peso x Bulto")]
        public bool PriceXWeight { get; set; }
        [Display(Name = "Mantener última búsqueda de articulos en pedido")]
        public bool KeepLastSearch { get; set; }
        [Display(Name = "Imprimir pedido en una impresora térmica")]
        public bool PrinterMobile { get; set; }
        [Display(Name = "Nombre bluetooth para la impresora térmica")]
        public string PrinterMobileName { get; set; }
        [Display(Name = "Cantidad de copias a imprimir")]
        public int PrinterQuantityCopies { get; set; }
        [DataType(DataType.MultilineText)]
        [Display(Name = "Encabezado de impresión")]
        public string HeaderText { get; set; }
        [DataType(DataType.MultilineText)]
        [Display(Name = "Pie de impresión")]
        public string FooterText { get; set; }
        [Display(Name = "Permite modificar el peso de un artículo pesable")]
        public bool AllowsModifyWeightToWeighable { get; set; }
        public virtual IList<JornadaLaboralModel> JornadasLaborales { get; set; }
        public virtual IList<PrinterMobileModel> PrintersMobile { get; set; }

        [Display(Name = "Visualizar zonas por dia de visita")]
        public bool ShowAreaPerDaysOfVisit { get; set; }
    }
}