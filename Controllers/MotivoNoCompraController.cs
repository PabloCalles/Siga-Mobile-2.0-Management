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
    public class MotivoNoCompraController : Controller
    {

        public bool WithoutApi { get; set; }
        public int IdEmpresa { get; set; }
        public ActionResult Index(string sortOrder, string currentFilter, string searchString, int? page, string empresa = "0")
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
                    empresa = user.IdEmpresa.ToString();
                }
            }


            List<MotivoNoCompraModel> MotivoNoCompras = null;

            using (var client = new HttpClient())
            {
                //La uri debe venir del config
                client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));

                var responseTask = client.GetAsync("MotivoNoCompras/" + sortOrder + "/" + searchString + "/" + empresa);
                responseTask.Wait();

                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<List<MotivoNoCompraModel>>();
                    readTask.Wait();
                    MotivoNoCompras = readTask.Result;
                    MotivoNoCompras = MotivoNoCompras.OrderBy(x => x.NombreEmpresa).OrderBy(x => x.IdMotivo).ToList();
                }
                else //web api sent error response 
                {
                    //Podría darse mayor detalle del error..

                    MotivoNoCompras = new List<MotivoNoCompraModel>();

                    ModelState.AddModelError(string.Empty, "Error obteniendo MotivoNoCompras. Contáctese con el administrador.");
                }
            }

            IPagedList<MotivoNoCompraModel> model = MapEntityToModel(MotivoNoCompras, page);

            return View(model);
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
        private IPagedList<MotivoNoCompraModel> MapEntityToModel(List<MotivoNoCompraModel> result, int? page)
        {
            int pageSize = ViewBag.PageSize;
            int pageNumber = (page ?? 1);
            return result.ToPagedList(pageNumber, pageSize);
        }
        public ActionResult Create()
        {
            GetEmpresas();
            MotivoNoCompraModel model = new MotivoNoCompraModel();
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MotivoNoCompraModel MotivoNoCompra)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    GetEmpresas();

                    using (var client = new HttpClient())
                    {
                        //La uri debe venir del config
                        client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));

                        var postTask = client.PostAsJsonAsync<MotivoNoCompraModel>("MotivoNoCompra", MotivoNoCompra);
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
            return View(MotivoNoCompra);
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
                    var deleteTask = client.DeleteAsync("MotivoNoCompra/del/" + id.Value.ToString());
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
            MotivoNoCompraModel model;
            if (!id.HasValue || id.Value == 0)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            GetEmpresas();

            using (var client = new HttpClient())
            {
                //La uri debe venir del config
                client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                var responseTask = client.GetAsync("MotivoNoCompra/" + id.Value);
                responseTask.Wait();
                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<MotivoNoCompraModel>();
                    readTask.Wait();
                    model = readTask.Result;

                }
                else
                {
                    model = new MotivoNoCompraModel();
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
        public ActionResult Edit(MotivoNoCompraModel MotivoNoCompra)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    GetEmpresas();
                    using (var client = new HttpClient())
                    {
                        //La uri debe venir del config
                        client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                        var postTask = client.PutAsJsonAsync<MotivoNoCompraModel>("MotivoNoCompra", MotivoNoCompra);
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

            return View(MotivoNoCompra);
        }
    }
}