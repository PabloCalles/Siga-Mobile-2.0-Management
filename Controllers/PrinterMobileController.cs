using PagedList;
using Softhouse.SigaMobile.BusinessComponent;
using Softhouse.SigaMobile.DataAccessComponents;
using Softhouse.SigaMobile.Entities;
using Softhouse.SigaMobile.Management.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web.Mvc;
using Utils;


namespace Softhouse.SigaMobile.Management.Controllers
{
    [SessionTimeout]
    public class PrinterMobileController : Controller
    {
        EmpresaBC _empresaBC = new EmpresaBC();

        // GET: PrinterMobile
        public ActionResult Index(string sortOrder, string currentFilter, string searchString, int? page, string IdEmpresa = "0")
        {
            ViewBag.CurrentSort = sortOrder;
            ViewBag.PageSize = 10;

            if (Session["_user"] == null)
                return RedirectToRoute("Index", "Logueo");


            if (string.IsNullOrEmpty(currentFilter))
                currentFilter = "all";

            if (searchString != null)
            {
                page = 1;
            }
            else
            {
                searchString = currentFilter;
            }

            ViewBag.CurrentFilter = searchString;

            if (Session["_user"] != null)
            {
                var user = (UsuarioModel)Session["_user"];
                if (!user.IsBackdoor)
                {
                    IdEmpresa = user.IdEmpresa.ToString();
                }
            }
            List<PrinterMobileModel> printersMobile = null;

            try
            {
                using (var client = new HttpClient())
                {
                    //La uri debe venir del config
                    client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                    if (string.IsNullOrEmpty(sortOrder))
                        sortOrder = "all";
                    if (string.IsNullOrEmpty(searchString))
                        searchString = "all";

                    var responseTask = client.GetAsync("printer/search/" + sortOrder + "/" + searchString + "/" + IdEmpresa);
                    responseTask.Wait();

                    var result = responseTask.Result;
                    if (result.IsSuccessStatusCode)
                    {
                        var readTask = result.Content.ReadAsAsync<List<PrinterMobileModel>>();
                        readTask.Wait();
                        printersMobile = readTask.Result.OrderBy(x=>x.PrinterMobileName).ToList();
                    }
                    else //web api sent error response 
                    {
                        //Podría darse mayor detalle del error..

                        printersMobile = new List<PrinterMobileModel>();

                        ModelState.AddModelError(string.Empty, "Error obteniendo Ipresoras de la empresas. Contáctese con el administrador.");
                    }
                }

            }
            catch 
            {
                printersMobile = new List<PrinterMobileModel>();

                ModelState.AddModelError(string.Empty, "Error obteniendo Ipresoras de la empresas. Contáctese con el administrador.");
            }
            IPagedList<PrinterMobileModel> model = MapEntityToModel(printersMobile, page);
            return PartialView("~/Views/Empresa/PrinterMobileGrid.cshtml", model);
        }
        private IPagedList<PrinterMobileModel> MapEntityToModel(List<PrinterMobileModel> result, int? page)
        {
            int pageSize = ViewBag.PageSize;
            int pageNumber = (page ?? 1);
            return result.ToPagedList(pageNumber, pageSize);
        }
        // GET: Empresa/Create
        //public ActionResult Create()
        //{
        //    PrinterMobileModel model = new PrinterMobileModel();
        //    if (Session["_user"] is UsuarioModel user)
        //    {
        //        model.IdEmpresa = user.IdEmpresa;
        //        model.NombreEmpresa = user.NombreEmpresa;
        //    }

        //    return PartialView("~/Views/Empresa/PrinterMobileCreate.cshtml", model);

        //}
        public ActionResult Create()
        {
            var model = new PrinterMobileModel();
            if (Session["_user"] is UsuarioModel user)
            {
                if (!user.IsBackdoor)
                {
                    model.IdEmpresa = user.IdEmpresa;
                    model.NombreEmpresa = user.NombreEmpresa;
                }
                else
                {
                    int idEmpresa = (int)Session["idEmpresa"];
                    var emp = _empresaBC.GetPorId(idEmpresa);
                    model.IdEmpresa = idEmpresa;
                    model.NombreEmpresa = emp.Nombre;

                }

                ViewBag.FontSizes = PrinterMobileModel.GetFontSizeOptions()
                                        .Select(f => new SelectListItem
                                        {
                                            Text = f.Nombre,
                                            Value = f.Id.ToString()
                                        }).ToList();

            }

            return PartialView("~/Views/Empresa/PrinterMobileEdit.cshtml", model);
        }


