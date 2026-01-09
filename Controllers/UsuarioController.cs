using MySqlX.XDevAPI.Common;
using Newtonsoft.Json;
using PagedList;
using Softhouse.SigaMobile.BusinessComponent;
using Softhouse.SigaMobile.Entities;
using Softhouse.SigaMobile.Management.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Ubiety.Dns.Core;
using Utils;

namespace Softhouse.SigaMobile.Management.Controllers
{
    [SessionTimeout]
    public class UsuarioController : Controller
    {

        UsuarioBC _userBC = new UsuarioBC();
        EmpresaBC _empresaBC = new EmpresaBC();
        // GET: Usuarios
        public ActionResult index(string sortOrder, string currentFilter, string searchString, int? page, string IdEmpresa = "0")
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

                if (searchString != null && searchString.ToUpper() != "ALL")
                {
                    page = 1;
                }
                else
                {
                    searchString = currentFilter;
                }

                ViewBag.CurrentFilter = searchString;

                GetEmpresasSucursal();

                if (Session["_user"] != null)
                {
                    var user = (UsuarioModel)Session["_user"];
                    if (!user.IsBackdoor)
                    {
                        IdEmpresa = user.IdEmpresa.ToString();
                    }
                }

                List<UsuarioModel> usuarios = null;

                using (var client = new HttpClient())
                {
                    //La uri debe venir del config
                    client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                    string estado = "0";
                    var responseTask = client.GetAsync("usuarios/search/" + sortOrder + "/" + searchString + "/" + estado + "/" + IdEmpresa);
                    responseTask.Wait();

                    var result = responseTask.Result;
                    if (result.IsSuccessStatusCode)
                    {
                        var readTask = result.Content.ReadAsAsync<List<UsuarioModel>>();
                        readTask.Wait();
                        usuarios = readTask.Result;
                        var zonas = (IEnumerable<NumericValueSelectListItem>)Session["Zonas"];
                        usuarios.ForEach(x => {
                            try
                            {
                                if (x.IdZona > 0)
                                {
                                    x.NombreZona = zonas.FirstOrDefault(z => z.Value == x.IdZona).Text;
                                }
                                else { x.NombreZona = ""; }

                            }
                            catch
                            {
                            }
                        });
                    }
                    else //web api sent error response 
                    {
                        //Podría darse mayor detalle del error..

                        usuarios = new List<UsuarioModel>();

                        ModelState.AddModelError(string.Empty, "Error obteniendo Usuarios. Contáctese con el administrador.");
                    }
                }

                IPagedList<UsuarioModel> model = MapEntityToModel(usuarios, page);
                CustomPagedList<UsuarioModel> pag = new CustomPagedList<UsuarioModel>();
                pag.Page = model;
                pag.IdEmpresa = Convert.ToInt32(IdEmpresa);
                Session["Filter_usuario"] = pag;

