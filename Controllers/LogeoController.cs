using Softhouse.SigaMobile.Entities;
using Softhouse.SigaMobile.Management.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Mvc;
using Utils;

namespace Softhouse.SigaMobile.Management.Controllers
{
    public class LogeoController : Controller
    {
        public ActionResult Index()
        {
            if (Session["_user"] != null)
            {
                return RedirectToAction("Index", "Home");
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
                return View();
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
                idEmpresa = empresa.Id;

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
            usuario.UrlApi = empresa.UrlApi;
            usuario.Perfil = empresa.Perfil;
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
                return RedirectToAction("Index", "Home");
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
                    Session.Add("_user", usuario);
                    return RedirectToAction("Index", "Home");
                }
            //}
            //else
            //{
            //    return View(usuario);
            //}
        }

        private string GetURL(int idEmpresa)
        {
            var empresa = GetEmpresa(idEmpresa);
            return empresa.UrlApi;
        }

        private bool ValidarUsuario(UsuarioModel usuario)
        {
            var pass = CryptoHelper.EncryptKeyValue(usuario.Password);
            EmpresaModel model;
            model = GetEmpresa(usuario.IdEmpresa);
            if (model.Id > 0)
            {
                if (model.EmailSuperUser != usuario.Email ||
                    model.PassSuperUser != pass)
                {
                    return false;
                }
                usuario.Password = pass;
                usuario.IsSuperUser = true;
                usuario.NombreEmpresa = model.Nombre;
                usuario.UrlApi = model.UrlApi;
                if (usuario.IdSucursal > 0)
                {
                    usuario.CodigoInternoSucursal = model.Sucursales.ToList()
                        .FirstOrDefault(x => x.Id == usuario.IdSucursal).CodigoInterno;
                }
                return true;

            }
            else
                return false;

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
            ViewBag.Empresas = (IEnumerable<NumericValueSelectListItem>)GetEmpresasCombo();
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