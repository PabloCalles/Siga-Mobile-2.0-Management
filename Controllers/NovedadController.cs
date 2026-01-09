using PagedList;
using Softhouse.SigaMobile.Entities;
using Softhouse.SigaMobile.Management.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Mvc;
using Utils;

namespace Softhouse.SigaMobile.Management.Controllers
{
    [SessionTimeout]
    public class NovedadController : Controller
    {
        static string UrlImage = ConfigurationManager.AppSettings["UrlImage"];
        static string SaveImage = ConfigurationManager.AppSettings["SaveImage"];

        public ActionResult Index(string sortOrder, string currentFilter, string searchString, int? page, DateTime? vigenciaDesde = null, DateTime? vigenciaHasta = null)
        {
            ViewBag.CurrentSort = sortOrder;
            ViewBag.PageSize = 10;
            

            if (Session["_user"] == null)
                return RedirectToRoute("Index", "Logueo");

            if (string.IsNullOrEmpty(currentFilter))
                currentFilter = "all";
            if (string.IsNullOrEmpty(sortOrder))
                sortOrder = "all";

            if (!string.IsNullOrEmpty(searchString))
            {
                page = 1;
            }
            else
            {
                searchString = currentFilter;
            }

            ViewBag.CurrentFilter = searchString;


            List<NovedadModel> novedades = null;

            using (var client = new HttpClient())
            {
                //La uri debe venir del config
                client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                var idUsuario = 0;
                var idEmpresa = 0;
                if (Session["_user"] != null)
                {
                    var user = (UsuarioModel)Session["_user"];
                    idUsuario = user.Id;
                    if (!user.IsBackdoor)
                    {
                        idEmpresa = user.IdEmpresa;
                    }
                }

                var desde = "all";
                if (vigenciaDesde.HasValue)
                    desde = vigenciaDesde.Value.ToString("yyyMMdd");

                var hasta = "all";
                if (vigenciaHasta.HasValue)
                    hasta = vigenciaHasta.Value.ToString("yyyMMdd");

                GetEmpresasSucursal();

                var responseTask = client.GetAsync("novedades/" + sortOrder + "/" + searchString + "/" + idEmpresa
                    + "/" + idUsuario + "/" + desde + "/" + hasta);

                responseTask.Wait();

                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<List<NovedadModel>>();
                    readTask.Wait();
                    novedades = readTask.Result;
                }
                else //web api sent error response 
                {
                    //Podría darse mayor detalle del error..

                    novedades = new List<NovedadModel>();

                    ModelState.AddModelError(string.Empty, "Error obteniendo Novedades. Contáctese con el administrador.");
                }
            }
            if (novedades.Count == 0)
            {
                novedades.Add(new NovedadModel());
            }
            IPagedList<NovedadModel> model = MapEntityToModel(novedades, page);

