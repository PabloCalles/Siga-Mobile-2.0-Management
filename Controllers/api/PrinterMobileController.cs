using Newtonsoft.Json;
using Softhouse.SigaMobile.BusinessComponent;
using Softhouse.SigaMobile.Entities;
using Softhouse.SigaMobile.Management.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Utils;

namespace Softhouse.SigaMobile.Management.Controllers.api
{
    public class PrinterMobileController : ApiController
    {

        PrinterMobileBC _printersMobileBC = new PrinterMobileBC();
        EmpresaBC _empresaBC = new EmpresaBC();

        [Route("api/printer/search/{sortOrder}/{searchString}/{idempresa}")]
        [HttpGet]
        public IEnumerable<PrinterMobileModel> BuscarPrintersMobile(string sortOrder, string searchString, int idempresa)
        {
            if (sortOrder == "all")
                sortOrder = string.Empty;
            if (searchString == "all")
                searchString = string.Empty;

            List<PrinterMobile> lstprinters = _printersMobileBC.BuscarPrintersMobile(sortOrder, searchString, idempresa);
            return MapEntityToModel(lstprinters);
        }
        [Route("api/printer/{idempresa}/{nombre}")]
        [HttpGet]
        public IEnumerable<PrinterMobileModel> GetAll(int idempresa, int idsucursal, string nombre, string mail)
        {
            List<PrinterMobile> lst = _printersMobileBC.GetAllPrinterMobile(idempresa, nombre);
            return MapEntityToModel(lst);
        }
        [Route("api/printer/{id}")]
        [HttpGet]
        public PrinterMobileModel GetPrinterMobileById(int id)
        {
            var Usuario = _printersMobileBC.GetPorId(id);

            if (Usuario == null)
                throw new HttpResponseException(HttpStatusCode.NotFound);

            return MapEntityToModel(Usuario);
        }


        [Route("api/printer/{id}")]
        public IHttpActionResult Delete(int id)
        {

            if (id <= 0)
                return BadRequest("No se ha identificado la impresora.");

            var usuario = _printersMobileBC.GetPorId(id);

            if (usuario == null)
                throw new HttpResponseException(HttpStatusCode.NotFound);

            usuario.LowDate = DateTime.Now;

            var response = _printersMobileBC.GuardarPrinterMobile(usuario);
            if (response.IsOk)
            {
                return Ok();
            }
            else
            {
                return InternalServerError(new Exception(response.Message));
            }
        }


        private IEnumerable<PrinterMobileModel> MapEntityToModel(List<PrinterMobile> result)
        {
            var Printers = new List<PrinterMobileModel>();

            result.ForEach(x =>
            {
                Printers.Add(MapEntityToModel(x));
            });

            return Printers;
        }

        private PrinterMobileModel MapEntityToModel(PrinterMobile Printer)
        {
            var print =  new PrinterMobileModel
            {
                Id = Printer.Id,
                IdEmpresa = Printer.Empresa.Id,
                NombreEmpresa = Printer.Empresa.Nombre,
                PrinterMobileName = Printer.PrinterMobileName,
                PrinterQuantityCopies = Printer.PrinterQuantityCopies,
                HeaderText = Printer.HeaderText,
                FooterText = Printer.FooterText,
                FontSequence = Printer.FontSequence,
            };
            return print;
        }



        private PrinterMobile MapModelToEntity(PrinterMobileModel printer)
        {
            var emp = _empresaBC.GetPorId(printer.IdEmpresa);
            return new PrinterMobile
            {
                Id = printer.Id,
                Empresa = emp,
                PrinterMobileName = printer.PrinterMobileName,
                PrinterQuantityCopies = printer.PrinterQuantityCopies,
                HeaderText = printer.HeaderText,
                FooterText = printer.FooterText,
                FontSequence = printer.FontSequence,
            };
        }


        public IHttpActionResult Put(PrinterMobileModel printer)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");


            if (printer.Id == 0)
                return BadRequest("Datos Inválidos.");

            PrinterMobile print = MapModelToEntity(printer);
            var response = _printersMobileBC.GuardarPrinterMobile(print);
            if (response.IsOk)
            {
                return Ok();
            }
            else
            {
                return InternalServerError(new Exception(response.Message));
            }


        }

        [HttpPost]
        [Route("api/printer")]
        public IHttpActionResult PostPrinterMobile(PrinterMobileModel printer)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            PrinterMobile print = MapModelToEntity(printer);
            var response = _printersMobileBC.GuardarPrinterMobile(print);
            if (response.IsOk)
            {
                return Ok();
            }
            else
            {
                return InternalServerError(new Exception(response.Message));
            }


        }
    }
}