        //[Bind(Include = "Nombre, Email, FechaNaciminto, Password, ConfirmPassword, isSupervisor")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PrinterMobileModel printer, int FontSizeId)
        {
            try
            {
                var fontOption = PrinterMobileModel.GetFontSizeOptions()
                                  .FirstOrDefault(f => f.Id == FontSizeId);
                if (fontOption != null)
                {
                    printer.FontSequence = fontOption.Secuencia;
                }
                if (ModelState.IsValid)
                {
                    string baseUrl = AspNetUtils.GetSetting("URIWEBAPI");
                    //empresa.Estado = Enums.EstadoEntidad.Pendiente;
                    using (var client = new HttpClient())
                    {
                        //La uri debe venir del config
                        client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));

                        var postTask = client.PostAsJsonAsync<PrinterMobileModel>("printer", printer);
                        postTask.Wait();

                        var result = postTask.Result;
                        if (result.IsSuccessStatusCode)
                        {
                            return Json(new { success = true });
                            //return RedirectToAction("Index");
                        }
                        else
                        {
                            ModelState.AddModelError("", "No se pueden guardar los cambios. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
                            return PartialView("~/Views/Empresa/PrinterMobileEdit.cshtml", printer);

                        }


                    }

                }
            }
            catch
            {
                ModelState.AddModelError("", "No se pueden guardar los cambios. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
            }

            ViewBag.FontSizes = PrinterMobileModel.GetFontSizeOptions()
                                    .Select(f => new SelectListItem
                                    {
                                        Text = f.Nombre,
                                        Value = f.Id.ToString()
                                    }).ToList();

            return PartialView("~/Views/Empresa/PrinterMobileCreate.cshtml", printer);
        }
        public ActionResult Edit(int? id)
        {
            PrinterMobileModel model;
            if (!id.HasValue || id.Value == 0)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            using (var client = new HttpClient())
            {
                //La uri debe venir del config
                client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                var responseTask = client.GetAsync("printer/" + id.Value);
                responseTask.Wait();
                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<PrinterMobileModel>();
                    readTask.Wait();
                    model = readTask.Result;
                }
                else
                {
                    model = new PrinterMobileModel();
                    return HttpNotFound();
                }


            }

            if (model == null)
            {
                return HttpNotFound();
            }

            var fontOption = PrinterMobileModel.GetFontSizeOptions()
                               .FirstOrDefault(f => f.Secuencia == model.FontSequence);
            if (fontOption != null) model.FontSizeId = fontOption.Id;

            ViewBag.FontSizes = PrinterMobileModel.GetFontSizeOptions()
                                   .Select(f => new SelectListItem
                                   {
                                       Text = f.Nombre,
                                       Value = f.Id.ToString(),
                                       Selected = f.Id == model.FontSizeId
                                   }).ToList();


            return PartialView("~/Views/Empresa/PrinterMobileEdit.cshtml", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(PrinterMobileModel printer, int FontSizeId)
        {
            try
            {
                var fontOption = PrinterMobileModel.GetFontSizeOptions()
                                  .FirstOrDefault(f => f.Id == FontSizeId);
                if (fontOption != null)
                {
                    printer.FontSequence = fontOption.Secuencia;
                }
                if (ModelState.IsValid)
                {
                    string baseUrl = AspNetUtils.GetSetting("URIWEBAPI");


                    using (var client = new HttpClient())
                    {
                        //La uri debe venir del config
                        client.BaseAddress = new Uri(baseUrl);
                        var postTask = client.PostAsJsonAsync<PrinterMobileModel>("printer", printer);
                        postTask.Wait();

                        var result = postTask.Result;
                        if (result.IsSuccessStatusCode)
                        {
                            return Json(new { success = true });
                            //return RedirectToAction("Index");
                        }
                        else
                        {
                            ModelState.AddModelError("", "No se pueden guardar los cambios. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
                            return PartialView("~/Views/Empresa/PrinterMobileEdit.cshtml", printer);
                        }

                    }
                }
            }
            catch
            {

                ModelState.AddModelError("", "No se pueden guardar los cambios. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
            }

            ViewBag.FontSizes = PrinterMobileModel.GetFontSizeOptions()
                                   .Select(f => new SelectListItem
                                   {
                                       Text = f.Nombre,
                                       Value = f.Id.ToString(),
                                       Selected = f.Id == FontSizeId
                                   }).ToList();

            return PartialView("~/Views/Empresa/PrinterMobileEdit.cshtml", printer);

        }
        private string ConvertUnicodeToPrinterSequence(string unicodeSequence)
        {
            if (string.IsNullOrEmpty(unicodeSequence))
                return unicodeSequence;

            // Recorremos cada caracter y lo convertimos a byte, luego a char
            var bytes = unicodeSequence.Select(c => (byte)c).ToArray();
            return Encoding.Default.GetString(bytes);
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
                    var deleteTask = client.DeleteAsync("printer/" + id.Value.ToString());
                    deleteTask.Wait();

                    var result = deleteTask.Result;
                    if (result.IsSuccessStatusCode)
                    {
                        return Json(new { success = result });
                        //return RedirectToAction("Index");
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