using PagedList;
using Softhouse.SigaMobile.BusinessComponent;
using Softhouse.SigaMobile.Entities;
using Softhouse.SigaMobile.Management.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Mvc;
using System.Windows.Documents;
using Utils;

namespace Softhouse.SigaMobile.Management.Controllers
{
    [SessionTimeout]
    public class TareaController : Controller
    {

        public ActionResult Index(string sortOrder, string currentFilter, string searchString, int? page, string IdSucursal = "0", string IdEmpresa = "0", string IdUsuario="0", string estado = "0")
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

                //GetEmpresasSucursal();
                GetEstados();
                if (Session["_user"] != null)
                {
                    var user = (UsuarioModel)Session["_user"];
                    if (!user.IsBackdoor)
                    {
                        IdEmpresa = user.IdEmpresa.ToString();
                        if (user.IdSucursal > 0)
                        {
                            IdSucursal = user.IdSucursal.ToString();
                        }
                    }
                }

                List<TareaxUsuarioModel> Tareas = null;

                using (var client = new HttpClient())
                {
                    //La uri debe venir del config
                    client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));

                    var responseTask = client.GetAsync("tareas/search/" + sortOrder + "/" + searchString + "/" + IdEmpresa + "/" + IdSucursal + "/" + IdUsuario + "/" + estado);
                    responseTask.Wait();