                GetModulosPermisos();
                return View(pag);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return RedirectToRoute("Index", "Logueo");
            }
        }

        private void GetModulosPermisos()
        {
            List<ModuloPermisoModel> modulos = new List<ModuloPermisoModel>();
            modulos = (List<ModuloPermisoModel>)Session["Modulos"];
            if(modulos == null)
            {
                using (var client = new HttpClient())
                {
                    //La uri debe venir del config
                    client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));

                    var responseTask = client.GetAsync("modulos/-/-");
                    responseTask.Wait();

                    var result = responseTask.Result;
                    if (result.IsSuccessStatusCode)
                    {
                        var readTask = result.Content.ReadAsAsync<List<ModuloPermisoModel>>();
                        readTask.Wait();
                        modulos = readTask.Result;
                        modulos = modulos.OrderBy(x => x.NombreModulo).ToList();
                    }
                    else //web api sent error response 
                    {
                        //Podría darse mayor detalle del error..

                        modulos = new List<ModuloPermisoModel>();
                        ModelState.AddModelError(string.Empty, "Error obteniendo Modulos. Contáctese con el administrador.");
                    }
                }
                Session["Modulos"] = modulos;
            }
        }

        private IPagedList<UsuarioModel> MapEntityToModel(List<UsuarioModel> result, int? page)
        {
            int pageSize = ViewBag.PageSize;
            int pageNumber = (page ?? 1);
            return result.ToPagedList(pageNumber, pageSize);
        }
        // GET: Usuario/Create
        public ActionResult Create()
        {
            GetEmpresasSucursal();
            var user = (UsuarioModel)Session["_user"];
            GetCombos(user.IdEmpresa);

            UsuarioModel model = new UsuarioModel();
            model.Email = string.Empty;
            model.Password = string.Empty;
            Session.Remove("CurrentUser");
            ModelState.Clear();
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(UsuarioModel usuario)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    GetEmpresasSucursal();
                    var user = (UsuarioModel)Session["_user"];
                    GetCombos(user.IdEmpresa);
                    if (!ExisteUsuarioxEmail(usuario.Email))
                    {
                        if (usuario.IdSucursal > 0 || usuario.IsSuperUser)
                        {
                            if (!user.IsBackdoor)
                            {
                                usuario.IdEmpresa = user.IdEmpresa;
                            }
                            usuario.Estado = Enums.EstadoUsuario.Aceptado;
                            //if (!usuario.IsBackdoor && !usuario.IsSuperUser && string.IsNullOrEmpty(usuario.NroVendedor))
                            //{
                            //    ModelState.AddModelError("NroVendedor", "Por favor, ingresa el vendedor de SIGA asociado.");
                            //}
                            //else
                            //{
                            using (var client = new HttpClient())
                            {
                                //La uri debe venir del config
                                client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));

                                var postTask = client.PostAsJsonAsync<UsuarioModel>("usuario", usuario);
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
                            //}
                        }
                        else
                        {
                            ModelState.AddModelError("IdSucursal", "Por favor, ingresa la sucursal a la que pertenece el usuario");
                        }
                    }
                    else
                    {
                        ModelState.AddModelError("Email", "El E-mail \"" + usuario.Email + "\" ya está registrado.");
                    }
                }
            }
            catch
            {
                ModelState.AddModelError("", "No se pueden guardar los cambios. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
            }
            return View(usuario);
        }
        public ActionResult Edit(int? id)
        {
            UsuarioModel model;
            if (!id.HasValue || id.Value == 0)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            using (var client = new HttpClient())
            {
                //La uri debe venir del config
                client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                var responseTask = client.GetAsync("usuario/" + id.Value);
                responseTask.Wait();
                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<UsuarioModel>();
                    readTask.Wait();
                    model = readTask.Result;

                    model.Password = CryptoHelper.DecryptKeyValue(model.Password);

                    model.Permisos = MapPermisos(model.Permisos, id.Value);
                    GetCombos(model.IdEmpresa);


                }
                else
                {
                    model = new UsuarioModel();
                    return HttpNotFound();
                }


            }

            if (model == null)
            {
                return HttpNotFound();
            }
            Session["PermisosUsuario" + id.Value] = model.Permisos;
            Session["IdUsuario"] = id.Value;
            Session["CurrentUser"] = model;

            model.Permisos = null;
            return View(model);
        }
        [HttpPost]
        public ActionResult SetPermisos(string[] chks)
        {
            if (chks != null)
            {
                Session["PermisosUsuarioChk"] = chks;
            }

            if (chks != null)
            {
                using (var client = new HttpClient())
                {


                    client.Timeout = TimeSpan.FromMinutes(10);
                    JsonSerializerSettings set = new JsonSerializerSettings();
                    set.NullValueHandling = NullValueHandling.Ignore;
                    //set.DefaultValueHandling = DefaultValueHandling.Ignore;
                    set.DateFormatHandling = DateFormatHandling.MicrosoftDateFormat;

                    client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                    var URL = client.BaseAddress + "usuario/permisos";


                    PermisoxUsuarioRequest request = new PermisoxUsuarioRequest();
                    request.IdUsuario = Convert.ToString(Session["IdUsuario"]);

                    var permisos = ((IList<PermisoxUsuarioModel>)Session["PermisosUsuario" + request.IdUsuario])
                                .Where(x =>
                                    chks.ToList().Contains(x.IdPermiso.ToString())
                                ).ToList();

                    request.Permisos = permisos;



                    var jsonRequest = JsonConvert.SerializeObject(request, set);
                    var stringContent = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                    var postTask = client.PostAsync(URL, stringContent);
                    postTask.Wait();

                    var result = postTask.Result;
                    if (!result.IsSuccessStatusCode)
                    {
                        ModelState.AddModelError("", "No se pueden guardar los cambios. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
                    }


                }

            }

            return Json(new { success = chks });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(UsuarioModel usuario)
        {
            try
            {
                GetEmpresasSucursal();
                GetCombos(usuario.IdEmpresa);
                if (ModelState.IsValid)
                {
                    if (!ExisteUsuarioxEmail(usuario.Email)) { 
                        var user = (UsuarioModel)Session["_user"];
                        if (user.IsBackdoor || usuario.IdSucursal > 0 || usuario.IsSuperUser)
                        {
                            string[] chks = (string[])Session["PermisosUsuarioChk"];
                            if (chks != null)
                            {
                                usuario.Permisos = ((IList<PermisoxUsuarioModel>)Session["PermisosUsuario" + usuario.Id])
                                    .Where(x =>
                                        chks.ToList().Contains(x.IdPermiso.ToString())
                                    ).ToList();
                            }
                            else
                            {
                                usuario.Permisos = ((IList<PermisoxUsuarioModel>)Session["PermisosUsuario" + usuario.Id])
                                    .Where(x => x.IsAwarded).ToList();
                            }
                        }
                        var verVtaDirecta = Security.TienePermiso(Security.Permisos.VentaDirecta, user);
                        var verPreventa = Security.TienePermiso(Security.Permisos.Preventa, user);

                        if (!user.IsBackdoor && !user.IsSuperUser && string.IsNullOrEmpty(usuario.NroVendedor) && (verPreventa || verVtaDirecta))
                        {
                            ModelState.AddModelError("NroVendedor", "Por favor, ingresa el vendedor de SIGA asociado.");
                        }
                        else
                        {
                            using (var client = new HttpClient())
                            {
                                //La uri debe venir del config
                                client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                                var postTask = client.PutAsJsonAsync("usuario", usuario);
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
                        }
                    }
                    else
                    {
                        ModelState.AddModelError("Email", "El E-mail \"" + usuario.Email + "\" ya está registrado.");
                    }
                }
                else
                {
                    ModelState.AddModelError("IdSucursal", "Por favor, ingresa la sucursal a la que pertenece el usuario");
                }

            }
            catch
            {
                ModelState.AddModelError("", "No se pueden guardar los cambios. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
            }

            return View(usuario);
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
                    var deleteTask = client.DeleteAsync("usuario/del/" + id.Value.ToString());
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

                try
                {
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
                catch (SocketException se)
                {
                    empresas = ExceptionHelper(se.Message, "empresa");
                }
                catch (WebException ex)
                {
                    empresas = ExceptionHelper(ex.Message, "empresa");
                }
                catch (Exception ge)
                {
                    empresas = ExceptionHelper(ge.Message, "empresa");
                }
            }

            return empresas;
        }
        private IList<PermisoxUsuarioModel> MapPermisos(IList<PermisoxUsuarioModel> permisos, int idUsuario)
        {
            var lstPermisos = new List<PermisoxUsuarioModel>();
            var allPermisos = _userBC.GetAllPermiso("", 0);
            allPermisos.ToList().ForEach(x =>
            {
                lstPermisos.Add(new PermisoxUsuarioModel
                {
                    Id = 0,
                    IdPermiso = x.Id,
                    IdUsuario = idUsuario,
                    NombrePermiso = x.Nombre,
                    IsAwarded = false
                });
            });
            permisos.ToList().ForEach(x =>
            {
                for (int c = 0; c < lstPermisos.Count(); c++)
                {
                    if (lstPermisos[c].IdPermiso == x.IdPermiso)
                    {
                        lstPermisos[c].Id = x.Id;
                        lstPermisos[c].IdUsuario = x.IdUsuario;
                        lstPermisos[c].IsAwarded = true;
                    }
                }

            });
            return lstPermisos;
        }

        [HttpGet]
        public JsonResult CheckEmail(string email)
        {
            bool exists = ExisteUsuarioxEmail(email);
            return Json(new { exists = exists }, JsonRequestBehavior.AllowGet);
        }

        private bool ExisteUsuarioxEmail(string email)
        {
            List<UsuarioModel> usuarios = default;
            bool exists = false;

            if ("sh@sh" != email && !string.IsNullOrEmpty(email))
            {
                usuarios = GetUsuarioxMail(email);
                if (Session["CurrentUser"] != null)
                {
                    var user = (UsuarioModel)Session["CurrentUser"];
                    if (usuarios != null && usuarios.Count > 0)
                    {
                        exists = usuarios.Any(u => u.Email == email && u.Id!=user.Id);
                    }

                }
                else
                {
                    if (usuarios != null && usuarios.Count > 0)
                    {
                        exists = usuarios.Any(u => u.Email == email);
                    }
                }
            }

            return exists;
        }

        private static List<UsuarioModel> GetUsuarioxMail(string email)
        {
            List<UsuarioModel> usuarios = default;
            HttpResponseMessage result = new HttpResponseMessage();
            using (var client = new HttpClient())
            {
                var url = AspNetUtils.GetSetting("URIWEBAPI");
                url += "usuarios/0/0/" + email + "/-";

                var responseTask = client.GetAsync(url);
                responseTask.Wait();

                result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsStringAsync();
                    readTask.Wait();
                    var responseJson = readTask.Result;
                    usuarios = UtilUI.Deserialize<List<UsuarioModel>>(responseJson, true);
                }



            }

            return usuarios;
        }

        [HttpGet]
        public ActionResult GetAllCombos(int idEmpresa)
        {
            GetCombos(idEmpresa);
            var vendedores = (List<NumericValueSelectListItem>)ViewBag.Vendedores;
            var zonas = (List<NumericValueSelectListItem>)ViewBag.Zonas;
            var listas = (List<NumericValueSelectListItem>)ViewBag.Listas;
            var data = new List<List<NumericValueSelectListItem>>();
            data.Add(vendedores);
            data.Add(zonas);
            data.Add(listas);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        private void GetCombos(int idEmpresa)
        {
            //var user = (UsuarioModel)Session["_user"];
            var emp = _empresaBC.GetPorId(idEmpresa);
            string baseUrl = emp.UrlApi;
            if (emp.WithoutApi) { baseUrl = AspNetUtils.GetSetting("URIWEBAPI"); }


            ViewBag.Vendedores = GetVendedoresCombo(baseUrl, emp);
            ViewBag.Zonas = GetZonasCombo(baseUrl, emp);
            ViewBag.Listas = GetListasCombo(baseUrl, emp);
        }
        private IEnumerable<NumericValueSelectListItem> GetVendedoresCombo(string urlApi, Empresa empresa)
        {
            List<NumericValueSelectListItem> vendedores = new List<NumericValueSelectListItem>();
            var URL = urlApi + "GetAllVendedores";
            if (empresa.WithoutApi)
            {
                URL = urlApi + "vendedores/-/" + empresa.Id;
            }
            using (var client = new HttpClient())
            {
                HttpResponseMessage result = new HttpResponseMessage();
                try
                {
                    var responseTask = client.GetAsync(URL);
                    responseTask.Wait();

                    result = responseTask.Result;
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

                        ModelState.AddModelError(string.Empty, "Error obteniendo vendedores. Contáctese con el administrador.");
                    }

                }
                catch (HttpRequestException re)
                {
                    vendedores = ExceptionHelper((int)result.StatusCode + " - " + result.ReasonPhrase + " - " + re.Message, "Vendedor");
                }
                catch (SocketException se)
                {
                    vendedores = ExceptionHelper((int)result.StatusCode + " - " + result.ReasonPhrase + " - " + se.Message, "Vendedor");
                }
                catch (WebException ex)
                {
                    vendedores = ExceptionHelper((int)result.StatusCode + " - " + result.ReasonPhrase + " - " + ex.Message, "Vendedor");
                }
                catch (Exception ge) { 
                    vendedores = ExceptionHelper((int)result.StatusCode + " - " + result.ReasonPhrase + " - " + ge.Message, "Vendedor");
                }
            }

            return vendedores;
        }

        private List<NumericValueSelectListItem> ExceptionHelper(string message, string entityName)
        {
            List<NumericValueSelectListItem> lst = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = "Seleccione "+entityName,
                        Value = 0
                     }
                    };
            ModelState.AddModelError(string.Empty, "Error obteniendo "+entityName+"." + Environment.NewLine + message + Environment.NewLine + " Contáctese con el administrador.");
            return lst;
        }

        private IEnumerable<NumericValueSelectListItem> GetZonasCombo(string urlApi, Empresa empresa)
        {
            List<NumericValueSelectListItem> zonas = new List<NumericValueSelectListItem>();
            var URL = urlApi + "GetAllZonas";
            if (empresa.WithoutApi)
            {
                URL = urlApi + "zonas/-/0/" + empresa.Id;
            }
            using (var client = new HttpClient())
            {
                //La uri debe venir del config
                //client.BaseAddress = new Uri(urlApi);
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
                        //Podría darse mayor detalle del error..

                        zonas = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Zona",
                        Value = 0
                    }
                };

                        //ModelState.AddModelError(string.Empty, "Error obteniendo Zonas. Contáctese con el administrador.");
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

            return zonas;
        }
        private IEnumerable<NumericValueSelectListItem> GetListasCombo(string urlApi, Empresa empresa)
        {
            List<NumericValueSelectListItem> depositos = new List<NumericValueSelectListItem>();
            var URL = urlApi + "GetAllListas/-1/1/0/0";
            if (empresa.WithoutApi)
            {
                URL = urlApi + "listas/-1/1/0/0/" + empresa.Id;
            }
            using (var client = new HttpClient())
            {
                //La uri debe venir del config
                //client.BaseAddress = new Uri(urlApi);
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
                        var lstDepositos = UtilUI.Deserialize<List<ListaModel>>(responseJson, true);

                        //var readTask = result.Content.ReadAsAsync<List<DepositoModel>>();
                        //readTask.Wait();
                        //var lstDepositos = readTask.Result;

                        depositos = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Lista por defecto",
                        Value = 0
                    }
                    };

                        lstDepositos.ForEach(x =>
                        {
                            if (!depositos.Exists(d => d.Text == x.Nombre && d.Value == Convert.ToInt32(x.Codigo)))
                            {
                                depositos.Add(new NumericValueSelectListItem
                                {
                                    Text = x.Nombre,
                                    Value = Convert.ToInt32(x.Codigo)
                                });
                            }
                        });
                    }
                    else //web api sent error response 
                    {
                        //Podría darse mayor detalle del error..

                        depositos = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Lista por defecto",
                        Value = 0
                    }
                };

                        ModelState.AddModelError(string.Empty, "Error obteniendo Lista por defecto. Contáctese con el administrador.");
                    }

                }
                catch (SocketException se)
                {
                    depositos = ExceptionHelper(se.Message, "Lista por defecto");
                }
                catch (WebException ex)
                {
                    depositos = ExceptionHelper(ex.Message, "Lista por defecto");
                }
                catch (Exception ge)
                {
                    depositos = ExceptionHelper(ge.Message, "Lista por defecto");
                }
            }

            return depositos;
        }
        [HttpPost]
        public ActionResult ResendDelivery(int codven)
        {
            if (codven > 0)
            {
                var user = (UsuarioModel)Session["CurrentUser"];
                string URL = user.UrlApi + "ResendDelivery";

                using (var client = new HttpClient())
                {


                    client.Timeout = TimeSpan.FromMinutes(10);
                    var request = new GenericRequest 
                    { 
                        Detalle = new List<string> 
                        { 
                            codven.ToString() 
                        } 
                    };

                    JsonSerializerSettings set = new JsonSerializerSettings();
                    set.NullValueHandling = NullValueHandling.Ignore;
                    //set.DefaultValueHandling = DefaultValueHandling.Ignore;
                    set.DateFormatHandling = DateFormatHandling.MicrosoftDateFormat;


                    var jsonRequest = JsonConvert.SerializeObject(request, set);
                    var stringContent = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                    var postTask = client.PostAsync(URL, stringContent);
                    postTask.Wait();

                    var result = postTask.Result;
                    if (!result.IsSuccessStatusCode)
                    {
                        ModelState.AddModelError("", "No se puede renviar la entrega. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
                    }


                }

            }

            return Json(new { success = codven });
        }


    }
}