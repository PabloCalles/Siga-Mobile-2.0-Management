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
    public class SucursalController : Controller
    {

        public ActionResult Index()
        {
            ViewBag.Title = "Sucursal";

            return View();
        }
        public ActionResult NuevaSucursal(string nombreSucursal, string codigoInterno = "0")
        {
            int idEmpresa = (int)Session["idEmpresa"];
            if (idEmpresa <= 0 || string.IsNullOrEmpty(nombreSucursal) || codigoInterno == "0")
            {
                ModelState.AddModelError("", "No se pueden guardar los cambios. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
                return new HttpNotFoundResult();
            }
            var sucursales = (List<SucursalModel>)Session["Sucursales"];
            int.TryParse(codigoInterno, out int codsuc);
            if (!sucursales.Exists(x => x.CodigoInterno == codsuc))
            {
                sucursales.Add(new SucursalModel
                {
                    IdEmpresa = idEmpresa,
                    Nombre = nombreSucursal,
                    CodigoInterno = codsuc,
                    Estado = Enums.EstadoEntidad.Aceptado,
                    IsEnabled = true

                }); ;
                Session["Sucursales"] = sucursales;
            }
            else
            {
                ModelState.AddModelError("", "No se pueden guardar los cambios. El código ingresado (" + codsuc + ") ya existe.");
                return new HttpNotFoundResult("Dato duplicado");
            }

            return View(sucursales);
            //return Json(new { success = model });
        }
        [HttpPost]
        public ActionResult Create(List<SucursalModel> model)
        {
            try
            {
                string aver = (string)Session["NuevaSucursal"];
                var aver1 = (List<SucursalModel>)Session["Sucursales"];
                if (ModelState.IsValid)
                {
                }
            }
            catch
            {
                ModelState.AddModelError("", "No se pueden guardar los cambios. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
            }
            return View(model);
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
                    var deleteTask = client.DeleteAsync("Sucursal/" + id.Value.ToString());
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