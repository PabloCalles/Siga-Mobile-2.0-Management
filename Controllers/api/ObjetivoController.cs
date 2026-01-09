using Newtonsoft.Json;
using Softhouse.SigaMobile.BusinessComponent;
using Softhouse.SigaMobile.Entities;
using Softhouse.SigaMobile.Management.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Utils;

namespace Softhouse.SigaMobile.Management.Controllers.api
{
    public class ObjetivoController : ApiController
    {

        ObjetivoxSucursalBC _objetivoBC = new ObjetivoxSucursalBC();
        SucursalBC _sucursalBC = new SucursalBC();
        EmpresaBC _empresaBC = new EmpresaBC();

        [Route("api/objetivos/search/{sortOrder}/{searchString}/{idempresa}/{idsucursal}/{idzona}/{idvendedor}/{iddepartamento}/{tipo}/{mes}/{anio}")]
        [HttpGet]
        public IEnumerable<ObjetivoxSucursalModel> BuscarObjetivoxSucursales(string sortOrder = "", string searchString = ""
            , int idempresa = 0, int idsucursal = 0, int idzona = 0, int idvendedor = 0, int iddepartamento = 0
            , int tipo = 0, int mes = 0, int anio = 0)
        {
            if (sortOrder == "all" || sortOrder == "-")
                sortOrder = string.Empty;
            if (searchString == "all" || searchString == "-")
                searchString = string.Empty;

            List<ObjetivoxSucursal> lstobjetivo = _objetivoBC.BuscarObjetivoxSucursales(sortOrder, searchString
                , idempresa, idsucursal, idzona, idvendedor, iddepartamento, tipo, mes, anio);
            return MapEntityToModel(lstobjetivo);
        }
        [Route("api/objetivos/{idempresa}/{idsucursal}/{mes}/{anio}")]
        [HttpGet]
        public IEnumerable<ObjetivoxSucursalModel> GetAll(int idempresa, int idsucursal, int mes, int anio)
        {
            List<ObjetivoxSucursal> lstemp = _objetivoBC.GetAllObjetivoxSucursales(idempresa, idsucursal, mes, anio);
            return MapEntityToModel(lstemp);
        }
        private IEnumerable<ObjetivoxSucursalModel> MapEntityToModel(List<ObjetivoxSucursal> result)
        {
            var objetivos = new List<ObjetivoxSucursalModel>();

            result.ForEach(x =>
            {
                objetivos.Add(MapEntityToModel(x));
            });

            return objetivos;
        }
        private ObjetivoxSucursalModel MapEntityToModel(ObjetivoxSucursal objetivo)
        {
            return new ObjetivoxSucursalModel
            {
                Id = objetivo.Id,
                Mes = objetivo.Mes,
                Anio = objetivo.Anio,
                IdEmpresa = objetivo.Empresa.Id,
                Valor = objetivo.Tipo == Enums.TipoObjetivoxSucursal.PorImporte ?
                "$ " + AspNetUtils.ToStringDecimal(objetivo.Objetivo, false, "es-AR", 2) : 
                ((int)objetivo.Objetivo).ToString(),
                IdSucursal = objetivo.Sucursal != null ? objetivo.Sucursal.Id : 0,
                NombreSucursal = objetivo.Sucursal != null ? objetivo.Sucursal.Nombre:"",
                IdDepartamento = objetivo.IdDepartamento,
                IdVendedor = objetivo.IdVendedor,
                IdZona = objetivo.IdZona,
                Tipo = objetivo.Tipo,

            };
        }
        [Route("api/objetivo/{id}")]
        [HttpGet]
        public ObjetivoxSucursalModel GetObjetivoById(int id)
        {
            var Usuario = _objetivoBC.GetPorId(id);

            if (Usuario == null)
                throw new HttpResponseException(HttpStatusCode.NotFound);

            return MapEntityToModel(Usuario);
        }
        [Route("api/objetivo/del/{id}")]
        public IHttpActionResult Delete(int id)
        {

            if (id <= 0)
                return BadRequest("No se ha identificado el objetivo.");

            var objetivo = _objetivoBC.GetPorId(id);

            if (objetivo == null)
                throw new HttpResponseException(HttpStatusCode.NotFound);

            objetivo.LowDate = DateTime.Now;

            var response = _objetivoBC.GuardarObjetivoxSucursal(objetivo);
            if (response.IsOk)
            {
                return Ok();
            }
            else
            {
                return InternalServerError(new Exception(response.Message));
            }
        }
        private ObjetivoxSucursal MapModelToEntity(ObjetivoxSucursalModel objetivo)
        {
            var suc = _sucursalBC.GetPorId(objetivo.IdSucursal);
            var emp = _empresaBC.GetPorId(objetivo.IdEmpresa);
            return new ObjetivoxSucursal
            {
                Id = objetivo.Id,
                Mes = objetivo.Mes,
                Anio = objetivo.Anio,
                Objetivo = AspNetUtils.StringToDecimal(objetivo.Valor),
                Sucursal = suc,
                Empresa = emp,
                IdDepartamento=objetivo.IdDepartamento,
                IdVendedor=objetivo.IdVendedor,
                IdZona=objetivo.IdZona,
                Tipo = objetivo.Tipo
            };
        }
        public IHttpActionResult Put(ObjetivoxSucursalModel objetivo)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");


            if (objetivo.Id == 0)
                return BadRequest("Datos Inválidos.");

            ObjetivoxSucursal objxsuc = MapModelToEntity(objetivo);
            ObjetivoxSucursal existuser = _objetivoBC.GetPorId(objetivo.Id);
            objxsuc.CreateDate = existuser.CreateDate;
            //user.Permisos = new List<PermisoxUsuario>();
  
            var response = _objetivoBC.GuardarObjetivoxSucursal(objxsuc);
            if (response.IsOk)
            {
                return Ok();
            }
            else
            {
                return InternalServerError(new Exception(response.Message));
            }


        }
       public IHttpActionResult PostObjetivo(ObjetivoxSucursalModel objetivo)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            ObjetivoxSucursal objxsuc = MapModelToEntity(objetivo);
            var response = _objetivoBC.GuardarObjetivoxSucursal(objxsuc);
            if (response.IsOk)
            {
                return Ok();
            }
            else
            {
                return InternalServerError(new Exception(response.Message));
            }


        }
    }
}
