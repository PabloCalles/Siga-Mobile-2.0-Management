using Microsoft.Ajax.Utilities;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using PagedList;
using Softhouse.SigaMobile.BusinessComponent;
using Softhouse.SigaMobile.Entities;
using Softhouse.SigaMobile.Management.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using Utils;
using static QRCoder.PayloadGenerator;

namespace Softhouse.SigaMobile.Management.Controllers
{
    [SessionTimeout]
    public class EmpresaController : Controller
    {

        // GET: Empresa
        public ActionResult Index(string sortOrder, string currentFilter, string searchString, int? page, string estado = "0")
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

            List<EmpresaModel> empresas = null;

            try
            {
                using (var client = new HttpClient())
                {
                    //La uri debe venir del config
                    client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));

                    var responseTask = client.GetAsync("empresas/" + sortOrder + "/" + searchString + "/" + estado);
                    responseTask.Wait();

                    var result = responseTask.Result;
                    if (result.IsSuccessStatusCode)
                    {
                        var readTask = result.Content.ReadAsAsync<List<EmpresaModel>>();
                        readTask.Wait();
                        empresas = readTask.Result.OrderBy(x=>x.Nombre).ToList();
                    }
                    else //web api sent error response 
                    {
                        //Podría darse mayor detalle del error..

                        empresas = new List<EmpresaModel>();

                        ModelState.AddModelError(string.Empty, "Error obteniendo Empresas. Contáctese con el administrador.");
                    }
                }

            }
            catch 
            {
                empresas = new List<EmpresaModel>();

                ModelState.AddModelError(string.Empty, "Error obteniendo Empresas. Contáctese con el administrador.");
            }
            IPagedList<EmpresaModel> model = MapEntityToModel(empresas, page);

            return View(model);
        }
        private IPagedList<EmpresaModel> MapEntityToModel(List<EmpresaModel> result, int? page)
        {
            int pageSize = ViewBag.PageSize;
            int pageNumber = (page ?? 1);
            return result.ToPagedList(pageNumber, pageSize);
        }
        // GET: Empresa/Create
        public ActionResult Create()
        {
            EmpresaModel model = new EmpresaModel();
            model.PriceXWeight = true;
            GetCombos(model);
            return View(model);
        }

        public void GetCombos(EmpresaModel empresa)
        {
            string baseUrl = empresa.UrlApi;
            if (empresa.WithoutApi) { baseUrl = AspNetUtils.GetSetting("URIWEBAPI"); }

            //var user = (UsuarioModel)Session["_user"];
            //string baseUrl = user.UrlApi;
            //if (empresa.WithoutApi) { baseUrl = AspNetUtils.GetSetting("URIWEBAPI"); }


            //ViewBag.Vendedores = GetVendedoresCombo(baseUrl, empresa);
            ViewBag.Depositos = (IEnumerable<NumericValueSelectListItem>)Session["Depositos"];
            if (ViewBag.Depositos == null)
            {
                ViewBag.Depositos = GetDepositosCombo(baseUrl, empresa);
            }
            ViewBag.Listas = (IEnumerable<NumericValueSelectListItem>)Session["Listas"];
            if (ViewBag.Listas == null)
            {
                ViewBag.Listas = GetListasCombo(baseUrl, empresa);
            }

        }

        //[Bind(Include = "Nombre, Email, FechaNaciminto, Password, ConfirmPassword, isSupervisor")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(EmpresaModel empresa)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string baseUrl = AspNetUtils.GetSetting("URIWEBAPI");
                    if (!empresa.WithoutApi && (empresa.WithoutApiAPP || empresa.WithoutApiPanel))
                    {
                        empresa.WithoutApiAPP =false; empresa.WithoutApiPanel=false;
                        ModelState.AddModelError("", "Fijar previamente Sin IP pública fija o sin acceso remoto");

                    }
                    else if (!empresa.WithoutApi && (string.IsNullOrEmpty(empresa.UrlApi) || empresa.UrlApi == baseUrl))
                    {
                        ModelState.AddModelError("", "Por favor, ingresa una dirección URL válida.");

                    }
                    else if (empresa.WithoutApi && (!empresa.WithoutApiAPP || !empresa.WithoutApiPanel)
                        && (string.IsNullOrEmpty(empresa.UrlApi) || empresa.UrlApi == baseUrl))
                    {
                        ModelState.AddModelError("", "Por favor, ingresa una dirección URL válida.");

                    }
                    else
                    {
                        //empresa.Estado = Enums.EstadoEntidad.Pendiente;
                        using (var client = new HttpClient())
                        {
                            //La uri debe venir del config
                            client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));

                            var postTask = client.PostAsJsonAsync<EmpresaModel>("empresa", empresa);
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
            }
            catch
            {
                ModelState.AddModelError("", "No se pueden guardar los cambios. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
            }
            return View(empresa);
        }
        public ActionResult Edit(int? id)
        {
            EmpresaModel model;
            if (!id.HasValue || id.Value == 0)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            using (var client = new HttpClient())
            {
                //La uri debe venir del config
                client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                var responseTask = client.GetAsync("empresa/" + id.Value);
                responseTask.Wait();
                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<EmpresaModel>();
                    readTask.Wait();
                    model = readTask.Result;
                    if (string.IsNullOrEmpty(model.ConnectionString))
                        model.ConnectionString = "";

                    if (string.IsNullOrEmpty(model.Logo))
                    { 
                        model.Logo = AspNetUtils.GetSetting("UrlImage") + "SinLogo.png";
                    }
                    else if(!model.Logo.ToUpper().Contains("HTTP"))
                    {
                        model.Logo = AspNetUtils.GetSetting("UrlImageClient") + model.Logo;
                    }
                    model.PassSuperUser = CryptoHelper.DecryptKeyValue(model.PassSuperUser);
                    Session["idEmpresa"] = id.Value;

                    GetCombos(model);

                }
                else
                {
                    model = new EmpresaModel();
                    return HttpNotFound();
                }


            }

            if (model == null)
            {
                return HttpNotFound();
            }
            Session["Sucursales"] = model.Sucursales;
            if (model.JornadasLaborales == null)
                model.JornadasLaborales = new List<JornadaLaboralModel>();

            Session["JornadasLaborales"] = model.JornadasLaborales;
            PunitoriosEmpresaRequest request = new PunitoriosEmpresaRequest();
            request.Id = Convert.ToInt32(id);
            request.TipoCalculoPunitorios = model.TipoCalculoPunitorios;
            request.DiasDesdeVencimiento = model.DiasDesdeVencimiento;
            request.PorcentajePunitorios = model.PorcentajePunitorios.ToString();
            request.ObservacionPunitorios = model.ObservacionPunitorios;
            Session["PunitoriosEmpresa"] = request;

            PrinterRequest requestPrinter = new PrinterRequest();
            requestPrinter.PrinterMobile = model.PrinterMobile;
            requestPrinter.FooterText = model.FooterText;
            requestPrinter.PrinterQuantityCopies = model.PrinterQuantityCopies;
            requestPrinter.PrinterMobileName = model.PrinterMobileName;
            requestPrinter.HeaderText = model.HeaderText;
            requestPrinter.Id = Convert.ToInt32(id);
            Session["PrinterRequest"] = requestPrinter;

            return View(model);
        }
        [HttpPost]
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

            return PartialView("Sucursales", sucursales);
            //return Json(new { success = model });
        }
        [HttpGet]
        public ActionResult DeleteSucursal(string id)
        {
            int idEmpresa = (int)Session["idEmpresa"];
            if (idEmpresa <= 0 || string.IsNullOrEmpty(id) || id == "0")
            {
                ModelState.AddModelError("", "No se pueden guardar los cambios. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
                return new HttpNotFoundResult();
            }
            var sucursales = (List<SucursalModel>)Session["Sucursales"];
            int.TryParse(id, out int codsuc);
            var idx = 0;
            if (sucursales.Exists(x => x.Id == codsuc))
            {
                foreach(var x in sucursales) 
                { 
                    if (x.Id == codsuc) {
                        break;
                    }
                    idx++;
                 }
                sucursales.RemoveAt(idx);
                Session["Sucursales"] = sucursales;
            }
            else
            {
                ModelState.AddModelError("", "No se pueden guardar los cambios. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
                return new HttpNotFoundResult();
            }

            return PartialView("Sucursales", sucursales);
            //return Json(new { success = model });
        }
        public void getGeoLocation(string lat, string lon) 
        {

        }
        public void HabilitaSucursal(string id, bool habilita = false)
        {
            int idEmpresa = (int)Session["idEmpresa"];
            if (idEmpresa <= 0 || string.IsNullOrEmpty(id))
            {
                ModelState.AddModelError("", "No se pueden guardar los cambios. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
            }
            var sucursales = (List<SucursalModel>)Session["Sucursales"];
            var codigoInterno = id.Split("_".ToCharArray())[1];
            sucursales.ForEach(x =>
            {
                if(x.IdEmpresa == idEmpresa && x.CodigoInterno.ToString() == codigoInterno)
                {
                    x.IsEnabled = habilita;
                    x.Estado = habilita ? Enums.EstadoEntidad.Aceptado : Enums.EstadoEntidad.Pendiente;
                }
            });
            Session["Sucursales"] = sucursales;
            //return PartialView("Sucursales", sucursales);
            //return Json(new { success = model });
        }

        public void ExportUsuarios()
        {
            string idEmpresa = Session["idEmpresa"].ToString();
            /*
              SELECT usu.Nombre, Email, Password , suc.Nombre AS Sucursal, Coalesce(IsSuperUser,0) AS Supervisor
                 FROM usuarios usu
                 INNER JOIN sucursales suc ON suc.Id = usu.IdSucursal
                 WHERE usu.IdEmpresa=" + idEmpresa + " AND usu.LowDate IS Null
           
            */
            List<UsuarioModel> usuarios = null;

            using (var client = new HttpClient())
            {
                //La uri debe venir del config
                client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));

                var responseTask = client.GetAsync("usuarios/" + idEmpresa + "/0/0");
                responseTask.Wait();

                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<List<UsuarioModel>>();
                    readTask.Wait();
                    usuarios = readTask.Result;
                }
                else //web api sent error response 
                {
                    usuarios = new List<UsuarioModel>();
                }
            }
            var empresaNombre = "Usuarios_" + usuarios[0].NombreEmpresa;
            string fileName = String.Concat(empresaNombre.Where(c => !Char.IsWhiteSpace(c))) + DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".xls";

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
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
            ExcelWorksheet Sheet = Ep.Workbook.Worksheets.Add("Usuarios");
            Sheet.Cells["B1"].Value = "Empresa";
            Sheet.Cells["B1"].Style.Font.Bold = true;
            Sheet.Cells["C1"].Value = empresaNombre.Replace("Usuarios_","");
            Sheet.Cells["D1"].Value = "Perfil";
            Sheet.Cells["D1"].Style.Font.Bold = true;
            Sheet.Cells["E1"].Value = usuarios[0].Perfil;

            Sheet.Cells["A2"].Value = "Nombre";
            Sheet.Cells["B2"].Value = "Email";
            Sheet.Cells["C2"].Value = "Password";
            Sheet.Cells["D2"].Value = "Sucursal";
            Sheet.Cells["E2"].Value = "Supervisor";
            Sheet.Cells["F2"].Value = "Lista";
            Sheet.Cells["G2"].Value = "Vendedor";

            Sheet.Cells["A2:G2"].Style.Border.Left.Style = ExcelBorderStyle.Thin;
            Sheet.Cells["A2:G2"].Style.Border.Top.Style = ExcelBorderStyle.Thin;
            Sheet.Cells["A2:G2"].Style.Border.Right.Style = ExcelBorderStyle.Thin;
            Sheet.Cells["A2:G2"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
            Sheet.Cells["A2:G2"].Style.Font.Bold = true;

            Color colFromHex = ColorTranslator.FromHtml("#00b388");
            Sheet.Cells["A2:G2"].Style.Fill.PatternType = ExcelFillStyle.Solid;
            Sheet.Cells["A2:G2"].Style.Fill.BackgroundColor.SetColor(colFromHex);

            Sheet.Cells["A2:G2"].Style.Font.Color.SetColor(Color.White);

            int row = 3;
            foreach (var usuario in usuarios)
            {
                if (string.IsNullOrEmpty(usuario.Password))
                    continue;

                Sheet.Cells[string.Format("A{0}", row)].Value = usuario.Nombre;
                Sheet.Cells[string.Format("B{0}", row)].Value = usuario.Email;
                Sheet.Cells[string.Format("C{0}", row)].Value = CryptoHelper.DecryptKeyValue(usuario.Password);
                Sheet.Cells[string.Format("D{0}", row)].Value = usuario.NombreSucursal;
                Sheet.Cells[string.Format("E{0}", row)].Value = usuario.IsSuperUser ? "SI" : "NO";
                Sheet.Cells[string.Format("F{0}", row)].Value = usuario.IdLista;
                Sheet.Cells[string.Format("G{0}", row)].Value = usuario.NroVendedor;
                row++;
            }


            Sheet.Cells["A:AZ"].AutoFitColumns();

            string fileRootPath = "https://soft-house.com.ar/";
            var displayText = "© " + DateTime.Now.ToString("yyyy") + " - S.I.G.A. Mobile 2.0 - Powered By SoftHouse";
            Sheet.Cells[string.Format("C{0}:G{0}", row + 8)].Formula = "HYPERLINK(\"" + fileRootPath + "\",\"" + displayText + "\")";
            Sheet.Cells[string.Format("C{0}:G{0}", row + 8)].Merge = true;

            Response.Clear();
            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            Response.AddHeader("content-disposition", @"attachment;filename=" + fileName);

            Response.BinaryWrite(Ep.GetAsByteArray());
            Response.Flush();
            Response.End();

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(EmpresaModel empresa, HttpPostedFileBase ImagenFile)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    GetCombos(empresa);

                    if (ImagenFile != null && ImagenFile.ContentLength > 0)
                    {
                        var uploadsPath = ConfigurationManager.AppSettings["UrlImageClient"];
                        string FileName = Path.GetFileNameWithoutExtension(ImagenFile.FileName).Replace(uploadsPath, "")
                            .Replace(" ", "_");
                        string FileExtension = Path.GetExtension(ImagenFile.FileName);
                        FileName = DateTime.Now.ToString("yyyyMMdd") + "_" + empresa.Perfil.ToLower().Trim() + FileExtension;

                        var oldImage = empresa.Logo.Replace(uploadsPath, "").Replace(" ", "_");
                        empresa.Logo = FileName.Replace(uploadsPath, "").Replace(" ", "_");

                        string SaveImage = ConfigurationManager.AppSettings["SaveImage"];
                        if (!string.IsNullOrEmpty(SaveImage) && !Directory.Exists(SaveImage))
                            Directory.CreateDirectory(SaveImage);

                        ImagenFile.SaveAs(SaveImage + FileName);

                        try
                        {
                            if (!oldImage.ToUpper().Trim().Equals(empresa.Logo.ToUpper().Trim()))
                            {
                                System.IO.File.Delete(uploadsPath + oldImage);
                            }

                        }
                        catch
                        {
                        }

                    }

                    string baseUrl = AspNetUtils.GetSetting("URIWEBAPI");

                    if (!empresa.WithoutApi && (empresa.WithoutApiAPP || empresa.WithoutApiPanel))
                    {
                        empresa.WithoutApiAPP = false; empresa.WithoutApiPanel = false;
                        ModelState.AddModelError("", "Fijar previamente Sin IP pública fija o sin acceso remoto");

                    }
                    else if (!empresa.WithoutApi && (string.IsNullOrEmpty(empresa.UrlApi) || empresa.UrlApi == baseUrl))
                    {
                        ModelState.AddModelError("", "Por favor, ingresa una dirección URL válida.");

                    }
                    else if (empresa.WithoutApi && (!empresa.WithoutApiAPP || !empresa.WithoutApiPanel)
                        && (string.IsNullOrEmpty(empresa.UrlApi) || empresa.UrlApi == baseUrl))
                    {
                        ModelState.AddModelError("", "Por favor, ingresa una dirección URL válida.");

                    }
                    else
                    {
                        empresa.Sucursales = (List<SucursalModel>)Session["Sucursales"];

                        PunitoriosEmpresaRequest request = (PunitoriosEmpresaRequest)Session["PunitoriosEmpresa"];
                        empresa.TipoCalculoPunitorios = request.TipoCalculoPunitorios;
                        empresa.DiasDesdeVencimiento = request.DiasDesdeVencimiento;
                        empresa.PorcentajePunitorios = request.PorcentajePunitorios.ToString();
                        empresa.ObservacionPunitorios = request.ObservacionPunitorios;

                        PrinterRequest requestPrinter = (PrinterRequest)Session["PrinterRequest"];
                        empresa.PrinterMobile = requestPrinter.PrinterMobile;
                        empresa.FooterText = requestPrinter.FooterText;
                        empresa.PrinterQuantityCopies = requestPrinter.PrinterQuantityCopies;
                        empresa.PrinterMobileName = requestPrinter.PrinterMobileName;
                        empresa.HeaderText = requestPrinter.HeaderText;


                        using (var client = new HttpClient())
                        {
                            //La uri debe venir del config
                            client.BaseAddress = new Uri(baseUrl);
                            var postTask = client.PutAsJsonAsync<EmpresaModel>("empresa", empresa);
                            postTask.Wait();

                            var result = postTask.Result;
                            if (result.IsSuccessStatusCode)
                            {
                                if (Session["_Empresa_"] != null)
                                {
                                    var empresaLogueo = (EmpresaModel)Session["_Empresa_"];
                                    if (empresaLogueo.Id == empresa.Id)
                                    {
                                        Session["_Empresa_"] = empresa;
                                    }
                                }

                                return RedirectToAction("Index");
                            }
                            else
                            {
                                ModelState.AddModelError("", "No se pueden guardar los cambios. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
                            }


                        }
                    }
                }
                //else
                //{
                //    foreach (var key in ModelState.Keys)
                //    {
                //        var errors = ModelState[key].Errors;
                //        foreach (var error in errors)
                //        {
                //            Console.WriteLine($"Campo con error: {key}, Mensaje: {error.ErrorMessage}");
                //        }
                //    }

                //}
            }
            catch
            {

                ModelState.AddModelError("", "No se pueden guardar los cambios. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
            }

            return View(empresa);
        }
        [HttpGet]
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
                    //var deleteTask = client.DeleteAsync("empresa/" + id.Value.ToString());
                    var deleteTask = client.DeleteAsync("empresa?id=" + id.Value);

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
        private IEnumerable<NumericValueSelectListItem> GetVendedoresCombo(string urlApi, EmpresaModel empresa)
        {
            List<NumericValueSelectListItem> vendedores = new List<NumericValueSelectListItem>();
            try
            {
                var URL = urlApi + "GetAllVendedores";
                if (empresa.WithoutApi)
                {
                    URL = urlApi + "vendedores/-/" + empresa.Id;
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

                        ModelState.AddModelError(string.Empty, "Error obteniendo vendedores. Contáctese con el administrador.");
                    }
                }

            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error obteniendo vendedores. Contáctese con el administrador.");
            }
            return vendedores;
        }
        private IEnumerable<NumericValueSelectListItem> GetDepositosCombo(string urlApi, EmpresaModel empresa)
        {
            List<NumericValueSelectListItem> depositos = new List<NumericValueSelectListItem>();
            try
            {
                var URL = urlApi + "GetAllDepositos/-/-/0";
                if (empresa.WithoutApi)
                {
                    URL = urlApi + "depositos/0/-/0/" + empresa.Id;
                }
                using (var client = new HttpClient())
                {
                    //La uri debe venir del config
                    //client.BaseAddress = new Uri(urlApi);
                    var responseTask = client.GetAsync(URL);
                    responseTask.Wait();

                    var result = responseTask.Result;
                    if (result.IsSuccessStatusCode)
                    {
                        var readTask = result.Content.ReadAsStringAsync();
                        readTask.Wait();
                        var responseJson = readTask.Result;
                        var lstDepositos = UtilUI.Deserialize<List<DepositoModel>>(responseJson, true);

                        //var readTask = result.Content.ReadAsAsync<List<DepositoModel>>();
                        //readTask.Wait();
                        //var lstDepositos = readTask.Result;

                        depositos = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Deposito",
                        Value = 0
                    }
                    };

                        lstDepositos.ForEach(x =>
                        {
                            depositos.Add(new NumericValueSelectListItem
                            {
                                Text = x.NombreDeposito,
                                Value = Convert.ToInt32(x.CodigoDeposito)
                            }); ;
                        });
                    }
                    else //web api sent error response 
                    {
                        //Podría darse mayor detalle del error..

                        depositos = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Deposito",
                        Value = 0
                    }
                };

                        ModelState.AddModelError(string.Empty, "Error obteniendo Departamentos. Contáctese con el administrador.");
                    }
                }

            }
            catch (Exception ex)
            {

                ModelState.AddModelError(string.Empty, "Error obteniendo depositos. Contáctese con el administrador.");
            }
            return depositos;
        }
        private IEnumerable<NumericValueSelectListItem> GetListasCombo(string urlApi, EmpresaModel empresa)
        {
            List<NumericValueSelectListItem> depositos = new List<NumericValueSelectListItem>();
            try
            {
                var URL = urlApi + "GetAllListas/-1/1/0/0";
                if (empresa.WithoutApi)
                {
                    urlApi = AspNetUtils.GetSetting("URIWEBAPI");
                    URL = urlApi + "listas/-1/1/0/0/" + empresa.Id;
                }
                using (var client = new HttpClient())
                {
                    //La uri debe venir del config
                    //client.BaseAddress = new Uri(urlApi);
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


            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error obteniendo Lista por defecto. Contáctese con el administrador.");
            }
            return depositos;
        }
        [HttpGet]//usado
        public ActionResult SetPunitoriosView()
        {
            PunitoriosEmpresaRequest request = (PunitoriosEmpresaRequest)Session["PunitoriosEmpresa"];
            return PartialView("Punitorios", request);
        }
        [HttpPost]
        public ActionResult SetPunitorios(int tipo, int dias, string punitorio, string obs) 
        {
            PunitoriosEmpresaRequest request = new PunitoriosEmpresaRequest();
            var id = Session["idEmpresa"].ToString();
            if (!string.IsNullOrEmpty(id))
            {
                using (var client = new HttpClient())
                {


                    client.Timeout = TimeSpan.FromMinutes(10);
                    JsonSerializerSettings set = new JsonSerializerSettings();
                    set.NullValueHandling = NullValueHandling.Ignore;
                    //set.DefaultValueHandling = DefaultValueHandling.Ignore;
                    set.DateFormatHandling = DateFormatHandling.MicrosoftDateFormat;

                    client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                    var URL = client.BaseAddress + "empresa/punitorios";


                    request.Id = Convert.ToInt32(id);
                    request.TipoCalculoPunitorios = tipo;
                    request.DiasDesdeVencimiento = dias;
                    request.PorcentajePunitorios = punitorio;
                    request.ObservacionPunitorios = obs;



                    var jsonRequest = JsonConvert.SerializeObject(request, set);
                    var stringContent = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                    var postTask = client.PostAsync(URL, stringContent);
                    postTask.Wait();

                    var result = postTask.Result;
                    if (!result.IsSuccessStatusCode)
                    {
                        ModelState.AddModelError("", "No se pueden guardar los cambios. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
                    }
                    Session["PunitoriosEmpresa"] = request;

                }

                return Json(new { success = request });

            }
            else { return new HttpStatusCodeResult(HttpStatusCode.BadRequest); }
        }
        [HttpPost]
        public ActionResult SetPrinter(bool printerMobile, string printerMobileName, int printerQuantityCopies
            , string footerText, string headerText)
        {
            PrinterRequest request = new PrinterRequest();
            var id = Session["idEmpresa"].ToString();
            if (!string.IsNullOrEmpty(id))
            {
                using (var client = new HttpClient())
                {


                    client.Timeout = TimeSpan.FromMinutes(10);
                    JsonSerializerSettings set = new JsonSerializerSettings();
                    set.NullValueHandling = NullValueHandling.Ignore;
                    //set.DefaultValueHandling = DefaultValueHandling.Ignore;
                    set.DateFormatHandling = DateFormatHandling.MicrosoftDateFormat;

                    client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                    var URL = client.BaseAddress + "empresa/printercfg";


                    request.Id = Convert.ToInt32(id);
                    request.PrinterMobile = printerMobile;
                    request.FooterText = footerText;
                    request.PrinterQuantityCopies = printerQuantityCopies;
                    request.PrinterMobileName = printerMobileName;
                    request.HeaderText = headerText;



                    var jsonRequest = JsonConvert.SerializeObject(request, set);
                    var stringContent = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                    var postTask = client.PostAsync(URL, stringContent);
                    postTask.Wait();

                    var result = postTask.Result;
                    if (!result.IsSuccessStatusCode)
                    {
                        ModelState.AddModelError("", "No se pueden guardar los cambios. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.");
                    }
                    Session["PrinterRequest"] = request;

                }

                return Json(new { success = request });

            }
            else { return new HttpStatusCodeResult(HttpStatusCode.BadRequest); }
        }
        [HttpGet]//usado
        public ActionResult GetMap(int id, string lat, string lon)
        {

            EmpresaModel model;
            if (id > 0)
            {
                using (var client = new HttpClient())
                {
                    //La uri debe venir del config
                    client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                    var responseTask = client.GetAsync("empresa/" + id.ToString());
                    responseTask.Wait();
                    var result = responseTask.Result;
                    if (result.IsSuccessStatusCode)
                    {
                        var readTask = result.Content.ReadAsAsync<EmpresaModel>();
                        readTask.Wait();
                        model = readTask.Result;
                        if (string.IsNullOrEmpty(model.ConnectionString))
                            model.ConnectionString = "";

                        if (string.IsNullOrEmpty(model.Logo))
                        {
                            model.Logo = AspNetUtils.GetSetting("UrlImage") + "SinLogo.png";
                        }

                        model.PassSuperUser = CryptoHelper.DecryptKeyValue(model.PassSuperUser);
                        model.Latitud = lat;
                        model.Longitud = lon;

                    }
                    else
                    {
                        model = new EmpresaModel();
                        return HttpNotFound();
                    }


                }
                return PartialView("GeoMap", model);

            }
            else { return new HttpStatusCodeResult(HttpStatusCode.BadRequest); }
        }
        [HttpPost]
        public ActionResult UploadLogo(int id, HttpPostedFileBase ImagenFile)
        {
            if (ImagenFile != null && ImagenFile.ContentLength > 0)
            {
                var uploadsPath = ConfigurationManager.AppSettings["UrlImage"];
                //if (!Directory.Exists(uploadsPath))
                //    Directory.CreateDirectory(uploadsPath);

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImagenFile.FileName);
                var filePath = Path.Combine(uploadsPath, fileName);
                ImagenFile.SaveAs(filePath);

                var url = Url.Content("~/uploads/" + fileName);

                // opcional: persistir el Logo en la API
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                    var empresa = new EmpresaModel { Id = id, Logo = url };

                    // 🔹 acá podés llamar a tu API para actualizar solo el logo
                    // var putTask = client.PutAsJsonAsync("empresa/logo", empresa);
                    // putTask.Wait();
                }

                return Json(new { success = true, url });
            }

            return Json(new { success = false });
        }
    }
}