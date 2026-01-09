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
    public class MotivoNoCompraController : ApiController
    {
        MotivoNoCompraBC _motivoBC = new MotivoNoCompraBC();
        [Route("api/MotivoNoCompras/{nombre}/{idEmpresa}")]
        [HttpGet]
        public IEnumerable<MotivoNoCompraModel> GetAllMotivoNoCompras(string nombre, int idEmpresa)
        {
            if (nombre == "-") { nombre = ""; }
            List<MotivoNoCompra> lstemp = _motivoBC.GetAllMotivoNoCompra(nombre, idEmpresa);
            if (idEmpresa > 0 && lstemp.Exists(X => X.Empresa == null)) { return MapEntityToModel(lstemp, idEmpresa); }
            return MapEntityToModel(lstemp);
        }
        [Route("api/MotivoNoCompras")]
        [HttpGet]
        public IEnumerable<MotivoNoCompraModel> GetAll()
        {
            List<MotivoNoCompra> lstemp = _motivoBC.GetAllMotivoNoCompra(null, 0);
            return MapEntityToModel(lstemp);
        }
        [Route("api/MotivoNoCompras/{sortOrder}/{searchString}/{idEmpresa}")]
        [HttpGet]
        public IEnumerable<MotivoNoCompraModel> BuscarMotivoNoCompras(string sortOrder, string searchString, int idEmpresa)
        {
            if (sortOrder == "all")
                sortOrder = string.Empty;
            if (searchString == "all")
                searchString = string.Empty;

            List<MotivoNoCompra> lstemp = _motivoBC.BuscarMotivoNoCompra(sortOrder, searchString, idEmpresa);
            return MapEntityToModel(lstemp);
        }
        private IEnumerable<MotivoNoCompraModel> MapEntityToModel(List<MotivoNoCompra> result, int? idEmpresa = null)
        {
            var MotivoNoCompras = new List<MotivoNoCompraModel>();
            result.ForEach(x =>
            {
                if (idEmpresa.HasValue && idEmpresa.Value > 0)
                {
                    EmpresaBC emp = new EmpresaBC();
                    x.Empresa = emp.GetPorId(idEmpresa.Value);
                }
                MotivoNoCompras.Add(MapEntityToModel(x));
            });
            return MotivoNoCompras;
        }
        private MotivoNoCompraModel MapEntityToModel(MotivoNoCompra MotivoNoCompra)
        {
            return new MotivoNoCompraModel { 
                IdMotivo = MotivoNoCompra.Id,
                Nombre = MotivoNoCompra.Nombre,
                IdEmpresa=MotivoNoCompra.Empresa.Id,
                NombreEmpresa = MotivoNoCompra.Empresa.Nombre

            };
        }

        [Route("api/MotivoNoCompra/{id}")]
        [HttpGet]
        public MotivoNoCompraModel GetMotivoNoCompraById(int id)
        {
            MotivoNoCompra MotivoNoCompra = _motivoBC.GetMotivoNoCompraPorId(id);

            if (MotivoNoCompra == null)
                throw new HttpResponseException(HttpStatusCode.NotFound);

            return MapEntityToModel(MotivoNoCompra);
        }

        [Route("api/GuardarMotivoNoCompra")]
        [HttpPost]
        public IHttpActionResult PostGuardarMotivoNoCompra(MotivoNoCompraModel MotivoNoCompra)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            MotivoNoCompra emp = MapModelToEntity(MotivoNoCompra);
            var response = _motivoBC.GuardarMotivoNoCompra(emp);
            if (response.IsOk)
            {
                return Ok();
            }
            else
            {
                return InternalServerError(new Exception(response.Message));
            }


        }
        public IHttpActionResult Put(MotivoNoCompraModel MotivoNoCompra)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");


            if (MotivoNoCompra.IdMotivo == 0)
                return BadRequest("Datos Inválidos.");

            MotivoNoCompra per = MapModelToEntity(MotivoNoCompra);
            var response = _motivoBC.GuardarMotivoNoCompra(per);
            if (response.IsOk)
            {
                return Ok(MotivoNoCompra);
            }
            else
            {
                return InternalServerError(new Exception(response.Message));
            }


        }
        [Route("api/MotivoNoCompra/del/{id}")]
        public IHttpActionResult Delete(int id)
        {

            if (id <= 0)
                return BadRequest("No se ha identificado el MotivoNoCompra.");

            var MotivoNoCompra = _motivoBC.GetMotivoNoCompraPorId(id);

            if (MotivoNoCompra == null)
                throw new HttpResponseException(HttpStatusCode.NotFound);

            MotivoNoCompra.LowDate = DateTime.Now;

            var response = _motivoBC.GuardarMotivoNoCompra(MotivoNoCompra);
            if (response.IsOk)
            {
                return Ok();
            }
            else
            {
                return InternalServerError(new Exception(response.Message));
            }


        }

        private MotivoNoCompra MapModelToEntity(MotivoNoCompraModel MotivoNoCompra)
        {
            var emp = new EmpresaBC();

            return new MotivoNoCompra
            {
                Id = MotivoNoCompra.IdMotivo,
                Nombre = MotivoNoCompra.Nombre,
                Empresa=emp.GetPorId(MotivoNoCompra.IdEmpresa)
            };
        }
    }
}
