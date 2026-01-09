using Newtonsoft.Json;
using Softhouse.SigaMobile.BusinessComponent;
using Softhouse.SigaMobile.Entities;
using Softhouse.SigaMobile.Management.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Web.Mvc;
using System.Windows;
using Ubiety.Dns.Core;
using Utils;

namespace Softhouse.SigaMobile.Management.Controllers
{
    public class LogueoController : Controller
    {
        public bool WithoutApi { get; set; }
        public ActionResult Index()
        {
            if (Session["_user"] != null)
            {
                InitFilterDashboard();
                return ReturnPage();

            }
            else
            {
                ViewBag.Empresas = (IEnumerable<NumericValueSelectListItem>)GetEmpresasCombo();
                ViewBag.Sucursales = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Sucursal",
                        Value = 0
                    }
                };
                if (HttpContext.IsDebuggingEnabled) {
                    UsuarioModel usuario = new UsuarioModel
                    {
                        Perfil = "TEST"
                    };
                    return View("Index", usuario);
                }
                else
                {
                    return View();
                }
            }
        }

        private ActionResult ReturnPage()
        {
            var user = (UsuarioModel)Session["_user"];
            var empresa = (EmpresaModel)Session["_Empresa_"];

            if (user.WithoutApi && empresa.WithoutApiPanel)
            {
                var verVtaDirecta = Security.TienePermiso(Security.Permisos.GenerarPedidoVtaDirecta, user)
                      || Security.TienePermiso(Security.Permisos.GenerarCobranzaVtaDirecta, user)
                    || Security.TienePermiso(Security.Permisos.GenerarNoCompraVtaDirecta, user)
                  || Security.TienePermiso(Security.Permisos.ConsultarClientesVtaDirecta, user);

                var verPreventa = Security.TienePermiso(Security.Permisos.GenerarPedido, user)
                || Security.TienePermiso(Security.Permisos.GenerarCobranza, user)
                || Security.TienePermiso(Security.Permisos.GenerarNoCompra, user)
                || Security.TienePermiso(Security.Permisos.ConsultarClientes, user);
                if (verVtaDirecta) { return RedirectToAction("Index", "DashboardDirectSale"); }
                else if (verPreventa) { return RedirectToAction("Index", "DashboardPreventa"); }
                else { return RedirectToAction("Index", "Dashboard"); }
            }//Preventa"); }
            else { return RedirectToAction("Index", "Dashboard"); }
        }

        private void InitFilterDashboard()
        {
            if (Session["Tablero"] == null)
            {
                var user = (UsuarioModel)Session["_user"];
                WithoutApi = user.WithoutApi;
                TableroModel tablero = new TableroModel();
                tablero.Indicadores = new List<IndicadorModel>();
                tablero.FechaDesde = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
                tablero.FechaHasta = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 23, 59, 59);

                var sucursales = (IEnumerable<NumericValueSelectListItem>)GetSucursalesCombo(user.IdEmpresa, user.IsBackdoor);
                Session["sucursales"] = sucursales;
                Session["Tablero"] = tablero;
            }
        }

        //public ActionResult SetSucursal(int idEmpresa)
        //{
        //    UsuarioModel usuario = new UsuarioModel
        //    {
        //        IdEmpresa = idEmpresa
        //    };

        //    ViewBag.Empresas = (IEnumerable<NumericValueSelectListItem>)GetEmpresasCombo();

        //    if (usuario != null && usuario.IdEmpresa > 0)
        //        ViewBag.Sucursales = (IEnumerable<NumericValueSelectListItem>)GetSucursalesCombo(usuario.IdEmpresa, usuario);
        //    else
        //        ViewBag.Sucursales = new List<NumericValueSelectListItem> {
        //            new NumericValueSelectListItem(){
        //                Text = "Seleccione Sucursal",
        //                Value = 0
        //            }
        //        };

        //    usuario.Email = usuario.Password = "";
        //    return View("Index", usuario);
        //}
        public ActionResult SetSucursalPorPerfil(string perfil)
        {
            var idEmpresa = 0;
            EmpresaModel empresa = default;
            if (!string.IsNullOrEmpty(perfil))
            {
                empresa = GetEmpresaPorPerfil(perfil);
                if(empresa==null)
                {
                    ViewBag.NotValidPerfil = "Por favor ingresa un perfil de empresa válido";
                    ViewBag.Sucursales = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Sucursal",
                        Value = 0
                    }
                    }; 
                    return View("Index", new UsuarioModel());

                }
                else if (empresa.Estado!= Enums.EstadoEntidad.Aceptado)
                {
                    ViewBag.NotValidPerfil = "Por favor ingresa un perfil de empresa válido";
                    ViewBag.Sucursales = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Sucursal",
                        Value = 0
                    }
                    };
                    return View("Index", new UsuarioModel());

                }
                idEmpresa = empresa.Id;
                WithoutApi = empresa.WithoutApi;

                if (!empresa.WithoutApi && !string.IsNullOrEmpty(empresa.UrlApi) 
                    && perfil != "Multiservi")//Multiservi tiene deshabilitado el ping
                {
                    string message = "";
                    if (!validUrl(empresa.UrlApi, perfil, ref message))
                    {
                        ViewBag.NotValidPerfil = message;
                        ViewBag.Sucursales = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Sucursal",
                        Value = 0
                    }
                };
                        return View("Index", new UsuarioModel());


                    }
                }

            }
            else
            {
                ViewBag.NotValidPerfil = "Por favor ingresa un perfil de empresa válido";
                ViewBag.Sucursales = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Sucursal",
                        Value = 0
                    }
                };
                return View("Index", new UsuarioModel());

            }

            UsuarioModel usuario = new UsuarioModel
            {
                IdEmpresa = idEmpresa,
                Perfil = perfil
            };

            ViewBag.Empresas = (IEnumerable<NumericValueSelectListItem>)GetEmpresasCombo();

            if (usuario != null && usuario.IdEmpresa > 0)
                ViewBag.Sucursales = (IEnumerable<NumericValueSelectListItem>)GetSucursalesCombo(usuario.IdEmpresa,usuario.IsBackdoor);
            else
                ViewBag.Sucursales = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Sucursal",
                        Value = 0
                    }
                };

            usuario.Email = usuario.Password = "";
            Session["_Empresa_"] = empresa;
            return View("Index", usuario);
        }

        private bool validUrl(string urlApi, string perfil, ref string message)
        {
            return true;//Por Ahora Muchos router estan deshabilitando el ping
            //try
            //{
            //    var posDosPuntos = urlApi.Split(":".ToCharArray());
            //    var IP = posDosPuntos[1].Remove(0,2);

            //    if (!perfil.StartsWith("Luconi") && !perfil.StartsWith("DelfinCruzDelEje"))//Luconi tiene deshabilitado el ping
            //    {

            //        Ping Pings = new Ping();
            //        int timeout = 10;
            //        var pingReply = Pings.Send(IP, timeout);
            //        if (pingReply.Status != IPStatus.Success)
            //        {
            //            message = string.Format("{0} No Disponible", urlApi);
            //            return false;
            //        }
            //    }
            //    Int32.TryParse(posDosPuntos[2].Split("/".ToCharArray())[0], out int port);
            //    //int port = 5680;
            //    bool isAvailable = true;

            //    using (TcpClient tcpClient = new TcpClient())
            //    {
            //        try
            //        {
            //            tcpClient.Connect(IP, port);
            //        }
            //        catch (Exception ex)
            //        {
            //            message = string.Format("{0}" + Environment.NewLine + "No Disponible:" + Environment.NewLine + "{1}", urlApi, ex.Message);
            //            return false;
            //        }
            //    }

            //    return true;
            //}
            //    catch (Exception ex)
            //{
            //    message = string.Format("{0}" + Environment.NewLine + "No Disponible:" + Environment.NewLine + "{1}", urlApi, ex.Message);
            //    return false;
            //}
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
            try
            {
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

            }
            catch
            {
                empresas = new List<NumericValueSelectListItem>();

                ModelState.AddModelError(string.Empty, "Error obteniendo Empresas. Contáctese con el administrador.");
            }
            return empresas;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(UsuarioModel usuario)
        {
            ViewBag.Empresas = (IEnumerable<NumericValueSelectListItem>)GetEmpresasCombo();
            ViewBag.Sucursales = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Sucursal",
                        Value = 0
                    }
                };

            if (string.IsNullOrEmpty(usuario.Email))
            {
                ViewBag.NotValidUser = "Por favor, ingresa una dirección de correo electrónico válida.";
                return View(usuario);
            }
            if (string.IsNullOrEmpty(usuario.Password))
            {
                ViewBag.NotValidUser = "Por favor, ingresa la contraseña.";
                return View(usuario);
            }
            var empresa = (EmpresaModel)Session["_Empresa_"];
            usuario.IdEmpresa = empresa.Id;
            usuario.NombreEmpresa = empresa.Nombre;
            usuario.UrlApi = empresa.UrlApi;
            usuario.Perfil = empresa.Perfil;
            usuario.WithoutApi = empresa.WithoutApi;

            //BACKDOOR
            if ("sh@sh" == usuario.Email &&
                "251920018" == usuario.Password)
            {
                ViewBag.NotValidUser = null;
                usuario.IsSuperUser = false;
                usuario.IsBackdoor = true;
                usuario.NombreEmpresa = "";
                //usuario.UrlApi = GetURL(usuario.IdEmpresa);
                Session.Add("_user", usuario);
                //Se borran todos los log 
                UtilBC.DeleteFilesLog();
                return ReturnPage();
            }

            if (usuario.IdEmpresa == 0)
            {
                ViewBag.NotValidUser = "Por favor, seleccione la empresa.";
                return View(usuario);
            }
            //if (ModelState.IsValid)
            //{
            if (!ValidarUsuario(usuario))
                {
                ViewBag.NotValidUser = "Usuario o contraseña inválido";
                    return View(usuario);
                }
                else
                {
                    ViewBag.NotValidUser = null;
                    return ReturnPage();
                }
            //}
            //else
            //{
            //    return View(usuario);
            //}
        }

        [HttpGet]
        public EmptyResult SetResolutionScreen(string width, string height, string orientation)
        {
            Session["screenwidth"] = width;
            Session["screenheight"] = height;
            Session["screenorientation"] = orientation;

            //if (System.Diagnostics.Debugger.IsAttached || AspNetUtils.GetSetting("developer") == "1")
            //{
            //    StringBuilder sb = new StringBuilder();
            //    sb.AppendLine("screenwidth =" + width);
            //    sb.AppendLine("screenheight =" + height);
            //    sb.AppendLine("screenorientation =" + orientation);


            //    var filename = AspNetUtils.GetSetting("PATH_RESOURCES") + "SetResolutionScreen_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".txt";
            //    if (System.IO.File.Exists(filename))
            //        System.IO.File.Delete(filename);

            //    System.IO.File.WriteAllText(filename, sb.ToString());

            //}
            return new EmptyResult();
        }


        public ActionResult Restore(string mail)
        {
            //mail = "pcalles@gmail.com";
            //var usuario = (UsuarioModel)Session["_user"];
            var empresa = (EmpresaModel)Session["_Empresa_"];
            UsuarioModel usuario = new UsuarioModel
            {
                IdEmpresa = empresa.Id,
                Perfil = empresa.Perfil,
                Email = mail
            };
            if (string.IsNullOrEmpty(mail))
            {
                ViewBag.NotValidUser = "El E-Mail es obligatorio";
                return View("Index", usuario);

            }
            ViewBag.Email = "Te hemos enviado una solicitud a " + mail + ". Sigue las instrucciones para establecer tu nueva contraseña, al finalizar regresa para iniciar sesión.-";
            ViewBag.Changed = true;
            MailBC.SendForgotPassword(mail);
            return View("Index", usuario);

            //UsuarioModel model = new UsuarioModel();
            //if (!string.IsNullOrEmpty(mail))
            //    model.Email = mail;
            //return RedirectToAction("Restore", "Forgot", model);

        }

        private string GetURL(int idEmpresa)
        {
            var empresa = GetEmpresa(idEmpresa);
            return empresa.UrlApi;
        }

        private bool ValidarUsuario(UsuarioModel usuario)
        {
            var empresa = (EmpresaModel)Session["_Empresa_"];
            //if (empresa.Id > 0)
            //{
            //    var passencript = CryptoHelper.EncryptKeyValue(usuario.Password);
            //    if (empresa.EmailSuperUser == usuario.Email &&
            //    empresa.PassSuperUser == passencript)
            //    {
            //        usuario.Password = empresa.PassSuperUser;
            //        usuario.IdEmpresa = empresa.Id;
            //        usuario.IsSuperUser = true;
            //        usuario.NombreEmpresa = empresa.Nombre;
            //        usuario.UrlApi = empresa.UrlApi;
            //        if (usuario.IdSucursal > 0)
            //        {
            //            usuario.CodigoInternoSucursal = empresa.Sucursales.ToList()
            //                .FirstOrDefault(x => x.Id == usuario.IdSucursal).CodigoInterno;
            //        }
            //        Session.Add("_user", usuario);
            //        return true;
            //    }
            //}

            usuario = GetUsuario(usuario);
            if (usuario.Nombre == "Usuario Inexistente!!" )//|| !usuario.IsSuperUser)
                return false;
            if (usuario.IdEmpresa != empresa.Id)
                return false;

            usuario.IdEmpresa = empresa.Id;
            usuario.NombreEmpresa = empresa.Nombre;
            usuario.UrlApi = empresa.UrlApi;
            usuario.Perfil = empresa.Perfil;
            usuario.WithoutApi = empresa.WithoutApi;
            if (usuario.IdSucursal > 0)
            {
                usuario.CodigoInternoSucursal = empresa.Sucursales.ToList()
                    .FirstOrDefault(x => x.Id == usuario.IdSucursal).CodigoInterno;
            }
            Session.Add("_user", usuario);
            return true;
            //EmpresaModel model;
            //model = GetEmpresa(usuario.IdEmpresa);
            //if (model.Id > 0)
            //{
            //    if (usuario.IsSuperUser || (model.EmailSuperUser == usuario.Email &&
            //    model.PassSuperUser == usuario.Password))
            //    {
            //        usuario.Password = pass;
            //        usuario.IsSuperUser = true;
            //        usuario.NombreEmpresa = model.Nombre;
            //        usuario.UrlApi = model.UrlApi;
            //        if (usuario.IdSucursal > 0)
            //        {
            //            usuario.CodigoInternoSucursal = model.Sucursales.ToList()
            //                .FirstOrDefault(x => x.Id == usuario.IdSucursal).CodigoInterno;
            //        }
            //        return true;
            //    }
            //    else
            //    {
            //        return false;
            //    }


            //}
            //else
            //    return false;

        }

        private static UsuarioModel GetUsuario(UsuarioModel usuario)
        {
            UsuarioModel model = default;
            using (var client = new HttpClient())
            {
                var url = AspNetUtils.GetSetting("URIWEBAPI");
                url += "usuario/" + usuario.Email + "/" + UtilUI.ReplaceCharacter(usuario.Password.Trim());
                
                var responseTask = client.GetAsync(url);
                responseTask.Wait();
                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<UsuarioModel>();
                    readTask.Wait();
                    model = readTask.Result;

                }


            }

            return model;
        }

        private static EmpresaModel GetEmpresa(int idEmpresa)
        {
            EmpresaModel model = default;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                var responseTask = client.GetAsync("empresa/" + idEmpresa);
                responseTask.Wait();
                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<EmpresaModel>();
                    readTask.Wait();
                    model = readTask.Result;

                }


            }

            return model;
        }
        private EmpresaModel GetEmpresaPorPerfil(string perfil)
        {
            EmpresaModel model = default;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                var responseTask = client.GetAsync("empresa/hab/" + perfil);
                responseTask.Wait();
                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<EmpresaModel>();
                    readTask.Wait();
                    model = readTask.Result;

                }


            }

            return model;
        }

        public ActionResult Logout()
        {
            Session["_user"] = null;
            Session.Remove("_user");
            Session["Clientes"] = null;
            Session.Remove("Clientes");
            ViewBag.Empresas = GetEmpresasCombo();
            ViewBag.Sucursales = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Sucursal",
                        Value = 0
                    }
                };
            return View("Index");
        }

    }
}