            return View(model);
        }
        [HttpGet]
        public ActionResult SetSucursal(int idEmpresa)
        {
            if (Session["_user"] != null)
            {
                var user = (UsuarioModel)Session["_user"];
                if (user.IsBackdoor)
                {
                    ViewBag.Empresas = (IEnumerable<NumericValueSelectListItem>)GetEmpresasCombo();
                    ViewBag.Sucursales = (IEnumerable<NumericValueSelectListItem>)GetSucursalesCombo(idEmpresa, false);
                    ViewBag.Usuarios = (IEnumerable<NumericValueSelectListItem>)GetUsuariosCombo(idEmpresa, 0, false);
                }
            }
            var data = new List<List<NumericValueSelectListItem>>();
            data.Add((List<NumericValueSelectListItem>)ViewBag.Sucursales);
            data.Add((List<NumericValueSelectListItem>)ViewBag.Usuarios);
            //var data = (List<NumericValueSelectListItem>)ViewBag.Sucursales;
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        private void GetEmpresasSucursal(int idEmpresa = 0)
        {
            if (idEmpresa <= 0)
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
                        ViewBag.Usuarios = (IEnumerable<NumericValueSelectListItem>)GetUsuariosCombo(user.IdEmpresa, 0, false);
                    }
                    else
                    {
                        ViewBag.Empresas = (IEnumerable<NumericValueSelectListItem>)GetEmpresasCombo();
                        ViewBag.Sucursales = new List<NumericValueSelectListItem>{new NumericValueSelectListItem()
                    {
                        Text = "Seleccione Sucursal",
                        Value = 0
                    }};
                        ViewBag.Usuarios = new List<NumericValueSelectListItem>{new NumericValueSelectListItem()
                    {
                        Text = "Seleccione Usuario",
                        Value = 0
                    }};
                    }
                }
                else
                {
                    ViewBag.Empresas = (IEnumerable<NumericValueSelectListItem>)GetEmpresasCombo();
                    ViewBag.Sucursales = new List<NumericValueSelectListItem>{new NumericValueSelectListItem()
                    {
                        Text = "Seleccione Sucursal",
                        Value = 0
                    }};
                    ViewBag.Usuarios = new List<NumericValueSelectListItem>{new NumericValueSelectListItem()
                    {
                        Text = "Seleccione Usuario",
                        Value = 0
                    }};
                }
            }
            else 
            {
                if (Session["_user"] != null)
                {
                    var user = (UsuarioModel)Session["_user"];
                    if (user.IsBackdoor)
                    {
                        ViewBag.Empresas = (IEnumerable<NumericValueSelectListItem>)GetEmpresasCombo();
                        ViewBag.Sucursales = (IEnumerable<NumericValueSelectListItem>)GetSucursalesCombo(idEmpresa, false);
                        ViewBag.Usuarios = (IEnumerable<NumericValueSelectListItem>)GetUsuariosCombo(idEmpresa, 0, false);
                    }
                }
            }
        }

        private IPagedList<NovedadModel> MapEntityToModel(List<NovedadModel> result, int? page)
        {
            int pageSize = ViewBag.PageSize;
            int pageNumber = (page ?? 1);
            return result.ToPagedList(pageNumber, pageSize);
        }
        public ActionResult Create()
        {
            GetEmpresasSucursal();
            NovedadModel model = new NovedadModel();
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(NovedadModel novedad)
        {
            GetEmpresasSucursal();
            try
            {
                if (ModelState.IsValid)
                {

                    if (novedad.ImageFile != null && novedad.ImageFile.ContentLength > 0)
                    {
                        string FileName = Path.GetFileNameWithoutExtension(novedad.ImageFile.FileName).Replace(UrlImage, "")
                            .Replace(" ", "_");

                        string FileExtension = Path.GetExtension(novedad.ImageFile.FileName);
                        FileName = DateTime.Now.ToString("yyyyMMdd") + "_" + FileName.Trim() + FileExtension;

                        novedad.Imagen = FileName.Replace(UrlImage, "").Replace(" ", "_");
                        novedad.ImageFile.SaveAs(SaveImage + FileName);
                        novedad.ImageFile = null;

                    }
                    novedad.Detalle = novedad.Detalle.Replace(Environment.NewLine, "|");
                    if (novedad.IdEmpresa == 0) {
                        if (Session["_user"] != null)
                        {
                            var user = (UsuarioModel)Session["_user"];
                            if (!user.IsBackdoor)
                            {
                                novedad.IdEmpresa = user.IdEmpresa;
                            }
                        }
                    }


                    using (var client = new HttpClient())
                    {
                        //La uri debe venir del config
                        client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));


                        var postTask = client.PostAsJsonAsync<NovedadModel>("novedad", novedad);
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
            catch(Exception ex)
            {
                ModelState.AddModelError("", "No se pueden guardar los cambios. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
            }
            return View(novedad);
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
                    var deleteTask = client.DeleteAsync("novedad/del/" + id.Value.ToString());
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
        public ActionResult Edit(int? id)
        {
            GetEmpresasSucursal();
            NovedadModel model;
            if (!id.HasValue || id.Value == 0)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            using (var client = new HttpClient())
            {
                //La uri debe venir del config
                client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                var responseTask = client.GetAsync("novedad/" + id.Value);
                responseTask.Wait();
                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<NovedadModel>();
                    readTask.Wait();
                    model = readTask.Result;
                    //model.Detalle = model.Detalle.Replace("|", Environment.NewLine);
                    GetEmpresasSucursal(model.IdEmpresa);

                }
                else
                {
                    model = new NovedadModel();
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
        public ActionResult Edit(NovedadModel novedad)
        {
            try
            {
                if (ModelState.IsValid)
                {

                    if (novedad.ImageFile != null && novedad.ImageFile.ContentLength > 0)
                    {
                        string FileName = Path.GetFileNameWithoutExtension(novedad.ImageFile.FileName).Replace(UrlImage, "")
                            .Replace(" ", "_");
                        string FileExtension = Path.GetExtension(novedad.ImageFile.FileName);
                        FileName = DateTime.Now.ToString("yyyyMMdd") + "_" + FileName.Trim() + FileExtension;

                        var oldImage = novedad.Imagen.Replace(UrlImage, "").Replace(" ", "_");
                        novedad.Imagen = FileName.Replace(UrlImage, "").Replace(" ", "_");
                        novedad.ImageFile.SaveAs(SaveImage + FileName);
                        novedad.ImageFile = null;


                        try
                        {
                            if (!oldImage.ToUpper().Trim().Equals(novedad.Imagen.ToUpper().Trim()))
                                {
                                    System.IO.File.Delete(SaveImage + oldImage);
                                }

                            }
                            catch
                            {
                            }
                        }

                    using (var client = new HttpClient())
                    {
                        //La uri debe venir del config
                        client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                        novedad.Detalle = novedad.Detalle.Replace(Environment.NewLine, "|");

                        var postTask = client.PutAsJsonAsync<NovedadModel>("novedad", novedad);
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
            catch
            {
                ModelState.AddModelError("", "No se pueden guardar los cambios. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
            }

            return View(novedad);
        }


        private IEnumerable<NumericValueSelectListItem> GetSucursalesCombo(int idEmpresa, bool isBackdoor)
        {
            List<NumericValueSelectListItem> sucursales;
            using (var client = new HttpClient())
            {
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
        private IEnumerable<NumericValueSelectListItem> GetUsuariosCombo(int idEmpresa, int idSucursal, bool isBackdoor)
        {
            List<NumericValueSelectListItem> usuarios;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));

                var responseTask = client.GetAsync("usuarios/" + idEmpresa + "/" + idSucursal + "/combo/" + (isBackdoor ? 0 : (int)Enums.EstadoUsuario.Aceptado));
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
    }
}