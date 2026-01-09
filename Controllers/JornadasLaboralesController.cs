using OfficeOpenXml;
using PagedList;
using Softhouse.SigaMobile.Entities;
using Softhouse.SigaMobile.Management.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Web;
using System.Web.Mvc;
using Utils;

namespace Softhouse.SigaMobile.Management.Controllers
{
    [SessionTimeout]
    public class JornadasLaboralesController : Controller
    {
        public bool WithoutApi { get; set; }
        public int IdEmpresa { get; set; }
        public ActionResult Index(string sortOrder, string currentFilter, string searchString, int? page, DateTime? FechaDesde, DateTime? FechaHasta, string IdEmpresa = "0", string IdVendedor = "0", string IdZona = "0", string isDirectSale = "1")
        {
            ViewBag.CurrentSort = sortOrder;
            ViewBag.PageSize = 10;

            if (Session["_user"] == null)
                return RedirectToRoute("Index", "Logueo");


            if (!string.IsNullOrEmpty(searchString))
            {
                page = 1;
            }
            else
            {
                searchString = currentFilter;
            }

            ViewBag.CurrentFilter = searchString;
            GetEmpresas();

            if (Session["_user"] != null)
            {
                var user = (UsuarioModel)Session["_user"];
                string baseUrl = user.UrlApi;
                WithoutApi = user.WithoutApi;
                if (WithoutApi) { baseUrl = AspNetUtils.GetSetting("URIWEBAPI"); }
                this.IdEmpresa = user.IdEmpresa;
                if (!user.IsBackdoor || WithoutApi)
                {
                    IdEmpresa = user.IdEmpresa.ToString();
                }
                ViewBag.VendedoresDS = GetVendedoresCombo(baseUrl);
                Session["Vendedores"] = ViewBag.VendedoresDS;

                ViewBag.ZonasDS = GetZonasCombo(baseUrl);
                Session["Zonas"] = ViewBag.ZonasDS;

                ViewBag.Clientes = (IEnumerable<NumericValueSelectListItem>)Session["Clientes"];
                if (ViewBag.Clientes == null)
                {
                    ViewBag.Clientes = GetClientesCombo(baseUrl);
                    Session["Clientes"] = ViewBag.Clientes;
                }

            }

            if (FechaDesde == null || FechaDesde.Value == DateTime.MinValue)
            { FechaDesde = DateTime.Now; }
            if (FechaHasta == null || FechaHasta.Value == DateTime.MinValue)
            { FechaHasta = DateTime.Now; }

            List<JornadaLaboralModel> jornadaLaboralModel = null;

            using (var client = new HttpClient())
            {
                //La uri debe venir del config
                client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                string URL = "buscarjornada";
                if (!string.IsNullOrEmpty(sortOrder))
                {
                    URL += "/" + sortOrder;
                }
                else
                {
                    URL += "/all";
                }
                if (!string.IsNullOrEmpty(searchString))
                {
                    URL += "/" + searchString;
                }
                else
                {
                    URL += "/all";
                }

                URL += "/" + IdEmpresa + "/" + IdVendedor + "/" + IdZona;

                if (FechaDesde.HasValue)
                {
                    URL += "/" + FechaDesde.Value.ToString("yyyyMMdd");
                }
                else
                {
                    URL += "/-";
                }
                if (FechaHasta.HasValue && FechaHasta.Value != FechaDesde.Value)
                {
                    URL += "/" + FechaHasta.Value.ToString("yyyyMMdd");
                }
                else
                {
                    URL += "/-";
                }

                URL += "/" + isDirectSale + "/0";//Por ahora /{}/{idWorkDay}
                var responseTask = client.GetAsync(URL);
                responseTask.Wait();

                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<List<JornadaLaboralModel>>();
                    readTask.Wait();
                    jornadaLaboralModel = readTask.Result;
                    jornadaLaboralModel = jornadaLaboralModel.OrderByDescending(x => x.FechaApertura).OrderBy(x => x.Id).ToList();
                    var vendedores = (IEnumerable<NumericValueSelectListItem>)Session["Vendedores"];

                    if(jornadaLaboralModel==null)
                        jornadaLaboralModel = new List<JornadaLaboralModel>();

                    jornadaLaboralModel.ForEach(x =>
                    {
                        try
                        {
                            x.NombreVendedor = vendedores.FirstOrDefault(z => z.Value == x.CodigoVendedor).Text;

                        }
                        catch
                        {
                            x.NombreVendedor = "SIN VENDEDOR";
                        }
                    });

                    Session["_JornadasLaborales"] = jornadaLaboralModel;
                }
                else //web api sent error response 
                {
                    //Podría darse mayor detalle del error..

                    ModelState.AddModelError(string.Empty, "Error obteniendo Jornadas. Contáctese con el administrador.");
                }
            }
            IPagedList<JornadaLaboralModel> model = MapEntityToModel(jornadaLaboralModel, page);
            CustomPagedList<JornadaLaboralModel> pag = new CustomPagedList<JornadaLaboralModel>();
            pag.Page = model;
            pag.FechaDesde = FechaDesde.Value;
            pag.FechaHasta = FechaHasta.Value;
            pag.IdEmpresa = Convert.ToInt32(IdEmpresa);
            pag.IdVendedor = Convert.ToInt32(IdVendedor);
            pag.IsDirectSale = isDirectSale == "1";
            pag.IdZona = Convert.ToInt32(IdZona);
            Session["Filter_JornadasLaborales"] = pag;
            return View(pag);
        }


