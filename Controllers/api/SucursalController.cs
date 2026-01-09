using Softhouse.SigaMobile.BusinessComponent;
using Softhouse.SigaMobile.Entities;
using Softhouse.SigaMobile.Management.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Softhouse.SigaMobile.Management.Controllers.api
{
    public class SucursalController : ApiController
    {

        SucursalBC _sucursalBC = new SucursalBC();
        EmpresaBC _empresaBC = new EmpresaBC();
        [Route("api/empresas/{idempresa}/sucursales/{nombre}/{estado}")]
        [HttpGet]
        public IEnumerable<SucursalModel> GetAll(int idempresa, string nombre = "", string estado = "")
        {
            List<Sucursal> lstemp = _sucursalBC.GetAllSucursales(nombre, idempresa, estado);
            return MapEntityToModel(lstemp);
        }
        [Route("api/empresas/{idempresa}/sucursales/{estado}")]
        [HttpGet]
        public IEnumerable<SucursalModel> GetAll(int idempresa, string estado)
        {
            List<Sucursal> lstemp = _sucursalBC.GetAllSucursales(null, idempresa, estado);
            return MapEntityToModel(lstemp);
        }
        [Route("api/sucursales/{idempresa}/combo/{estado}")]
        [HttpGet]
        public IEnumerable<NumericValueSelectListItem> GetAllCombo(int idEmpresa, string estado)
        {
            return _sucursalBC.GetAllCombo(idEmpresa, estado);
        }
        [Route("api/sucursales/{idempresa}/siga/{estado}")]
        [HttpGet]
        public IEnumerable<NumericValueSelectListItem> GetAllComboSiga(int idEmpresa, string estado)
        {
            return _sucursalBC.GetAllComboSiga(idEmpresa, estado);
        }
        private IEnumerable<SucursalModel> MapEntityToModel(List<Sucursal> result)
        {
            var Sucursals = new List<SucursalModel>();

            result.ForEach(x => {
                Sucursals.Add(MapEntityToModel(x));
            });

            return Sucursals;
        }

        private SucursalModel MapEntityToModel(Sucursal Sucursal)
        {
            return new SucursalModel { 
                Id = Sucursal.Id,
                Nombre = Sucursal.Nombre,
                IdEmpresa = Sucursal.Empresa.Id,
                CodigoInterno = Sucursal.CodigoInterno,
                Estado = Sucursal.Estado,
                IsEnabled = Sucursal.Estado == Enums.EstadoEntidad.Aceptado
            };
        }

        [Route("api/sucursal/{id}")]
        [HttpGet]
        public SucursalModel GetSucursalById(int id)
        {

            var sucursal = _sucursalBC.GetPorId(id);

            if (sucursal == null)
                throw new HttpResponseException(HttpStatusCode.NotFound);

            return MapEntityToModel(sucursal);
        }
        [Route("api/sucursal/siga/{idempresa}/{id}")]
        [HttpGet]
        public SucursalModel GetSucursalByIdInterno(int idempresa, int id)
        {

            Sucursal sucursal = _sucursalBC.GetPorIdInterno(idempresa, id);

            if (sucursal == null)
                throw new HttpResponseException(HttpStatusCode.NotFound);

            return MapEntityToModel(sucursal);
        }
        public IHttpActionResult PostSucursal(SucursalModel sucursal)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            Sucursal suc = MapModelToEntity(sucursal);
            var response = _sucursalBC.GuardarSucursal(suc);
            if (response.IsOk)
            {
                return Ok(HttpStatusCode.OK);
            }
            else
            {
                return InternalServerError(new Exception(response.Message));
            }


        }
        public IHttpActionResult Put(SucursalModel sucursal)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");


            if (sucursal.Id == 0)
                return BadRequest("Datos Inválidos.");

            Sucursal suc = MapModelToEntity(sucursal);
            Sucursal existsuc = _sucursalBC.GetPorId(sucursal.Id);
            suc.CreateDate = existsuc.CreateDate;
  
            var response = _sucursalBC.GuardarSucursal(suc);
            if (response.IsOk)
            {
                return Ok(sucursal);
            }
            else
            {
                return InternalServerError(new Exception(response.Message));
            }


        }


        public IHttpActionResult Delete(int id)
        {

            if (id <= 0)
                return BadRequest("No se ha identificado la sucursal.");

            var sucursal = _sucursalBC.GetPorId(id);

            if (sucursal == null)
                throw new HttpResponseException(HttpStatusCode.NotFound);

            sucursal.LowDate = DateTime.Now;

            var response = _sucursalBC.GuardarSucursal(sucursal);
            if (response.IsOk)
            {
                return Ok();
            }
            else
            {
                return InternalServerError(new Exception(response.Message));
            }


        }

        private Sucursal MapModelToEntity(SucursalModel sucursal)
        {
            Empresa existemp = _empresaBC.GetPorId(sucursal.IdEmpresa);
            return new Sucursal
            {
                Id = sucursal.Id,
                Nombre = sucursal.Nombre,
                Empresa = existemp,
                CodigoInterno = sucursal.CodigoInterno,
                Estado = sucursal.Estado
            };
        }
    }
}
