using Softhouse.SigaMobile.BusinessComponent;
using Softhouse.SigaMobile.Entities;
using Softhouse.SigaMobile.Management.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Utils;

namespace Softhouse.SigaMobile.Management.Controllers.api
{
    public class NovedadController : ApiController
    {
        NovedadBC _novedadBC = new NovedadBC();
        UsuarioBC _userBC = new UsuarioBC();
        SucursalBC _sucursalBC = new SucursalBC();
        EmpresaBC _empresaBC = new EmpresaBC();

        static string UrlImage = ConfigurationManager.AppSettings["UrlImage"];
        static string SaveImage = ConfigurationManager.AppSettings["SaveImage"];
        [Route("api/novedades/{usuario}")]
        [HttpGet]
        public IEnumerable<NovedadModel> GetAll(int usuario)
        {
            var empresa = _userBC.GetPorId(usuario).Empresa.Id;
            List<Novedad> lstemp = _novedadBC.GetAllNovedad(null, null, 0, usuario, 0, empresa);
            return MapEntityToModel(lstemp);
        }
        [Route("api/novedades/{usuario}/{empresa}")]
        [HttpGet]
        public IEnumerable<NovedadModel> GetAll(int usuario, int empresa=0)
        {
            List<Novedad> lstemp = _novedadBC.GetAllNovedad(null, null, 0, usuario,0,empresa);
            return MapEntityToModel(lstemp);
        }
        [Route("api/novedades/{sortOrder}/{searchString}/{empresa}/{usuario}/{desde}/{hasta}")]
        [HttpGet]
        public IEnumerable<NovedadModel> BuscarNovedades(string sortOrder, string searchString, int empresa, int usuario, string desde, string hasta)
        {
            if (sortOrder == "all")
                sortOrder = string.Empty;
            if (searchString == "all")
                searchString = string.Empty;
            var fdesde = DateTime.MinValue;
            var fhasta = DateTime.MinValue;
            if (desde != "all")
                DateTime.TryParse(desde, out fdesde);
            if (hasta != "all")
                DateTime.TryParse(hasta, out fhasta);

            List<Novedad> lstemp = _novedadBC.BuscarNovedades(sortOrder, searchString, empresa, usuario, fdesde, fhasta);
            return MapEntityToModel(lstemp);
        }
        private IEnumerable<NovedadModel> MapEntityToModel(List<Novedad> result)
        {
            var novedades = new List<NovedadModel>();

            result.ForEach(x => {
                novedades.Add(MapEntityToModel(x));
            });

            return novedades;
        }

        private NovedadModel MapEntityToModel(Novedad novedad)
        {
            var model = new NovedadModel
            {
                Id = novedad.Id,
                Detalle = novedad.Detalle.Replace("|", Environment.NewLine),
                Imagen = UrlImage + (novedad.Imagen == null ? "defnew.png" : novedad.Imagen),
                FechaDesde = novedad.FechaDesde,
                FechaHasta = novedad.FechaHasta,
                IdDeposito = novedad.IdDeposito,
                Titulo = novedad.Titulo
            };

            if (novedad.Empresa != null)
                model.IdEmpresa = novedad.Empresa.Id;
            if (novedad.Sucursal != null)
                model.IdSucursal = novedad.Sucursal.Id;
            if (novedad.Usuario != null)
                model.IdUsuario = novedad.Usuario.Id;

            return model;
        }

        [Route("api/Novedad/{id}")]
        [HttpGet]
        public NovedadModel GetNovedadById(int id)
        {
            Novedad Novedad = _novedadBC.GetNovedadPorId(id);

            if (Novedad == null)
                throw new HttpResponseException(HttpStatusCode.NotFound);

            return MapEntityToModel(Novedad);
        }

        public IHttpActionResult PostNovedad(NovedadModel novedad)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            //if (novedad.ImageFile != null && novedad.ImageFile.ContentLength > 0)
            //{
            //    string FileName = Path.GetFileNameWithoutExtension(novedad.ImageFile.FileName).Replace(UrlImage, "")
            //        .Replace(" ", "_");

            //    string FileExtension = Path.GetExtension(novedad.ImageFile.FileName);
            //    FileName = DateTime.Now.ToString("yyyyMMdd") + "_" + FileName.Trim() + FileExtension;