        private IPagedList<JornadaLaboralModel> MapEntityToModel(List<JornadaLaboralModel> result, int? page)
        {
            int pageSize = ViewBag.PageSize;
            int pageNumber = (page ?? 1);
            return result.ToPagedList(pageNumber, pageSize);
        }
        public string GetDireccionCliente(int idCliente)
        {
            string returnvalue = "";
            if (Session["Clientes"] != null)
            {
                var clientes = (IEnumerable<NumericValueSelectListItem>)Session["Clientes"];
                var cliente = clientes.FirstOrDefault(x => x.Value == idCliente);
                if (cliente != null)
                {
                    returnvalue = cliente.AlternateData.Detalle[0];
                }
            }


            return returnvalue;
        }
        private void GetEmpresas()
        {
            if (Session["_user"] != null)
            {
                var user = (UsuarioModel)Session["_user"];
                if (!user.IsBackdoor)
                {
                    ViewBag.Empresas = (IEnumerable<NumericValueSelectListItem>)GetEmpresasCombo()
                        .Where(x => x.Value == user.IdEmpresa)
                        .ToList();
                }
                else
                {
                    ViewBag.Empresas = (IEnumerable<NumericValueSelectListItem>)GetEmpresasCombo();
                }
            }
            else
            {
                ViewBag.Empresas = (IEnumerable<NumericValueSelectListItem>)GetEmpresasCombo();
            }
        }
        private IEnumerable<NumericValueSelectListItem> GetVendedoresCombo(string urlApi)
        {
            List<NumericValueSelectListItem> vendedores = new List<NumericValueSelectListItem>();

            vendedores = (List<NumericValueSelectListItem>)Session["Vendedores"];

            if (vendedores == null)
            {
                var URL = urlApi + "GetAllVendedores";
                if (WithoutApi)
                {
                    URL = urlApi + "vendedores/-/" + IdEmpresa;
                }
                using (var client = new HttpClient())
                {
                    var responseTask = client.GetAsync(URL);
                    responseTask.Wait();

                    var result = responseTask.Result;
                    if (result.IsSuccessStatusCode)
                    {
                        var readTask = result.Content.ReadAsStringAsync();
                        readTask.Wait();
                        var responseJson = readTask.Result;
                        var lstDepositos = UtilUI.Deserialize<List<VendedorModel>>(responseJson, true);

                        vendedores = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Vendedor",
                        Value = 0
                    }
                    };

                        lstDepositos.ForEach(x =>
                        {
                            vendedores.Add(new NumericValueSelectListItem
                            {
                                Text = x.NombreVendedor,
                                Value = Convert.ToInt32(x.CodigoVendedor)
                            }); ;
                        });
                    }
                    else //web api sent error response 
                    {
                        //Podría darse mayor detalle del error..

                        vendedores = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Vendedor",
                        Value = 0
                    }
                };