                    var result = responseTask.Result;
                    if (result.IsSuccessStatusCode)
                    {
                        var readTask = result.Content.ReadAsAsync<List<TareaxUsuarioModel>>();
                        readTask.Wait();
                        Tareas = readTask.Result;
                    }
                    else //web api sent error response 
                    {
                        //Podría darse mayor detalle del error..

                        Tareas = new List<TareaxUsuarioModel>();

                        ModelState.AddModelError(string.Empty, "Error obteniendo Tareas a Alcanzar. Contáctese con el administrador.");
                    }
                }

                IPagedList<TareaxUsuarioModel> model = MapEntityToModel(Tareas, page);
                CustomPagedList<TareaxUsuarioModel> pag = new CustomPagedList<TareaxUsuarioModel>();
                pag.Page = model;
                pag.IdEmpresa = Convert.ToInt32(IdEmpresa);
                pag.IdSucursal = Convert.ToInt32(IdSucursal);
                pag.IdUsuario = Convert.ToInt32(IdUsuario);
                ViewBag.Estado = Convert.ToInt32(estado);
                SetAllCombos(pag.IdSucursal, pag.IdEmpresa);

                return View(pag);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return RedirectToRoute("Index", "Logueo");
            }
        }


        private IPagedList<TareaxUsuarioModel> MapEntityToModel(List<TareaxUsuarioModel> result, int? page)
        {
            int pageSize = ViewBag.PageSize;
            int pageNumber = (page ?? 1);
            return result.ToPagedList(pageNumber, pageSize);
        }
        // GET: Usuario/Create
        public ActionResult Create()
        {
            GetEmpresasSucursal();
            GetEstados();
            TareaxUsuarioModel model = new TareaxUsuarioModel();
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
                    if (user.IdSucursal == 0)
                    {
                        ViewBag.Sucursales = (IEnumerable<NumericValueSelectListItem>)GetSucursalesCombo(user.IdEmpresa, false);
                        ViewBag.Usuarios = (IEnumerable<NumericValueSelectListItem>)GetUsuariosCombo(user.IdEmpresa, 0, false);
                    }
                    else
                    {
                        ViewBag.Sucursales = (IEnumerable<NumericValueSelectListItem>)GetSucursalesCombo(user.IdEmpresa, false)
                        .Where(x => x.Value == user.IdSucursal)
                        .ToList();
                        ViewBag.Usuarios = (IEnumerable<NumericValueSelectListItem>)GetUsuariosCombo(0, user.IdSucursal, false);
                    }
                }
                else
                {
                    ViewBag.Empresas = (IEnumerable<NumericValueSelectListItem>)GetEmpresasCombo();
                    ViewBag.Sucursales = new List<NumericValueSelectListItem> {
                        new NumericValueSelectListItem { 
                            Text= "Seleccione Sucursal",
                        Value = 0} };
                    ViewBag.Usuarios = new List<NumericValueSelectListItem>();
                }
            }
            else
            {
                ViewBag.Empresas = (IEnumerable<NumericValueSelectListItem>)GetEmpresasCombo();
                ViewBag.Sucursales = new List<NumericValueSelectListItem> {
                        new NumericValueSelectListItem {
                            Text= "Seleccione Sucursal",
                        Value = 0} };
                ViewBag.Usuarios = new List<NumericValueSelectListItem> {
                        new NumericValueSelectListItem {
                            Text= "Seleccione Usuario",
                        Value = 0} };
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(TareaxUsuarioModel Tarea)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    GetEmpresasSucursal();
                    GetEstados();
                    var user = (UsuarioModel)Session["_user"];
                    if (Tarea.IdUsuario > 0)
                    {
                        if (!user.IsBackdoor)
                        {
                            Tarea.IdEmpresa = user.IdEmpresa;
                            Tarea.IdSucursal = user.IdSucursal;
                        }
                        using (var client = new HttpClient())
                        {
                            client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                            var postTask = client.PostAsJsonAsync("Tarea", Tarea);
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
                    else
                    {
                        ModelState.AddModelError("IdUsuario", "Por favor, ingresa el usuario para la Tarea");
                    }
                }
            }
            catch
            {
                ModelState.AddModelError("", "No se pueden guardar los cambios. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
            }
            return View(Tarea);
        }
        public ActionResult Edit(int? id)
        {
           
            TareaxUsuarioModel model;
            if (!id.HasValue || id.Value == 0)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            using (var client = new HttpClient())
            {
                //La uri debe venir del config
                client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                var responseTask = client.GetAsync("Tarea/" + id.Value);
                responseTask.Wait();
                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<TareaxUsuarioModel>();
                    readTask.Wait();
                    model = readTask.Result;

                }
                else
                {
                    model = new TareaxUsuarioModel();
                    return HttpNotFound();
                }


            }

            if (model == null)
            {
                return HttpNotFound();
            }
            SetAllCombos(model.IdSucursal, model.IdEmpresa);
            Session["Recurrencias" + id.Value] = model.Recurrencias;
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(TareaxUsuarioModel Tarea)
        {
            try
            {
                if (ModelState.IsValid)
                {

                    if (Tarea.IdUsuario > 0)
                    {
                        using (var client = new HttpClient())
                        {
                            //La uri debe venir del config
                            if (Session["Recurrencias" + Tarea.Id] != null)
                            {
                                Tarea.Recurrencias = (List<RecurrenciaTareaxUsuarioModel>)Session["Recurrencias" + Tarea.Id];
                            }

                            client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                            var postTask = client.PutAsJsonAsync("Tarea", Tarea);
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
                    else
                    {
                        ModelState.AddModelError("IdUsuario", "Por favor, ingresa el usuario para la Tarea");
                    }
                }
            }
            catch
            {
                ModelState.AddModelError("", "No se pueden guardar los cambios. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
            }

            return View(Tarea);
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
                    var deleteTask = client.DeleteAsync("Tarea/del/" + id.Value.ToString());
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
            SetSucursalUsuario(idEmpresa);

            var data = new List<List<NumericValueSelectListItem>>();
            data.Add((List<NumericValueSelectListItem>)ViewBag.Sucursales);
            data.Add((List<NumericValueSelectListItem>)ViewBag.Usuarios);
            //var data = (List<NumericValueSelectListItem>)ViewBag.Sucursales;
            return Json(data, JsonRequestBehavior.AllowGet);


        }

        private void SetSucursalUsuario(int idEmpresa)
        {
            var user = (UsuarioModel)Session["_user"];
            ViewBag.Empresas = (IEnumerable<NumericValueSelectListItem>)GetEmpresasCombo();
            if (idEmpresa > 0)
            {
                ViewBag.Sucursales = (IEnumerable<NumericValueSelectListItem>)GetSucursalesCombo(idEmpresa, user.IsBackdoor);
                ViewBag.Usuarios = (IEnumerable<NumericValueSelectListItem>)GetUsuariosCombo(idEmpresa, 0, user.IsBackdoor);
            }
            else
            {
                ViewBag.Sucursales = new List<NumericValueSelectListItem> {
                        new NumericValueSelectListItem {
                            Text= "Seleccione Sucursal",
                        Value = 0} };
                ViewBag.Usuarios = new List<NumericValueSelectListItem> {
                        new NumericValueSelectListItem {
                            Text= "Seleccione Usuario",
                        Value = 0} };
            }
        }

        [HttpGet]
        public ActionResult SetUsuario(int idSucursal, int idEmpresa)
        {
            SetAllCombos(idSucursal, idEmpresa);

            var data = (List<NumericValueSelectListItem>)ViewBag.Usuarios;
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        private void SetAllCombos(int idSucursal, int idEmpresa)
        {
            var user = (UsuarioModel)Session["_user"];
            if (!user.IsBackdoor)
            {
                ViewBag.Empresas = (IEnumerable<NumericValueSelectListItem>)GetEmpresasCombo()
                    .Where(x => x.Value == user.IdEmpresa)
                    .ToList();
                if (user.IdSucursal == 0)
                {
                    ViewBag.Sucursales = (IEnumerable<NumericValueSelectListItem>)GetSucursalesCombo(user.IdEmpresa, false);
                    if (idSucursal > 0)
                        ViewBag.Usuarios = (IEnumerable<NumericValueSelectListItem>)GetUsuariosCombo(0, idSucursal, false);
                    else
                        ViewBag.Usuarios = (IEnumerable<NumericValueSelectListItem>)GetUsuariosCombo(user.IdEmpresa, 0, false);
                }
                else
                {
                    ViewBag.Sucursales = (IEnumerable<NumericValueSelectListItem>)GetSucursalesCombo(user.IdEmpresa, false)
                        .Where(x => x.Value == user.IdSucursal)
                        .ToList();
                    ViewBag.Usuarios = (IEnumerable<NumericValueSelectListItem>)GetUsuariosCombo(0, user.IdSucursal, false);

                }
            }
            else
            {
                ViewBag.Empresas = (IEnumerable<NumericValueSelectListItem>)GetEmpresasCombo();
                if (idEmpresa > 0)
                    ViewBag.Sucursales = (IEnumerable<NumericValueSelectListItem>)GetSucursalesCombo(idEmpresa, true);
                else
                {
                    ViewBag.Sucursales = new List<NumericValueSelectListItem> {
                        new NumericValueSelectListItem {
                            Text= "Seleccione Sucursal",
                        Value = 0} };
                }

                if (idSucursal > 0)
                    ViewBag.Usuarios = (IEnumerable<NumericValueSelectListItem>)GetUsuariosCombo(0, idSucursal, true);
                else if (idEmpresa > 0)
                    ViewBag.Usuarios = (IEnumerable<NumericValueSelectListItem>)GetUsuariosCombo(idEmpresa, 0, false);
                else
                {
                    ViewBag.Usuarios = new List<NumericValueSelectListItem> {
                        new NumericValueSelectListItem {
                            Text= "Seleccione Usuario",
                        Value = 0} };
                }
            }
        }

        private IEnumerable<NumericValueSelectListItem> GetUsuariosCombo(int idEmpresa, int idSucursal, bool isBackdoor)
        {
            List<NumericValueSelectListItem> usuarios;
            using (var client = new HttpClient())
            {
                //La uri debe venir del config
                client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));

                var responseTask = client.GetAsync("usuarios/" + idEmpresa + "/" + idSucursal + "/combo/" + (isBackdoor ? 0 : (int)Enums.EstadoEntidad.Aceptado));
                responseTask.Wait();

                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<List<NumericValueSelectListItem>>();
                    readTask.Wait();
                    usuarios = readTask.Result;
                }
                else //web api sent error response 
                {
                    //Podría darse mayor detalle del error..

                    usuarios = new List<NumericValueSelectListItem>();

                    ModelState.AddModelError(string.Empty, "Error obteniendo Usuarios. Contáctese con el administrador.");
                }
            }

            return usuarios;
        }
        private void GetEstados()
        {
            var listcli = UtilBC.GetEnumeracion(typeof(Enums.EstadoTareaUsuario), false).ToList();
            listcli = listcli.Concat(new[]
            {
                    new NumericValueSelectListItem(){
                    Text = "Seleccione Estado",
                    Value = 0
                    }
            }).ToList();

            ViewBag.Estados = listcli.OrderBy(x => x.Value).ToList();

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

        [HttpGet]
        public EmptyResult SetEstadoRecurrencia(int id, string estado, string observaciones)
        {
            try
            {
                if (ModelState.IsValid)
                {

                    if (id > 0)
                    {
                        Enums.EstadoTareaUsuario state;
                        var recurrencia = new RecurrenciaTareaxUsuarioModel();
                        if (!string.IsNullOrEmpty(estado) && estado != "0")
                        {
                            state = (Enums.EstadoTareaUsuario)Convert.ToInt32(estado);
                        }
                        else {
                            ModelState.AddModelError("Estado", "Debe seleccionar estado. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
                            return new EmptyResult();
                        }
                        using (var client = new HttpClient())
                        {
                            client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                            var responseTask = client.GetAsync("tarea/recurrencia/" + id);
                            responseTask.Wait();
                            var result = responseTask.Result;
                            if (result.IsSuccessStatusCode)
                            {
                                var readTask = result.Content.ReadAsAsync<RecurrenciaTareaxUsuarioModel>();
                                readTask.Wait();
                                recurrencia = readTask.Result;

                            }
                            else
                            {
                                ModelState.AddModelError("", "No se pudo obtener la recurrencia. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
                                return new EmptyResult(); 
                            }

                            recurrencia.Estado = state;
                            recurrencia.ObservacionUsuario = observaciones;

                            var postTask = client.PutAsJsonAsync("tarea/recurrencias/", recurrencia);
                            postTask.Wait();

                            result = postTask.Result;
                            if (!result.IsSuccessStatusCode)
                            {
                                ModelState.AddModelError("", "No se pueden guardar los cambios. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
                            }
                            else {
                                //Creamos la Recurrencia para el dia Siguiente
                                if (recurrencia.Estado != Enums.EstadoTareaUsuario.Pendiente)
                                {
                                    recurrencia.Id = 0;
                                    recurrencia.Estado = Enums.EstadoTareaUsuario.Pendiente;
                                    recurrencia.Fecha = recurrencia.Fecha.Value.AddDays(1);
                                    recurrencia.ObservacionUsuario = string.Empty;
                                    
                                    postTask = client.PostAsJsonAsync("tarea/recurrencias/", recurrencia);
                                    postTask.Wait();

                                    result = postTask.Result;
                                    if (!result.IsSuccessStatusCode)
                                    {
                                        ModelState.AddModelError("", "No se pueden guardar los cambios. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
                                    }

                                }

                                var idTarea = recurrencia.IdTarea;

                                responseTask = client.GetAsync("tarea/" + idTarea);
                                responseTask.Wait();
                                result = responseTask.Result;
                                if (result.IsSuccessStatusCode)
                                {
                                    var readTask = result.Content.ReadAsAsync<TareaxUsuarioModel>();
                                    readTask.Wait();
                                    Session["Recurrencias" + idTarea] = readTask.Result.Recurrencias;

                                }
                            }
                        }
                    }
                    else
                    {
                        ModelState.AddModelError("Tarea", "no se ha podido validar la Tarea");
                    }
                }
            }
            catch
            {
                ModelState.AddModelError("", "No se pueden guardar los cambios. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
            }
            return new EmptyResult();
        }
    }
}