            //    novedad.Imagen = FileName;
            //    novedad.ImageFile.SaveAs(SaveImage + FileName);

            //}
            Novedad emp = MapModelToEntity(novedad);
            var response = _novedadBC.GuardarNovedad(emp);
            if (response.IsOk)
            {
                return Ok();
            }
            else
            {
                return InternalServerError(new Exception(response.Message));
            }


        }
        public IHttpActionResult Put(NovedadModel novedad)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");


            if (novedad.Id == 0)
                return BadRequest("Datos Inválidos.");

            //if (novedad.ImageFile != null && novedad.ImageFile.ContentLength > 0)
            //{
            //    string FileName = Path.GetFileNameWithoutExtension(novedad.ImageFile.FileName).Replace(UrlImage, "")
            //        .Replace(" ", "_");
            //    string FileExtension = Path.GetExtension(novedad.ImageFile.FileName);
            //    FileName = DateTime.Now.ToString("yyyyMMdd") + "_" + FileName.Trim() + FileExtension;

            //    var oldImage = novedad.Imagen;
            //    novedad.Imagen = FileName;
            //    novedad.ImageFile.SaveAs(SaveImage + FileName);

            //    try
            //    {
            //        if (!oldImage.ToUpper().Trim().Equals(novedad.Imagen.ToUpper().Trim()))
            //        {
            //            System.IO.File.Delete(SaveImage + oldImage);
            //        }

            //    }
            //    catch
            //    {
            //    }
            //}
            Novedad nov = MapModelToEntity(novedad);
            var response = _novedadBC.GuardarNovedad(nov);
            if (response.IsOk)
            {
                return Ok(novedad);
            }
            else
            {
                return InternalServerError(new Exception(response.Message));
            }


        }
        [Route("api/Novedad/del/{id}")]
        public IHttpActionResult Delete(int id)
        {

            if (id <= 0)
                return BadRequest("No se ha identificado el Novedad.");

            var Novedad = _novedadBC.GetNovedadPorId(id);

            if (Novedad == null)
                throw new HttpResponseException(HttpStatusCode.NotFound);

            Novedad.LowDate = DateTime.Now;

            var response = _novedadBC.GuardarNovedad(Novedad);
            if (response.IsOk)
            {
                return Ok();
            }
            else
            {
                return InternalServerError(new Exception(response.Message));
            }


        }

        private Novedad MapModelToEntity(NovedadModel novedad)
        {
            var retNov = new Novedad
            {
                Id = novedad.Id,
                Titulo = novedad.Titulo,
                Detalle = novedad.Detalle,
                FechaDesde = novedad.FechaDesde,
                FechaHasta = novedad.FechaHasta,
                IdDeposito = novedad.IdDeposito
            };

            if (novedad.Imagen != null) { retNov.Imagen = novedad.Imagen.Replace(UrlImage, "").Replace(" ", "_"); }
            if (novedad.IdUsuario > 0)
                retNov.Usuario = _userBC.GetPorId(novedad.IdUsuario);
            if (novedad.IdEmpresa > 0)
                retNov.Empresa = _empresaBC.GetPorId(novedad.IdEmpresa);
            if (novedad.IdSucursal > 0)
                retNov.Sucursal = _sucursalBC.GetPorId(novedad.IdSucursal);


            return retNov;
        }

        [Route("api/pedido")]
        public IHttpActionResult PedidoAgregado()
        {
            try
            {
                var authorization = Request.Headers.Authorization;
                if (authorization == null || authorization.Scheme != "Bearer"
                    || !ValidateAccess(authorization.Parameter))
                {
                    WriteFile("401 Unauthorized URI " + Request.RequestUri.AbsoluteUri, true);
                    return Unauthorized();
                }
                var request = Request.Content.ReadAsStringAsync().Result;
                WriteFile(request);

                return Ok();

            }
            catch (Exception ex)
            {
                WriteFile(ex.Message,true);
                return InternalServerError(new Exception(ex.Message));
            }
        }

        private static void WriteFile(string request, bool isError=false)
        {
            var path = AspNetUtils.GetSetting("PATH_RESOURCES");
         }

        private bool ValidateAccess(string token)
        {
            var tokenctrl = AspNetUtils.GetSetting("TOKEN_CTRL");
            return token == tokenctrl;

        }
    }
}
