using Softhouse.SigaMobile.Management.Models;
using System;
using System.Net.Http;
using System.Web.Mvc;
using Utils;

namespace Softhouse.SigaMobile.Management.Controllers
{
    public class ForgotController : Controller
    {
        public ActionResult Restore(string mail)
        {
            UsuarioModel model = new UsuarioModel();
            if (!string.IsNullOrEmpty(mail))
                model.Email = mail;
            return View("Index",model);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(UsuarioModel model)
        {
            //if (ModelState.IsValid)
            //{
                if (string.IsNullOrEmpty(model.Email))
                {
                    ViewBag.NotValidUser = "El E-Mail es obligatorio";
                    return View(model);
                }
                if (string.IsNullOrEmpty(model.ConfirmPassword))
                {
                    ViewBag.NotValidUser = "Por favor, introduce la confirmación de la contraseña.";
                    return View(model);
                }
                if (model.Password != model.ConfirmPassword)
                {
                    ViewBag.NotValidUser = "La contraseña y su confirmación no son iguales";
                    return View(model);
                }
                else
                {
                    UsuarioModel usuario = default;
                    using (var client = new HttpClient())
                    {
                        var url = AspNetUtils.GetSetting("URIWEBAPI");
                        url += "usuario/" + model.Email + "/-";

                        var responseTask = client.GetAsync(url);
                        responseTask.Wait();
                        var result = responseTask.Result;
                        if (result.IsSuccessStatusCode)
                        {
                            var readTask = result.Content.ReadAsAsync<UsuarioModel>();
                            readTask.Wait();
                            usuario = readTask.Result;

                        }


                    }

                if (usuario.Nombre == "Usuario Inexistente!!")
                {
                    ViewBag.NotValidUser = usuario.Nombre;
                    return View(model);

                }
                usuario.Password = model.Password;

                    using (var client = new HttpClient())
                    {
                        //La uri debe venir del config
                        client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                        var postTask = client.PutAsJsonAsync("usuario", usuario);
                        postTask.Wait();

                        var result = postTask.Result;
                        if (!result.IsSuccessStatusCode)
                        {
                            ViewBag.NotValidUser = "No se pueden guardar los cambios. Inténtelo nuevamente y, si el problema persiste, consulte al administrador del sistema.";
                        }


                    }

                    ViewBag.Changed = true;
                    //return View(model);
                }
            //}
            //else
            //{
                return View(model);
            //}
        }


    }
}