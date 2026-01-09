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
using Utils;

namespace Softhouse.SigaMobile.Management.Controllers
{
    [SessionTimeout]
    public class RecurrenciaTareaController : Controller
    {
        public ActionResult Edit(int? id)
        {
            RecurrenciaTareaxUsuarioModel model;
            if (!id.HasValue || id.Value == 0)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            using (var client = new HttpClient())
            {
                //La uri debe venir del config
                client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                var responseTask = client.GetAsync("tarea/recurrencia/" + id.Value);
                responseTask.Wait();
                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<RecurrenciaTareaxUsuarioModel>();
                    readTask.Wait();
                    model = readTask.Result;

                }
                else
                {
                    model = new RecurrenciaTareaxUsuarioModel();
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
        public ActionResult Edit(RecurrenciaTareaxUsuarioModel recurrencia)
        {
            try
            {
                if (ModelState.IsValid)
                {

                    if (recurrencia.IdTarea > 0)
                    {
                        using (var client = new HttpClient())
                        {
                            //La uri debe venir del config
                            client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                            var postTask = client.PutAsJsonAsync("tarea/recurrencia", recurrencia);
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
                        ModelState.AddModelError("IdUsuario", "No se ha especificado la tarea");
                    }
                }
            }
            catch
            {
                ModelState.AddModelError("", "No se pueden guardar los cambios. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
            }

            return View(recurrencia);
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
                    var deleteTask = client.DeleteAsync("tarea/recurrencia/del/" + id.Value.ToString());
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

     }
}