                        ModelState.AddModelError(string.Empty, "Error obteniendo Empresas. Contáctese con el administrador.");
                    }
                }

            }
            return vendedores;
        }
        private IEnumerable<NumericValueSelectListItem> GetClientesCombo(string urlApi)
        {
            List<NumericValueSelectListItem> clientes = new List<NumericValueSelectListItem>();
            var URL = urlApi + "GetClientesCombo/-/-/-/-";
            if (WithoutApi)
            {
                URL = urlApi + "clientesCombo/-/0/0/0/" + IdEmpresa;
            }
            using (var client = new HttpClient())
            {
                var responseTask = client.GetAsync(URL);
                responseTask.Wait();

                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsStringAsync();
                    readTask.Wait();
                    var responseJson = readTask.Result;
                    clientes = UtilUI.Deserialize<List<NumericValueSelectListItem>>(responseJson, true);
                    clientes = clientes.OrderBy(x => x.Text).ToList();

                }
                else //web api sent error response 
                {
                    //Podría darse mayor detalle del error..

                    clientes = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Vendedor",
                        Value = 0
                    }
                };

                    ModelState.AddModelError(string.Empty, "Error obteniendo Empresas. Contáctese con el administrador.");
                }
            }

            return clientes;
        }
        private IEnumerable<NumericValueSelectListItem> GetEmpresasCombo()
        {
            List<NumericValueSelectListItem> empresas;
            using (var client = new HttpClient())
            {
                //La uri debe venir del config
                client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));

                var responseTask = client.GetAsync("empresas/combo");
                responseTask.Wait();

                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<List<NumericValueSelectListItem>>();
                    readTask.Wait();
                    empresas = readTask.Result;
                    empresas = empresas.OrderBy(x => x.Text).ToList();
                }
                else //web api sent error response 
                {
                    //Podría darse mayor detalle del error..

                    empresas = new List<NumericValueSelectListItem>();

                    ModelState.AddModelError(string.Empty, "Error obteniendo Empresas. Contáctese con el administrador.");
                }
            }

            return empresas;
        }
        private IEnumerable<NumericValueSelectListItem> GetZonasCombo(string urlApi)
        {
            List<NumericValueSelectListItem> zonas = new List<NumericValueSelectListItem>();

            zonas = (List<NumericValueSelectListItem>)Session["Zonas"];

            if (zonas == null)
            {
                var URL = urlApi + "GetAllZonas";
                if (WithoutApi)
                {
                    URL = urlApi + "zonas/-/0/" + IdEmpresa;
                }
                using (var client = new HttpClient())
                {
                    try
                    {
                        var responseTask = client.GetAsync(URL);
                        responseTask.Wait();

                        var result = responseTask.Result;
                        if (result.IsSuccessStatusCode)
                        {
                            var readTask = result.Content.ReadAsStringAsync();
                            readTask.Wait();
                            var responseJson = readTask.Result;
                            var lstDepositos = UtilUI.Deserialize<List<Zona>>(responseJson, true);

                            //var readTask = result.Content.ReadAsAsync<List<DepositoModel>>();
                            //readTask.Wait();
                            //var lstDepositos = readTask.Result;

                            zonas = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Zona",
                        Value = 0
                    }
                    };

                            lstDepositos.ForEach(x =>
                            {
                                zonas.Add(new NumericValueSelectListItem
                                {
                                    Text = x.NombreZona,
                                    Value = Convert.ToInt32(x.CodigoZona)
                                }); ;
                            });
                        }
                        else //web api sent error response 
                        {
                            zonas = new List<NumericValueSelectListItem> {
                        new NumericValueSelectListItem(){
                            Text = "Seleccione Zona",
                            Value = 0
                                }
                            };
                        }

                    }
                    catch (SocketException se)
                    {
                        zonas = ExceptionHelper(se.Message, "Zonas");
                    }
                    catch (WebException ex)
                    {
                        zonas = ExceptionHelper(ex.Message, "Zonas");
                    }
                    catch (Exception ge)
                    {
                        zonas = ExceptionHelper(ge.Message, "Zonas");
                    }
                }

            }
            return zonas;
        }
        private List<NumericValueSelectListItem> ExceptionHelper(string message, string entityName)
        {
            List<NumericValueSelectListItem> lst = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = "Seleccione "+entityName,
                        Value = 0
                     }
                    };
            ModelState.AddModelError(string.Empty, "Error obteniendo " + entityName + "." + Environment.NewLine + message + Environment.NewLine + " Contáctese con el administrador.");
            return lst;
        }
        [HttpGet]//usado
        public void ExportData()
        {
            string nombreHoja = "NoCompras";
            string fileName = String.Concat("No Compras Ocurridas de Venta Directa".Where(c => !Char.IsWhiteSpace(c))) + DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".xls";
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
            FileInfo newFile = new FileInfo(Path.GetTempPath() + @fileName);
            if (newFile.Exists)
            {
                try
                {
                    newFile.Delete();
                }
                catch 
                {
                }
                newFile = new FileInfo(Path.GetTempPath() + @fileName);
            }
            ExcelPackage Ep = new ExcelPackage(newFile);
            ExcelWorksheet Sheet = Ep.Workbook.Worksheets.Add(nombreHoja);

            List<JornadaLaboralModel> list = (List<JornadaLaboralModel>)Session["_NoComprasDS"];
            Type temp = typeof(JornadaLaboralModel);


            string[] exclCol = null;
            string[] requestCol = { "ID", "FECHAMOTIVO", "NOMBRECLIENTE",  "DIRECCIONCLIENTE", "NOMBREMOTIVO", "NOMBREVENDEDOR"
                    , "HORAINICIO", "DURACION"};

            UtilUI.DataExport(Sheet, temp, list, exclCol, requestCol);

            Response.Clear();
            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            Response.AddHeader("content-disposition", @"attachment;filename=" + fileName);

            Response.BinaryWrite(Ep.GetAsByteArray());
            Response.Flush();
            Response.End();



        }
    }
}