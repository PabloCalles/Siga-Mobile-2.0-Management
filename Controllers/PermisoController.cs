using PagedList;
using Softhouse.SigaMobile.Entities;
using Softhouse.SigaMobile.Management.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Mvc;
using Utils;

namespace Softhouse.SigaMobile.Management.Controllers
{
    [SessionTimeout]
    public class PermisoController : Controller
    {

        public ActionResult Index(string sortOrder, string currentFilter, string searchString, int? page)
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


            List<PermisoModel> permisos = null;

            using (var client = new HttpClient())
            {
                //La uri debe venir del config
                client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));

                var responseTask = client.GetAsync("permisos/" + sortOrder + "/" + searchString);
                responseTask.Wait();

                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<List<PermisoModel>>();
                    readTask.Wait();
                    permisos = readTask.Result;
                }
                else //web api sent error response 
                {
                    //Podría darse mayor detalle del error..

                    permisos = new List<PermisoModel>();

                    ModelState.AddModelError(string.Empty, "Error obteniendo Permisos. Contáctese con el administrador.");
                }
            }

            IPagedList<PermisoModel> model = MapEntityToModel(permisos, page);

            return View(model);
        }
        private IPagedList<PermisoModel> MapEntityToModel(List<PermisoModel> result, int? page)
        {
            int pageSize = ViewBag.PageSize;
            int pageNumber = (page ?? 1);
            return result.ToPagedList(pageNumber, pageSize);
        }
        public ActionResult Create()
        {
            PermisoModel model = new PermisoModel();
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PermisoModel permiso)
        {
            try
            {
                if (ModelState.IsValid)
                {

                    using (var client = new HttpClient())
                    {
                        //La uri debe venir del config
                        client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));

                        var postTask = client.PostAsJsonAsync<PermisoModel>("permiso", permiso);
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
            return View(permiso);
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
                    var deleteTask = client.DeleteAsync("permiso/del/" + id.Value.ToString());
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
            PermisoModel model;
            if (!id.HasValue || id.Value == 0)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            using (var client = new HttpClient())
            {
                //La uri debe venir del config
                client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                var responseTask = client.GetAsync("permiso/" + id.Value);
                responseTask.Wait();
                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<PermisoModel>();
                    readTask.Wait();
                    model = readTask.Result;

                }
                else
                {
                    model = new PermisoModel();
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
        public ActionResult Edit(PermisoModel permiso)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    using (var client = new HttpClient())
                    {
                        //La uri debe venir del config
                        client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                        var postTask = client.PutAsJsonAsync<PermisoModel>("permiso", permiso);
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

            return View(permiso);
        }
    }
}