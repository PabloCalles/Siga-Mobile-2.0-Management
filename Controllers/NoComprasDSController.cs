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
    public class NoComprasDSController : Controller
    {
        public bool WithoutApi { get; set; }
        public int IdEmpresa { get; set; }
        public ActionResult Index(string sortOrder, string currentFilter, string searchString, int? page, DateTime? FechaDesde, DateTime? FechaHasta, string IdMotivo = "0", string IdEmpresa = "0", string IdVendedor = "0", string IdCliente = "0", string IdZona = "0", string isDirectSale = "1")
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

                GetMotivosCombo(user.IdEmpresa);
                
            }

            if (FechaDesde == null || FechaDesde.Value == DateTime.MinValue)
            { FechaDesde = DateTime.Now; }
            if (FechaHasta == null || FechaHasta.Value == DateTime.MinValue)
            { FechaHasta = DateTime.Now; }

            List<NoCompraModel> NoCompraModel = null;

            using (var client = new HttpClient())
            {
                //La uri debe venir del config
                client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                string URL = "buscarnocompras";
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

                URL += "/" + IdMotivo + "/" + IdEmpresa + "/" + IdCliente + "/" + IdVendedor + "/" + IdZona;

                if (FechaDesde.HasValue)
                {
                    URL += "/" + FechaDesde.Value.ToString("yyyyMMdd");
                }
                else
                {
                    URL += "/-";
                }
                if (FechaHasta.HasValue)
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
                    var readTask = result.Content.ReadAsAsync<List<NoCompraModel>>();
                    readTask.Wait();
                    NoCompraModel = readTask.Result;
                    int.TryParse(IdMotivo, out int codmot);
                    if (codmot <= 0)
                    {
                        NoCompraModel = AddNoVisitados(NoCompraModel, FechaDesde, FechaHasta, IdEmpresa, IdCliente, IdVendedor, IdZona);
                    }
                    NoCompraModel = NoCompraModel.OrderBy(x => x.FechaMotivo).OrderBy(x => x.Id).ToList();
                    var vendedores = (IEnumerable<NumericValueSelectListItem>)Session["Vendedores"];
                    NoCompraModel.ForEach(x=>{
                        x.DireccionCliente = GetDireccionCliente(Convert.ToInt32(x.IdCliente));
                        try
                        {
                            x.NombreVendedor = vendedores.FirstOrDefault(z => z.Value == Convert.ToInt32(x.NroVendedor)).Text;

                        }
                        catch
                        {
                            x.NombreVendedor = "SIN VENDEDOR";
                        }
                    });
                    Session["_NoComprasDS"] = NoCompraModel;
                }
                else //web api sent error response 
             {
                    //Podría darse mayor detalle del error..

                    NoCompraModel = new List<NoCompraModel>();

                    ModelState.AddModelError(string.Empty, "Error obteniendo NoCompras. Contáctese con el administrador.");
                }
            }

            IPagedList<NoCompraModel> model = MapEntityToModel(NoCompraModel, page);
            CustomPagedList<NoCompraModel> pag = new CustomPagedList<NoCompraModel>();
            pag.Page = model;
            pag.FechaDesde = FechaDesde.Value;
            pag.FechaHasta = FechaHasta.Value;
            pag.IdEmpresa = Convert.ToInt32(IdEmpresa);
            pag.IdCliente = Convert.ToInt32(IdCliente);
            pag.IdVendedor = Convert.ToInt32(IdVendedor);
            pag.IdMotivo = Convert.ToInt32(IdMotivo);
            pag.IsDirectSale = isDirectSale == "1";
            pag.IdZona = Convert.ToInt32(IdZona);
            Session["Filter_NoCompras" + isDirectSale == "1" ? "_DS" : ""] = pag;
            return View(pag);
        }
        private List<NoCompraModel> AddNoVisitados(List<NoCompraModel> NoCompraModel, DateTime? fechaDesde, DateTime? fechaHasta, string idEmpresa, string idCliente, string idVendedor, string idZona)
        {
            if (Session["Clientes"] != null)
            {
                var vendedores = (IEnumerable<NumericValueSelectListItem>)Session["Vendedores"];
                int.TryParse(idZona, out int codzon);
                int.TryParse(idVendedor, out int codven);
                List<PedidoModel> pedidos = PedidosRealizados(fechaDesde, fechaHasta, idEmpresa, idVendedor, idZona);
                if(pedidos == null)
                    pedidos= new List<PedidoModel>();

                var clientes = (IEnumerable<NumericValueSelectListItem>)Session["Clientes"];
                foreach (var cliente in clientes)
                {
                    int.TryParse(idCliente, out int codcli);

                    if (pedidos.Exists(x => x.IdCliente == cliente.Value))
                        continue;

                    if (NoCompraModel.Exists(x => x.IdCliente == cliente.Value.ToString()))
                        continue;

                    if (codcli > 0 && cliente.Value != codcli)
                        continue;

                    if (cliente.AlternateData == null)
                        continue;
                    if (cliente.AlternateData.Detalle == null)
                        continue;
                    if (cliente.AlternateData.Detalle.Count < 13)
                        continue;

                    int.TryParse(cliente.AlternateData.Detalle[7], out int codzonr);
                    if (codzon > 0 && codzon != codzonr)
                        continue;

                    int.TryParse(cliente.AlternateData.Detalle[13], out int codvenr);
                    if (codvenr <= 0)
                        continue;
                    if (!vendedores.ToList().Exists(x => x.Value == codvenr))
                        continue;


                    if (codven > 0 && codven != codvenr)
                        continue;

                    //if (NoCompraModel.Exists(x => x.NroVendedor == codvenr.ToString()))
                    //    continue;

                    //09/05/2025 Pidio Sergio Castro que aunque no tenga localizacion se muestre
                    //if (string.IsNullOrEmpty(cliente.AlternateData.Detalle[11]))
                    //    continue;

                    //if (string.IsNullOrEmpty(cliente.AlternateData.Detalle[12]))
                    //    continue;

                    decimal.TryParse(cliente.AlternateData.Detalle[11], out decimal lon);
                    decimal.TryParse(cliente.AlternateData.Detalle[12], out decimal lat);



                    //if (lon == 0 || lat == 0)
                    //    continue;

                    //if(ExisteOperacionCliente(fechaDesde, fechaHasta, idEmpresa, cliente.Value.ToString(), "0", idZona))
                    //    continue;
                    //if (!ExisteOperacionCliente(fechaDesde, fechaHasta, idEmpresa, "0", codvenr.ToString(), idZona))
                    //    continue;

                    if (codvenr > 0)
                    {
                        NoCompraModel.Add(new NoCompraModel
                        {
                            FechaMotivo = DateTime.Now,
                            IdCliente = cliente.Value.ToString(),
                            IsDirectSale = true,
                            Latitud = lat,
                            Longitud = lon,
                            NombreCliente = cliente.Text,
                            NombreVendedor = "",
                            NroVendedor = codvenr.ToString(),
                            LatitudCliente = lat,
                            LongitudCliente = lon,
                            NombreMotivo = "NO VISITADO",
                            IdEmpresa = this.IdEmpresa
                        });

                    }
                }
            }
            return NoCompraModel;
        }

        private List<PedidoModel> PedidosRealizados(DateTime? fechaDesde, DateTime? fechaHasta, string idEmpresa, string idVendedor, string idZona)
        {
            List<PedidoModel> pedidoModel = null;

            using (var client = new HttpClient())
            {
                //La uri debe venir del config
                client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                string URL = "buscarpedidos/all/all";
                URL += "/" + idEmpresa + "/0/" + idVendedor + "/" + idZona;

                if (fechaDesde.HasValue)
                {
                    URL += "/" + fechaDesde.Value.ToString("yyyyMMdd");
                }
                else
                {
                    URL += "/-";
                }
                if (fechaHasta.HasValue)
                {
                    URL += "/" + fechaHasta.Value.ToString("yyyyMMdd");
                }
                else
                {
                    URL += "/-";
                }

                URL += "/1/0";

                var responseTask = client.GetAsync(URL);
                responseTask.Wait();

                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<List<PedidoModel>>();
                    readTask.Wait();
                    pedidoModel = readTask.Result;
                }
            }
            var vendedores = (IEnumerable<NumericValueSelectListItem>)Session["Vendedores"];
            var zonas = (IEnumerable<NumericValueSelectListItem>)Session["Zonas"];
            pedidoModel.ForEach(x => {
                try
                {
                    try
                    {
                        x.NombreVendedor = vendedores.FirstOrDefault(z => z.Value == Convert.ToInt32(x.NroVendedor)).Text;
                    }
                    catch
                    {
                        x.NombreVendedor = "SIN VENDEDOR";
                    }

                    try
                    {
                        x.NombreZona = zonas.FirstOrDefault(z => z.Value == x.IdZona).Text;

                    }
                    catch
                    {
                    }
                }
                catch
                {

                }
            });

            return pedidoModel;
        }
        private bool ExisteOperacionCliente(DateTime? fechaDesde, DateTime? fechaHasta, string idEmpresa, string idCliente, string idVendedor, string idZona)
        {
            bool existe = false;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                string URL = "existeoperacioncliente";
                URL += "/" + idEmpresa + "/" + idCliente + "/" + idVendedor + "/" + idZona;

                if (fechaDesde.HasValue)
                {
                    URL += "/" + fechaDesde.Value.ToString("yyyyMMdd");
                }
                else
                {
                    URL += "/-";
                }
                if (fechaHasta.HasValue)
                {
                    URL += "/" + fechaHasta.Value.ToString("yyyyMMdd");
                }
                else
                {
                    URL += "/-";
                }

                var responseTask = client.GetAsync(URL);
                responseTask.Wait();

                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<bool>();
                    readTask.Wait();
                    existe = readTask.Result;
                }
            }
            return existe;
        }

        private IPagedList<NoCompraModel> MapEntityToModel(List<NoCompraModel> result, int? page)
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
        [HttpGet]//usado
        public ActionResult GetMap(int id, int idCliente)
        {
            if (Session["_NoComprasDS"] != null)
            {
                var NoCompras = (List<NoCompraModel>)Session["_NoComprasDS"];
                NoCompraModel model = new NoCompraModel();
                if (id > 0) { model = NoCompras.FirstOrDefault(x => x.Id == id); }
                else if (idCliente > 0) { model = NoCompras.FirstOrDefault(x => x.IdCliente == idCliente.ToString()); }
                else { return new HttpStatusCodeResult(HttpStatusCode.BadRequest); }
                return PartialView("GeoMap", model);

            }
            else { return new HttpStatusCodeResult(HttpStatusCode.BadRequest); }
        }
        [HttpGet]
        public ActionResult SetMotivo(int idEmpresa)
        {
            var data = GetMotivosCombo(idEmpresa);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        private IEnumerable<NumericValueSelectListItem> GetMotivosCombo(int idEmpresa=0)
        {
            List<NumericValueSelectListItem> returnValue = new List<NumericValueSelectListItem>();
            var motivos = new List<MotivoNoCompraModel>();
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));

                string URL = "MotivoNoCompras/-/" + idEmpresa;
                var responseTask = client.GetAsync(URL);
                responseTask.Wait();

                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<List<MotivoNoCompraModel>>();
                    readTask.Wait();
                    motivos = readTask.Result;
                    motivos = motivos.OrderBy(x => x.Nombre).ToList();

                    returnValue = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Motivo",
                        Value = 0
                    }, new NumericValueSelectListItem(){
                        Text = "NO VISITADO",
                        Value = -1
                    }
                    };

                    motivos.ForEach(x =>
                    {
                        returnValue.Add(new NumericValueSelectListItem
                        {
                            Text = x.Nombre,
                            Value = x.IdMotivo
                        }); ;
                    });
                }
                else //web api sent error response 
                {
                    //Podría darse mayor detalle del error..

                    returnValue = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Motivo",
                        Value = 0
                    }, new NumericValueSelectListItem(){
                        Text = "NO VISITADO",
                        Value = -1
                    }
                    };


                    ModelState.AddModelError(string.Empty, "Error obteniendo Motivos de No Compra. Contáctese con el administrador.");
                }

            }

            returnValue= returnValue.OrderBy(x => x.Text).ToList();
            ViewBag.Motivos = returnValue;
            Session["Motivos"] = ViewBag.Motivos;

            return returnValue;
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

            List<NoCompraModel> list = (List<NoCompraModel>)Session["_NoComprasDS"];
            Type temp = typeof(NoCompraModel);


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