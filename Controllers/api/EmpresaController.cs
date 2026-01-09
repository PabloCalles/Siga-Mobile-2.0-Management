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
    public class EmpresaController : ApiController
    {

        EmpresaBC _empresaBC = new EmpresaBC();
        SucursalBC _sucursalBC = new SucursalBC();
        PrinterMobileBC _printerBC = new PrinterMobileBC();
        [Route("api/empresas/{nombre}")]
        [HttpGet]
        public IEnumerable<EmpresaModel> GetAll(string nombre)
        {
            string email = null;
            if (nombre == "all")
                nombre = string.Empty;

            string estado = null;
            List<Empresa> lstemp = _empresaBC.GetAllEmpresas(nombre, email, estado);
            return MapEntityToModel(lstemp);
        }
        [Route("api/empresas/{sortOrder}/{searchString}/{estado}")]
        [HttpGet]
        public IEnumerable<EmpresaModel> BuscarEmpresas(string sortOrder, string searchString, string estado)
        {
            if (sortOrder == "all")
                sortOrder = string.Empty;
            if (searchString == "all")
                searchString = string.Empty;

            List<Empresa> lstemp = _empresaBC.BuscarEmpresas(sortOrder, searchString, estado);
            return MapEntityToModel(lstemp);
        }
        private IEnumerable<EmpresaModel> MapEntityToModel(List<Empresa> result)
        {
            var empresas = new List<EmpresaModel>();

            result.ForEach(x => {
                empresas.Add(MapEntityToModel(x));
            });

            return empresas;
        }

        private EmpresaModel MapEntityToModel(Empresa empresa)
        {
            var emp = new EmpresaModel { 
                Id = empresa.Id,
                ConnectionString = empresa.ConnectionString,
                EmailSuperUser = empresa.EmailSuperUser,
                Estado = empresa.Estado,
                WithUnitOfMeasure = empresa.WithUnitOfMeasure,
                WithoutApi = empresa.WithoutApi,
                WithoutApiAPP = empresa.WithoutApiAPP,
                WithoutApiPanel = empresa.WithoutApiPanel,
                Nombre = empresa.Nombre,
                PassSuperUser = empresa.PassSuperUser,
                CreateDate = empresa.CreateDate.Value,
                UrlApi = empresa.UrlApi,
                Perfil = empresa.Perfil,
                ShowNegativesBalances = empresa.ShowNegativesBalances,
                ValorizeStockWith = empresa.ValorizeStockWith,
                PresaleDeposit=empresa.PresaleDeposit,
                IdLista=empresa.IdLista,
                AllowMoneyAdvance = empresa.AllowMoneyAdvance,
                ShowClientsPerDaysOfVisit = empresa.ShowClientsPerDaysOfVisit,
                Logo = empresa.Logo,
                UrlSite=empresa.UrlSite,
                Latitud=empresa.Latitud.ToString(),
                Longitud=empresa.Longitud.ToString(),
                DiasDesdeVencimiento=empresa.DiasDesdeVencimiento,
                ObservacionPunitorios=empresa.ObservacionPunitorios,
                PorcentajePunitorios = empresa.PorcentajePunitorios.ToString(),
                TipoCalculoPunitorios = empresa.TipoCalculoPunitorios,
                PriceXWeight = empresa.PriceXWeight,
                KeepLastSearch = empresa.KeepLastSearch,
                PrinterMobile = empresa.PrinterMobile,
                PrinterMobileName = empresa.PrinterMobileName,
                PrinterQuantityCopies = empresa.PrinterQuantityCopies,
                HeaderText = empresa.HeaderText,
                FooterText = empresa.FooterText,
                AllowsModifyWeightToWeighable = empresa.AllowsModifyWeightToWeighable,
                ShowAreaPerDaysOfVisit = empresa.ShowAreaPerDaysOfVisit
            };

            emp.Sucursales = new List<SucursalModel>();
            empresa.Sucursales.ToList().ForEach(x =>
            {
                emp.Sucursales.Add(new SucursalModel
                {
                    Id = x.Id,
                    IdEmpresa = x.Empresa.Id,
                    Nombre = x.Nombre,
                    CodigoInterno = x.CodigoInterno,
                    Estado = x.Estado,
                    IsEnabled = x.Estado == Enums.EstadoEntidad.Aceptado
                });
            });
            try
            {
                emp.PrintersMobile = new List<PrinterMobileModel>();
                empresa.PrintersMobile.ToList().ForEach(x =>
                {
                    emp.PrintersMobile.Add(new PrinterMobileModel
                    {
                        Id = x.Id,
                        IdEmpresa = x.Empresa.Id,
                        PrinterMobileName = x.PrinterMobileName,
                        PrinterQuantityCopies = x.PrinterQuantityCopies,
                        HeaderText = x.HeaderText,
                        FooterText = x.FooterText,
                        FontSequence = x.FontSequence,
                        NombreEmpresa = x.Empresa.Nombre
                    });
                });
            }
            catch (Exception ex)
            {

            }

            try
            {
                emp.JornadasLaborales = new List<JornadaLaboralModel>();
                var jornadasLaborales = _empresaBC.GetJornadasLaborales(emp.Id);
                jornadasLaborales.ToList().ForEach(x =>
                {
                    if (empresa.Id == 8)
                    {
                        emp.JornadasLaborales.Add(new JornadaLaboralModel
                        {
                            Id = x.Id,
                            CantidadNoCompra = x.CantidadNoCompra,
                            CantidadPedido = x.CantidadPedido,
                            CantidadRecibo = x.CantidadRecibo,
                            CodigoVendedor = x.CodigoVendedor,
                            CodigoZona = x.CodigoZona,
                            FechaApertura = x.FechaApertura,
                            FechaCierre = x.FechaCierre,
                            IdEmpresa = x.Empresa.Id,
                            IdUsuario = x.Usuario.Id,
                            MontoApertura = x.MontoApertura,
                            TotalPedido = x.TotalPedido,
                            TotalRecibo = x.TotalRecibo

                        });
                    }
                });

            }
            catch (Exception ex)
            {

            }           
            return emp;
        }

        [Route("api/empresa/{id}")]
        [HttpGet]
        public EmpresaModel GetEmpresaById(int id)
        {
            var empresa = _empresaBC.GetPorId(id);

            if (empresa == null)
                return default;

            return MapEntityToModel(empresa);
        }
        [Route("api/empresa/hab/{perfil}")]
        [HttpGet]
        public EmpresaModel GetEmpresaPorPerfil(string perfil)
        {
            var empresa = _empresaBC.GetPorPerfil(perfil);

            if (empresa == null)
                return default;

            return MapEntityToModel(empresa);
        }
        [Route("api/empresa/punitorios")]
        [HttpPost]
        public IHttpActionResult SetPunitorios(PunitoriosEmpresaRequest request)
        {
            var empresa = _empresaBC.GetPorId(request.Id);

            if (empresa == null)
                return default;

            if (empresa.Id == 0)
                return BadRequest("Datos Inválidos.");

            empresa.TipoCalculoPunitorios = request.TipoCalculoPunitorios;
            empresa.DiasDesdeVencimiento = request.DiasDesdeVencimiento;
            empresa.PorcentajePunitorios = AspNetUtils.StringToDecimal(request.PorcentajePunitorios);
            empresa.ObservacionPunitorios = request.ObservacionPunitorios;


            var response = _empresaBC.GuardarEmpresa(empresa);
            if (response.IsOk)
            {
                return Ok();
            }
            else
            {
                return InternalServerError(new Exception(response.Message));
            }
        }
        [Route("api/empresa/printercfg")]
        [HttpPost]
        public IHttpActionResult SetPrinterCfg(PrinterRequest request)
        {
            var empresa = _empresaBC.GetPorId(request.Id);

            if (empresa == null)
                return default;

            if (empresa.Id == 0)
                return BadRequest("Datos Inválidos.");

            empresa.PrinterMobile = request.PrinterMobile;
            empresa.FooterText = request.FooterText;
            empresa.PrinterQuantityCopies = request.PrinterQuantityCopies;
            empresa.PrinterMobileName = request.PrinterMobileName;
            empresa.HeaderText = request.HeaderText;

            var response = _empresaBC.GuardarEmpresa(empresa);
            if (response.IsOk)
            {
                return Ok();
            }
            else
            {
                return InternalServerError(new Exception(response.Message));
            }
        }


        public IHttpActionResult PostEmpresa(EmpresaModel empresa)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            empresa.PassSuperUser = CryptoHelper.EncryptKeyValue(empresa.PassSuperUser);

            Empresa emp = MapModelToEntity(empresa);
            var response = _empresaBC.GuardarEmpresa(emp);
            if (response.IsOk)
            {
                return Ok();
            }
            else
            {
                return InternalServerError(new Exception(response.Message));
            }


        }
        public IHttpActionResult Put(EmpresaModel empresa)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");


            if (empresa.Id == 0)
                return BadRequest("Datos Inválidos.");

            empresa.PassSuperUser = CryptoHelper.EncryptKeyValue(empresa.PassSuperUser);
            Empresa emp = MapModelToEntity(empresa);

            //Empresa existemp = _empresaBC.GetPorId(empresa.Id);
            //emp.CreateDate = existemp.CreateDate;
            //emp.Sucursales = new List<Sucursal>();
            //existemp.Sucursales.ToList().ForEach(x=> 
            //{
            //    emp.Sucursales.Add(x);
            //});


            var response = _empresaBC.GuardarEmpresa(emp);
            if (response.IsOk)
            {
                return Ok();
            }
            else
            {
                return InternalServerError(new Exception(response.Message));
            }


        }
        [HttpDelete]
        public IHttpActionResult Delete(int id)
        {

            if (id <= 0)
                return BadRequest("No se ha identificado la empresa.");

            var empresa = _empresaBC.GetPorId(id);

            if (empresa == null)
                throw new HttpResponseException(HttpStatusCode.NotFound);

            empresa.LowDate = DateTime.Now;

            var response = _empresaBC.GuardarEmpresa(empresa);
            if (response.IsOk)
            {
                return Ok();
            }
            else
            {
                return InternalServerError(new Exception(response.Message));
            }


        }

        private Empresa MapModelToEntity(EmpresaModel empresa)
        {
            var emp = new Empresa
            {
                Id = empresa.Id,
                ConnectionString = empresa.ConnectionString,
                EmailSuperUser = empresa.EmailSuperUser,
                Estado = empresa.Estado,
                WithUnitOfMeasure = empresa.WithUnitOfMeasure,
                WithoutApi = empresa.WithoutApi,
                WithoutApiAPP = empresa.WithoutApiAPP,
                WithoutApiPanel = empresa.WithoutApiPanel,
                Nombre = empresa.Nombre,
                PassSuperUser = empresa.PassSuperUser,
                CreateDate = empresa.CreateDate,
                UrlApi = empresa.UrlApi,
                Perfil = empresa.Perfil,
                ShowNegativesBalances = empresa.ShowNegativesBalances,
                ValorizeStockWith = empresa.ValorizeStockWith,
                PresaleDeposit = empresa.PresaleDeposit,
                IdLista = empresa.IdLista,
                AllowMoneyAdvance = empresa.AllowMoneyAdvance,
                ShowClientsPerDaysOfVisit = empresa.ShowClientsPerDaysOfVisit,
                Logo = empresa.Logo,
                UrlSite = empresa.UrlSite,
                Latitud = AspNetUtils.StringToDecimal(empresa.Latitud),
                Longitud = AspNetUtils.StringToDecimal(empresa.Longitud),
                DiasDesdeVencimiento = empresa.DiasDesdeVencimiento,
                ObservacionPunitorios = empresa.ObservacionPunitorios,
                PorcentajePunitorios = AspNetUtils.StringToDecimal(empresa.PorcentajePunitorios),
                TipoCalculoPunitorios = empresa.TipoCalculoPunitorios,
                PriceXWeight = empresa.PriceXWeight,
                KeepLastSearch = empresa.KeepLastSearch,
                PrinterMobile = empresa.PrinterMobile,
                PrinterMobileName = empresa.PrinterMobileName,
                PrinterQuantityCopies = empresa.PrinterQuantityCopies,
                HeaderText = empresa.HeaderText,
                FooterText = empresa.FooterText,
                AllowsModifyWeightToWeighable = empresa.AllowsModifyWeightToWeighable,
                ShowAreaPerDaysOfVisit = empresa.ShowAreaPerDaysOfVisit

            };
            emp.Sucursales = new List<Sucursal>();
            if (empresa.Sucursales != null)
            {
                empresa.Sucursales.ToList().ForEach(x =>
                {
                    var suc = new Sucursal();
                    if (x.Id > 0)
                    {
                        suc = _sucursalBC.GetPorId(x.Id);
                        if (!suc.CreateDate.HasValue || suc.CreateDate == null || suc.CreateDate == DateTime.MinValue)
                        {
                            suc.CreateDate = DateTime.Now;
                        }
                        suc.UpdateDate = DateTime.Now;
                    }
                    else
                    {
                        suc.CreateDate = DateTime.Now;

                    }
                    suc.Nombre = x.Nombre;
                    suc.Empresa = emp;
                    suc.CodigoInterno = x.CodigoInterno;
                    suc.Estado = x.Estado;
                    emp.Sucursales.Add(suc);
                });
            }
            emp.PrintersMobile = new List<PrinterMobile>();
            if (empresa.PrintersMobile != null)
            {
                empresa.PrintersMobile.ToList().ForEach(x =>
                {
                    var printer = new PrinterMobile();
                    if (x.Id > 0)
                    {
                        printer = _printerBC.GetPorId(x.Id);
                        if (!printer.CreateDate.HasValue || printer.CreateDate == null || printer.CreateDate == DateTime.MinValue)
                        {
                            printer.CreateDate = DateTime.Now;
                        }
                        printer.UpdateDate = DateTime.Now;
                    }
                    else
                    {
                        printer.CreateDate = DateTime.Now;

                    }
                    printer.Empresa = emp;
                    printer.PrinterMobileName = x.PrinterMobileName;
                    printer.PrinterQuantityCopies = x.PrinterQuantityCopies;
                    printer.HeaderText = x.HeaderText;
                    printer.FooterText = x.FooterText;
                    printer.FontSequence = x.FontSequence;
                    emp.PrintersMobile.Add(printer);
                });
            }
            return emp;
        }
        [Route("api/empresas/combo")]
        [HttpGet]
        public IEnumerable<NumericValueSelectListItem> GetAllCombo()
        {
            return _empresaBC.GetAllCombo();
        }
    }
}
