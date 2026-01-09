using Newtonsoft.Json;
using PagedList;
using Softhouse.SigaMobile.BusinessComponent;
using Softhouse.SigaMobile.Entities;
using Softhouse.SigaMobile.Management.Models;
using System;
using System.Collections.Generic;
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
    public class DirectSaleController : Controller
    {
        public bool WithoutApi { get; set; }
        public int IdEmpresa { get; set; }
        public ActionResult Index(string sortOrder, string currentFilter, string searchString, int? page, DateTime? FechaDesde, DateTime? FechaHasta, string IdEmpresa = "0" , string IdVendedor = "0", string IdCliente = "0", string IdZona = "0", bool ShowOrders = true, bool ShowPayments = true, bool ShowNotBuy = true, bool ShowUbiCliente = true)
        {

            ViewBag.CurrentSort = sortOrder;
            ViewBag.PageSize = 10;

            if (Session["_user"] == null)
                return RedirectToRoute("Index", "Logueo");

            if (string.IsNullOrEmpty(IdCliente))
                IdCliente = "0";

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
                if (!user.IsBackdoor||WithoutApi)
                {
                    IdEmpresa = user.IdEmpresa.ToString();
                }
                if (user.IsBackdoor && IdEmpresa == "0")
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

            List<SeguimientoModel> seguimientoModel = new List<SeguimientoModel>();
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                string URL = "seguimiento";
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

                URL += "/" + IdEmpresa + "/" + IdCliente + "/" + IdVendedor + "/" + IdZona;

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

                URL += "/1/0";//Por ahora /{isDirectSale}/{idWorkDay}

                var responseTask = client.GetAsync(URL);
                responseTask.Wait();

                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<List<SeguimientoModel>>();
                    readTask.Wait();
                    seguimientoModel = readTask.Result;

                    seguimientoModel = AddNoVisitados(seguimientoModel, IdCliente, IdVendedor, IdZona);

                    seguimientoModel.ForEach(x=> 
                    {
                        x.DireccionCliente = GetDireccionCliente(x.IdCliente);
                        if (string.IsNullOrEmpty(x.NombreVendedor)) { x.NombreVendedor = GetVendedorName(x.NroVendedor); }
                    });


                    seguimientoModel = seguimientoModel.OrderBy(x => x.FechaSeguimiento).OrderBy(x => x.IdCliente).ToList();

                    Session["_seguimiento"] = seguimientoModel;
                }
                else 
                {
                    seguimientoModel = new List<SeguimientoModel>();

                    ModelState.AddModelError(string.Empty, "Error obteniendo seguimiento. Contáctese con el administrador.");
                }
            }
            // Solicitó el 29/11/2022 Ezequiel que filtre sin la necesidad de un submit
            //if (!ShowOrders)
            //{
            //    seguimientoModel = seguimientoModel.Where(x => x.Origen != "Pedido").ToList();
            //}
            //if (!ShowPayments)
            //{
            //    seguimientoModel = seguimientoModel.Where(x => x.Origen != "Recibo").ToList();
            //}
            //if (!ShowNotBuy)
            //{
            //    seguimientoModel = seguimientoModel.Where(x => x.Origen != "NoCompra").ToList();
            //}
            SeguimientoFilterModel<SeguimientoModel> pag = new SeguimientoFilterModel<SeguimientoModel>();
            pag.Items = seguimientoModel;
            pag.CantidadPedidos = seguimientoModel.Count(x => x.Origen == "Pedido");
            pag.CantidadRecibos = seguimientoModel.Count(x => x.Origen == "Recibo");
            pag.CantidadNoCompras = seguimientoModel.Count(x => x.Origen == "NoCompra");
            pag.TotalPedidos = seguimientoModel.Where(x => x.Origen == "Pedido").Sum(x => x.Total);
            pag.TotalRecibos = seguimientoModel.Where(x => x.Origen == "Recibo").Sum(x => x.Total);
            pag.FechaDesde = FechaDesde.Value;
            pag.FechaHasta = FechaHasta.Value;
            pag.IdEmpresa = Convert.ToInt32(IdEmpresa);
            pag.IdCliente = Convert.ToInt32(IdCliente);
            pag.IdVendedor = Convert.ToInt32(IdVendedor);
            pag.IdZona = Convert.ToInt32(IdZona);
            pag.ShowOrders = ShowOrders;
            pag.ShowPayments = ShowPayments;
            pag.ShowNotBuy = ShowNotBuy;
            pag.ShowUbiCliente = ShowUbiCliente;
            EmpresaBC _empBC = new EmpresaBC();
            var emp = _empBC.GetPorId(pag.IdEmpresa);
            pag.LatitudEmpresa = emp.Latitud;
            pag.LongitudEmpresa = emp.Longitud;
            Session["Filter_Seguimiento_DS"] = pag;
            return View(pag);
        }

        private List<SeguimientoModel> AddNoVisitados(List<SeguimientoModel> seguimientoModel, string idCliente, string idVendedor, string idZona)
        {
            if (Session["Clientes"] != null)
            {
                var clientes = (IEnumerable<NumericValueSelectListItem>)Session["Clientes"];
                foreach(var cliente in clientes) 
                {
                    int.TryParse(idCliente, out int codcli);
                    int.TryParse(idZona, out int codzon);
                    int.TryParse(idVendedor, out int codven);


                    if (seguimientoModel.Exists(x => x.IdCliente == cliente.Value))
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

                    if (codven > 0 && codven != codvenr)
                        continue;

                    if (!seguimientoModel.Exists(x => x.NroVendedor == codvenr.ToString()))
                        continue;


                    if (string.IsNullOrEmpty(cliente.AlternateData.Detalle[11]))
                        continue;

                    if (string.IsNullOrEmpty(cliente.AlternateData.Detalle[12]))
                        continue;

                    decimal.TryParse(cliente.AlternateData.Detalle[11], out decimal lon);
                    decimal.TryParse(cliente.AlternateData.Detalle[12], out decimal lat);



                    if (lon == 0 || lat == 0) 
                        continue;

                    seguimientoModel.Add(new SeguimientoModel
                    {
                        FechaSeguimiento = DateTime.Now,
                        IdCliente = cliente.Value,
                        //IdWorkDay = p.IdWorkDay,
                        IsDirectSale = true,
                        Latitud = lat,
                        Longitud = lon,
                        NombreCliente = cliente.Text,
                        NombreVendedor = "",
                        NroVendedor = codvenr.ToString(),
                        Total = 0,
                        Origen = "NoCompra",
                        LatitudCliente = lat,
                        LongitudCliente = lon,
                        CantidadItems = 0,
                        MotivoNoCompra = "NO VISITADO"
                    });

                }
            }
            return seguimientoModel;
        }

        private string GetVendedorName(string nroVendedor)
        {
            if (string.IsNullOrEmpty(nroVendedor))
                return "Sin Vendedor";


            string returnvalue = "";
            try
            {
                if (Session["Vendedores"] == null)
                {
                    var user = (UsuarioModel)Session["_user"];
                    string baseUrl = user.UrlApi;
                    ViewBag.VendedoresPV = GetVendedoresCombo(baseUrl);
                    Session["Vendedores"] = ViewBag.VendedoresPV;
                }
                var vendedores = (IEnumerable<NumericValueSelectListItem>)Session["Vendedores"];
                var vendedor = vendedores.FirstOrDefault(x => x.Value == Convert.ToInt32(nroVendedor));
                if (vendedor != null)
                {
                    returnvalue = vendedor.Text;
                }
                else { returnvalue = "Sin Vendedor Asignado"; }

            }
            catch
            {

                returnvalue = "Sin Vendedor";
            }
            return returnvalue;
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
                    returnvalue = UtilUI.ReplaceCharacter(cliente.AlternateData.Detalle[0]);
                }
            }


            return returnvalue;
        }
        public string GetLongitudCliente(int idCliente)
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
                URL = urlApi + "clientes/-/0/0/0/" + IdEmpresa;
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
                else  
                {
                    clientes = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Cliente",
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
        public ActionResult GetMap()
        {
            if (Session["Filter_Seguimiento_DS"] != null)
            {
                SeguimientoFilterModel<SeguimientoModel> pag = (SeguimientoFilterModel<SeguimientoModel>)Session["Filter_Seguimiento_DS"];
                return PartialView("GeoMap", pag);

            }
            else { return new HttpStatusCodeResult(HttpStatusCode.BadRequest); }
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

    }
}