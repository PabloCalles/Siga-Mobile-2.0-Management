using OfficeOpenXml;
using PagedList;
using Softhouse.SigaMobile.BusinessComponent;
using Softhouse.SigaMobile.Entities;
using Softhouse.SigaMobile.Management.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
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
    public class ObjetivoController : Controller
    {

        public bool WithoutApi { get; set; }
        public int IdEmpresa { get; set; }
        public string BaseUrl { get; set; }
        public ActionResult Index(string sortOrder, string currentFilter, string searchString, int? page, string sucursal = "0", string empresa = "0", string departamento = "0", string vendedor = "0", string zona = "0", string tipo = "0")
        {
            try
            {
                ViewBag.CurrentSort = sortOrder;
                ViewBag.PageSize = 10;

                if (Session["_user"] == null)
                    return RedirectToRoute("Index", "Logueo");

                if (string.IsNullOrEmpty(currentFilter))
                    currentFilter = "all";
                if (string.IsNullOrEmpty(sortOrder))
                    sortOrder = "all";

                if (searchString != null)
                {
                    page = 1;
                }
                else
                {
                    searchString = currentFilter;
                }

                ViewBag.CurrentFilter = searchString;

                GetMonthYear();

                GetEmpresasSucursal();
                GetTipos();
                if (Session["_user"] != null)
                {
                    var user = (UsuarioModel)Session["_user"];
                    BaseUrl = user.UrlApi;
                    WithoutApi = user.WithoutApi;
                    if (WithoutApi) { BaseUrl = AspNetUtils.GetSetting("URIWEBAPI"); }
                    this.IdEmpresa = user.IdEmpresa;
                    if (!user.IsBackdoor)
                    {
                        empresa = user.IdEmpresa.ToString();
                    }
                    ViewBag.Vendedores = GetVendedoresCombo();
                    ViewBag.Zonas = GetZonasCombo();
                    ViewBag.Departamentos = GetDepartamentosCombo();
                }

                List<ObjetivoxSucursalModel> objetivos = null;
                var URL = AspNetUtils.GetSetting("URIWEBAPI");
                URL += "objetivos/search/" + sortOrder + "/"
                    + searchString + "/" + (string.IsNullOrEmpty(empresa) ? "0" : empresa.Trim()) 
                    + "/" + (string.IsNullOrEmpty(sucursal) ? "0" : sucursal.Trim())
                    + "/" + (string.IsNullOrEmpty(zona) ? "0" : zona.Trim())
                    + "/" + (string.IsNullOrEmpty(vendedor) ? "0" : vendedor.Trim())
                    + "/" + (string.IsNullOrEmpty(departamento) ? "0" : departamento.Trim())
                    + "/" + (string.IsNullOrEmpty(tipo) ? "0" : tipo.Trim()) + "/0/0";

                objetivos = UtilUI.GetAsyncApi<ObjetivoxSucursalModel>(URL);
                if (objetivos != null && objetivos.Count > 0)
                {
                    var vendedores = GetVendedoresCombo();
                    var zonas = GetZonasCombo();
                    var departamentos = GetDepartamentosCombo();
                    try
                    {
                        objetivos.ForEach(x =>
                        {
                            if (x.IdVendedor > 0) { x.NombreVendedor = vendedores.Count() > 1 ? vendedores.FirstOrDefault(z => z.Value == x.IdVendedor).Text : ""; }
                            if (x.IdZona > 0) { x.NombreZona = zonas.Count() > 1 ? zonas.FirstOrDefault(z => z.Value == x.IdZona).Text : ""; }
                            if (x.IdDepartamento > 0) { x.NombreDepartamento = departamentos.Count() > 1 ? departamentos.FirstOrDefault(z => z.Value == x.IdDepartamento).Text : ""; }
                        });
                    }
                    catch
                    {
                    }

                }
                else //web api sent error response 
                {
                    //Podría darse mayor detalle del error..

                    objetivos = new List<ObjetivoxSucursalModel>();
                    if (objetivos == null)
                    {
                        ModelState.AddModelError(string.Empty, "Error obteniendo Objetivos a Alcanzar. Contáctese con el administrador.");
                    }
                }
                Session["Objetivos"] = objetivos;

                //using (var client = new HttpClient())
                //{




                //    //client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));

                //    //var responseTask = client.GetAsync("objetivos/search/" + sortOrder + "/" 
                //    //    + searchString + "/" + empresa + "/" + sucursal 
                //    //    + "/" + zona + "/" + vendedor + "/" + departamento + "/" + tipo + "/0/0");
                //    //responseTask.Wait();

                //    //var result = responseTask.Result;
                //    //if (result.IsSuccessStatusCode)
                //    //{
                //    //    var readTask = result.Content.ReadAsAsync<List<ObjetivoxSucursalModel>>();
                //    //    readTask.Wait();
                //    //    objetivos = readTask.Result;
                //    //    var vendedores = GetVendedoresCombo();
                //    //    var zonas = GetZonasCombo();
                //    //    var departamentos = GetDepartamentosCombo();
                //    //    try
                //    //    {
                //    //        objetivos.ForEach(x =>
                //    //        {
                //    //            if (x.IdVendedor > 0) { x.NombreVendedor = vendedores.Count() > 1 ? vendedores.FirstOrDefault(z => z.Value == x.IdVendedor).Text : ""; }
                //    //            if (x.IdZona > 0) { x.NombreZona = zonas.Count() > 1 ? zonas.FirstOrDefault(z => z.Value == x.IdZona).Text : ""; }
                //    //            if (x.IdDepartamento > 0) { x.NombreDepartamento = departamentos.Count() > 1 ? departamentos.FirstOrDefault(z => z.Value == x.IdDepartamento).Text : ""; }
                //    //        });
                //    //    }
                //    //    catch
                //    //    {
                //    //    }
                //    //}
                //    //else //web api sent error response 
                //    //{
                //    //    //Podría darse mayor detalle del error..

                //    //    objetivos = new List<ObjetivoxSucursalModel>();

                //    //    ModelState.AddModelError(string.Empty, "Error obteniendo Objetivos a Alcanzar. Contáctese con el administrador.");
                //    //}
                //}

                IPagedList<ObjetivoxSucursalModel> model = MapEntityToModel(objetivos, page);

                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return RedirectToRoute("Index", "Logueo");
            }
        }

        private void GetMonthYear()
        {
            ViewBag.Months = new SelectList(Enumerable.Range(1, 12).Select(x =>
             new SelectListItem()
             {
                 Text = CultureInfo.CurrentCulture.DateTimeFormat.MonthNames[x - 1].ToUpper(),// + " (" + x + ")",
                 Value = x.ToString()
             }), "Value", "Text");



            ViewBag.Years = new SelectList(Enumerable.Range(DateTime.Today.Year, 20).Select(x =>

               new SelectListItem()
               {
                   Text = x.ToString(),
                   Value = x.ToString()
               }), "Value", "Text");
        }
        private IPagedList<ObjetivoxSucursalModel> MapEntityToModel(List<ObjetivoxSucursalModel> result, int? page)
        {
            int pageSize = ViewBag.PageSize;
            int pageNumber = (page ?? 1);
            return result.ToPagedList(pageNumber, pageSize);
        }
        // GET: Usuario/Create
        public ActionResult Create()
        {
            GetMonthYear();
            GetEmpresasSucursal();
            GetTipos();
            ViewBag.Vendedores = GetVendedoresCombo();
            ViewBag.Zonas = GetZonasCombo();
            ViewBag.Departamentos = GetDepartamentosCombo();
            ObjetivoxSucursalModel model = new ObjetivoxSucursalModel();
            return View(model);
        }

        private void GetEmpresasSucursal()
        {
            if (Session["_user"] != null)
            {
                var user = (UsuarioModel)Session["_user"];
                if (!user.IsBackdoor)
                {
                    ViewBag.Empresas = (IEnumerable<NumericValueSelectListItem>)GetEmpresasCombo()
                        .Where(x => x.Value == user.IdEmpresa)
                        .ToList();
                    ViewBag.Sucursales = (IEnumerable<NumericValueSelectListItem>)GetSucursalesCombo(user.IdEmpresa, false);
                }
                else
                {
                    ViewBag.Empresas = (IEnumerable<NumericValueSelectListItem>)GetEmpresasCombo();
                    ViewBag.Sucursales = new List<NumericValueSelectListItem>();
                }
            }
            else
            {
                ViewBag.Empresas = (IEnumerable<NumericValueSelectListItem>)GetEmpresasCombo();
                ViewBag.Sucursales = new List<NumericValueSelectListItem>();
            }
        }
        private void GetTipos()
        {
            var listcli = UtilBC.GetEnumeracion(typeof(Enums.TipoObjetivoxSucursal), false).ToList();
            listcli = listcli.Concat(new[]
            {
                    new NumericValueSelectListItem(){
                    Text = "Seleccione Tipo",
                    Value = 0
                    }
            }).ToList();

            ViewBag.Tipos = listcli.OrderBy(x => x.Value).ToList();

        }
        private IEnumerable<NumericValueSelectListItem> GetVendedoresCombo()
        {
            List<NumericValueSelectListItem> vendedores = new List<NumericValueSelectListItem>();

            vendedores = (List<NumericValueSelectListItem>)Session["Vendedores"];

            if (vendedores == null)
            {
                var URL = BaseUrl + "GetAllVendedores";
                if (WithoutApi)
                {
                    URL = BaseUrl + "vendedores/-/" + IdEmpresa;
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

                        ModelState.AddModelError(string.Empty, "Error obteniendo Vendedores. Contáctese con el administrador.");
                    }
                }

            }
            Session["Vendedores"] = vendedores;
            return vendedores;
        }
        private IEnumerable<NumericValueSelectListItem> GetDepartamentosCombo()
        {
            List<NumericValueSelectListItem> departamentos = new List<NumericValueSelectListItem>();
            departamentos = (List<NumericValueSelectListItem>)Session["Departamentos"];

            if (departamentos==null)
            {
                var URL = BaseUrl + "GetAllDepartamentos";
                if (WithoutApi)
                {
                    URL = AspNetUtils.GetSetting("URIWEBAPI") + "departamentos/-/" + IdEmpresa;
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
                        var lstDepositos = UtilUI.Deserialize<List<DepartamentoModel>>(responseJson, true);

                        departamentos = new List<NumericValueSelectListItem> {new NumericValueSelectListItem()
                        {
                        Text = "Seleccione Departamento",
                        Value = 0



                        }
                    };

                        lstDepositos.ForEach(x =>
                        {
                            departamentos.Add(new NumericValueSelectListItem
                            {
                                Text = x.NombreDepartamento,
                                Value = Convert.ToInt32(x.CodigoDepartamento)
                            }); ;
                        });
                    }
                    else //web api sent error response 
                    {
                        //Podría darse mayor detalle del error..

                        departamentos = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Departamento",
                        Value = 0
                    }
                };

                        ModelState.AddModelError(string.Empty, "Error obteniendo Departamentos. Contáctese con el administrador.");
                    }
                }

            }
            Session["Departamentos"] = departamentos;
            return departamentos;
        }
        private IEnumerable<NumericValueSelectListItem> GetZonasCombo()
        {
            List<NumericValueSelectListItem> zonas = new List<NumericValueSelectListItem>();

            zonas = (List<NumericValueSelectListItem>)Session["Zonas"];

            if (zonas == null)
            {
                var URL = BaseUrl + "GetAllZonas";
                if (WithoutApi)
                {
                    URL = BaseUrl + "zonas/-/0/" + IdEmpresa;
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
            Session["Zonas"] = zonas;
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ObjetivoxSucursalModel objetivo)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    GetMonthYear();
                    GetEmpresasSucursal();
                    GetTipos();
                    ViewBag.Vendedores = GetVendedoresCombo();
                    ViewBag.Zonas = GetZonasCombo();
                    ViewBag.Departamentos = GetDepartamentosCombo();
                    var user = (UsuarioModel)Session["_user"];
                    if (!decimal.TryParse(objetivo.Valor, out decimal valor))
                    {
                        ModelState.AddModelError("Valor", "Por favor, ingresa el objetivo a alcanzar.");
                        if (objetivo.IdSucursal > 0)
                        {
                            objetivo.IdEmpresa = 0;
                        }
                    }
                    if (valor == 0)
                    {
                        ModelState.AddModelError("Valor", "Por favor, ingresa el objetivo a alcanzar.");
                        if (objetivo.IdSucursal > 0)
                        {
                            objetivo.IdEmpresa = 0;
                        }
                    }

                    if (!user.IsBackdoor)
                    {
                        objetivo.IdEmpresa = user.IdEmpresa;
                    }
                    using (var client = new HttpClient())
                    {
                        client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                        var postTask = client.PostAsJsonAsync("objetivo", objetivo);
                        postTask.Wait();

                        var result = postTask.Result;
                        if (result.IsSuccessStatusCode)
                        {
                            return RedirectToAction("Index");
                        }
                        else
                        {
                            ModelState.AddModelError("", "No se pueden guardar los cambios. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
                        }


                    }

                    //if (objetivo.IdSucursal != 0 || objetivo.IdVendedor != 0 
                    //    || objetivo.IdZona != 0 || objetivo.IdDepartamento != 0)
                    //{
                    //    if (!user.IsBackdoor)
                    //    {
                    //        objetivo.IdEmpresa = user.IdEmpresa;
                    //    }
                    //    using (var client = new HttpClient())
                    //    {
                    //        client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                    //        var postTask = client.PostAsJsonAsync("objetivo", objetivo);
                    //        postTask.Wait();

                    //        var result = postTask.Result;
                    //        if (result.IsSuccessStatusCode)
                    //        {
                    //            return RedirectToAction("Index");
                    //        }
                    //        else
                    //        {
                    //            ModelState.AddModelError("", "No se pueden guardar los cambios. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
                    //        }


                    //    }
                    //}
                    //else
                    //{
                    //    if (objetivo.IdSucursal == 0)
                    //        ModelState.AddModelError("IdSucursal", "Por favor, ingresa la sucursal  para el objetivo a alcanzar");
                    //    if (objetivo.IdVendedor == 0)
                    //        ModelState.AddModelError("IdVendedor", "Por favor, ingresa el vendedor  para el objetivo a alcanzar");
                    //    if (objetivo.IdZona == 0)
                    //        ModelState.AddModelError("IdZona", "Por favor, ingresa la zona  para el objetivo a alcanzar");
                    //    if (objetivo.IdDepartamento == 0)
                    //        ModelState.AddModelError("IdSucursal", "Por favor, ingresa el departamento  para el objetivo a alcanzar");
                    //}
                }
            }
            catch
            {
                ModelState.AddModelError("", "No se pueden guardar los cambios. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
            }
            return View(objetivo);
        }
        public ActionResult Edit(int? id)
        {
            GetEmpresasSucursal();
            GetMonthYear();
            GetTipos();
            ViewBag.Vendedores = GetVendedoresCombo();
            ViewBag.Zonas = GetZonasCombo();
            ViewBag.Departamentos = GetDepartamentosCombo();
            ObjetivoxSucursalModel model;
            if (!id.HasValue || id.Value == 0)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            using (var client = new HttpClient())
            {
                //La uri debe venir del config
                client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                var responseTask = client.GetAsync("objetivo/" + id.Value);
                responseTask.Wait();
                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<ObjetivoxSucursalModel>();
                    readTask.Wait();
                    model = readTask.Result;

                }
                else
                {
                    model = new ObjetivoxSucursalModel();
                    return HttpNotFound();
                }


            }

            if (model == null)
            {
                return HttpNotFound();
            }

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ObjetivoxSucursalModel objetivo)
        {
            GetMonthYear();
            GetTipos();
            ViewBag.Vendedores = GetVendedoresCombo();
            ViewBag.Zonas = GetZonasCombo();
            ViewBag.Departamentos = GetDepartamentosCombo();
            try
            {
                if (ModelState.IsValid)
                {
                    if (!decimal.TryParse(objetivo.Valor, out decimal valor))
                    {
                        ModelState.AddModelError("Valor", "Por favor, ingresa el objetivo a alcanzar.");
                        if (objetivo.IdSucursal > 0)
                        {
                            objetivo.IdEmpresa = 0;
                        }
                    }
                    if (valor == 0)
                    {
                        ModelState.AddModelError("Valor", "Por favor, ingresa el objetivo a alcanzar.");
                        if (objetivo.IdSucursal > 0)
                        {
                            objetivo.IdEmpresa = 0;
                        }
                    }

                    using (var client = new HttpClient())
                    {
                        //La uri debe venir del config
                        client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                        var postTask = client.PutAsJsonAsync("objetivo", objetivo);
                        postTask.Wait();

                        var result = postTask.Result;
                        if (result.IsSuccessStatusCode)
                        {
                            return RedirectToAction("Index");
                        }
                        else
                        {
                            ModelState.AddModelError("", "No se pueden guardar los cambios. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
                        }


                    }

                    //if (objetivo.IdSucursal != 0 || objetivo.IdVendedor != 0
                    //    || objetivo.IdZona != 0 || objetivo.IdDepartamento != 0)
                    //{
                    //    using (var client = new HttpClient())
                    //    {
                    //        //La uri debe venir del config
                    //        client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                    //        var postTask = client.PutAsJsonAsync("objetivo", objetivo);
                    //        postTask.Wait();

                    //        var result = postTask.Result;
                    //        if (result.IsSuccessStatusCode)
                    //        {
                    //            return RedirectToAction("Index");
                    //        }
                    //        else
                    //        {
                    //            ModelState.AddModelError("", "No se pueden guardar los cambios. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
                    //        }


                    //    }
                    //}
                    //else
                    //{
                    //    if (objetivo.IdSucursal == 0)
                    //        ModelState.AddModelError("IdSucursal", "Por favor, ingresa la sucursal  para el objetivo a alcanzar");
                    //    if (objetivo.IdVendedor == 0)
                    //        ModelState.AddModelError("IdVendedor", "Por favor, ingresa el vendedor  para el objetivo a alcanzar");
                    //    if (objetivo.IdZona == 0)
                    //        ModelState.AddModelError("IdZona", "Por favor, ingresa la zona  para el objetivo a alcanzar");
                    //    if (objetivo.IdDepartamento == 0)
                    //        ModelState.AddModelError("IdSucursal", "Por favor, ingresa el departamento  para el objetivo a alcanzar");
                    //}
                }
            }
            catch
            {
                ModelState.AddModelError("", "No se pueden guardar los cambios. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
            }

            return View(objetivo);
        }
        public ActionResult Delete(int? id)
        {
            if (!id.HasValue || id.Value == 0)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            try
            {
                using (var client = new HttpClient())
                {
                    //La uri debe venir del config
                    client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                    var deleteTask = client.DeleteAsync("objetivo/del/" + id.Value.ToString());
                    deleteTask.Wait();

                    var result = deleteTask.Result;
                    if (result.IsSuccessStatusCode)
                    {
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ModelState.AddModelError("", "No se pudo eliminar el registro. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
                    }


                }
            }
            catch
            {
                ModelState.AddModelError("", "No se pueden guardar los cambios. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult SetSucursal(int idEmpresa)
        {
            ViewBag.Empresas = (IEnumerable<NumericValueSelectListItem>)GetEmpresasCombo();
            if (idEmpresa > 0)
                ViewBag.Sucursales = (IEnumerable<NumericValueSelectListItem>)GetSucursalesCombo(idEmpresa, true);
            else
                ViewBag.Sucursales = new List<NumericValueSelectListItem>();

            var data = (List<NumericValueSelectListItem>)ViewBag.Sucursales;
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        private IEnumerable<NumericValueSelectListItem> GetSucursalesCombo(int idEmpresa, bool isBackdoor)
        {
            List<NumericValueSelectListItem> sucursales;
            using (var client = new HttpClient())
            {
                //La uri debe venir del config
                client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));

                var responseTask = client.GetAsync("sucursales/" + idEmpresa + "/combo/" + (isBackdoor ? 0 : (int)Enums.EstadoEntidad.Aceptado));
                responseTask.Wait();

                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<List<NumericValueSelectListItem>>();
                    readTask.Wait();
                    sucursales = readTask.Result;
                }
                else //web api sent error response 
                {
                    //Podría darse mayor detalle del error..

                    sucursales = new List<NumericValueSelectListItem>();

                    ModelState.AddModelError(string.Empty, "Error obteniendo Sucursales. Contáctese con el administrador.");
                }
            }

            return sucursales;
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
        public void ExportData()
        {
            string nombreHoja = "Objetivos";
            string fileName = String.Concat("Objetivos".Where(c => !Char.IsWhiteSpace(c))) + DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".xls";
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

            List<ObjetivoxSucursalModel> list = (List<ObjetivoxSucursalModel>)Session["Objetivos"];
            Type temp = typeof(ObjetivoxSucursalModel);


            string[] exclCol = null;
            string[] requestCol = { "NOMBRESUCURSAL", "NOMBREZONA", "NOMBREVENDEDOR",  "NOMBREDEPARTAMENTO"
                    , "TIPOSTR", "PERIODO", "VALOR"};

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