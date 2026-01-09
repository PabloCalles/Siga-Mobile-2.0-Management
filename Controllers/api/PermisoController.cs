using Microsoft.Ajax.Utilities;
using MySqlX.XDevAPI.Common;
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
    public class PermisoController : ApiController
    {
        UsuarioBC _userBC = new UsuarioBC();
        [Route("permisos/{nombre}/{idUsuario}")]
        [HttpGet]
        public IEnumerable<PermisoModel> GetAllPermisos(string nombre, int idUsuario)
        {
            List<Permiso> lstemp = _userBC.GetAllPermiso(nombre, idUsuario);
            return MapEntityToModel(lstemp);
        }
        [Route("api/permisos")]
        [HttpGet]
        public IEnumerable<PermisoModel> GetAll()
        {
            List<Permiso> lstemp = _userBC.GetAllPermiso(null, 0);
            return MapEntityToModel(lstemp);
        }
        [Route("api/permisos/{sortOrder}/{searchString}")]
        [HttpGet]
        public IEnumerable<PermisoModel> BuscarPermisos(string sortOrder, string searchString)
        {
            if (sortOrder == "all")
                sortOrder = string.Empty;
            if (searchString == "all")
                searchString = string.Empty;

            List<Permiso> lstemp = _userBC.BuscarPermisos(sortOrder, searchString);
            return MapEntityToModel(lstemp);
        }

        [Route("api/modulos/{sortOrder}/{searchString}")]
        [HttpGet]
        public IEnumerable<ModuloPermisoModel> GetModulosPermisos(string sortOrder, string searchString)
        {
            if (sortOrder == "all" || sortOrder == "-")
                sortOrder = string.Empty;
            if (searchString == "all" || searchString == "-")
                searchString = string.Empty;

            List<ModuloPermiso> lstmod = _userBC.GetAllModuloPermiso(sortOrder, searchString);
            if(lstmod!=null && lstmod.Count > 0)
            {
                lstmod.ForEach(x=>
                {
                    if (x.Permisos != null && x.Permisos.Count>0)
                    {
                        x.Permisos.ForEach(p =>
                        {
                            if (p.Modulo == null)
                            {
                                p.Modulo = _userBC.GetModuloPermisoPorPermiso(p.Id);
                            }
                        });
                    }
                });
            }
            return MapEntityToModel(lstmod);
        }


        [Route("api/permiso/{id}")]
        [HttpGet]
        public PermisoModel GetPermisoById(int id)
        {
            Permiso permiso = _userBC.GetPermisoPorId(id);

            if (permiso == null)
                throw new HttpResponseException(HttpStatusCode.NotFound);

            return MapEntityToModel(permiso);
        }

        public IHttpActionResult PostPermiso(PermisoModel permiso)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            Permiso emp = MapModelToEntity(permiso);
            var response = _userBC.GuardarPermiso(emp);
            if (response.IsOk)
            {
                return Ok();
            }
            else
            {
                return InternalServerError(new Exception(response.Message));
            }


        }
        public IHttpActionResult Put(PermisoModel permiso)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");


            if (permiso.Id == 0)
                return BadRequest("Datos Inválidos.");

            Permiso per = MapModelToEntity(permiso);
            var response = _userBC.GuardarPermiso(per);
            if (response.IsOk)
            {
                return Ok(permiso);
            }
            else
            {
                return InternalServerError(new Exception(response.Message));
            }


        }
        [Route("api/permiso/del/{id}")]
        public IHttpActionResult Delete(int id)
        {

            if (id <= 0)
                return BadRequest("No se ha identificado el permiso.");

            var permiso = _userBC.GetPermisoPorId(id);

            if (permiso == null)
                throw new HttpResponseException(HttpStatusCode.NotFound);

            permiso.LowDate = DateTime.Now;

            var response = _userBC.GuardarPermiso(permiso);
            if (response.IsOk)
            {
                return Ok();
            }
            else
            {
                return InternalServerError(new Exception(response.Message));
            }


        }

        private IEnumerable<ModuloPermisoModel> MapEntityToModel(List<ModuloPermiso> modulos)
        {
            var model = new List<ModuloPermisoModel>();

            modulos.ForEach(x => {
                model.Add(MapEntityToModel(x));
            });

            return model;
        }

        private ModuloPermisoModel MapEntityToModel(ModuloPermiso modulo)
        {
            return new ModuloPermisoModel
            {
                Id = modulo.Id,
                NombreModulo = modulo.Nombre,
                Permisos = MapEntityToModel(modulo.Permisos.ToList()).ToList(),
            };
        }

        private IEnumerable<PermisoModel> MapEntityToModel(List<Permiso> result)
        {
            var Permisos = new List<PermisoModel>();

            result.ForEach(x => {
                Permisos.Add(MapEntityToModel(x));
            });

            return Permisos;
        }
        private PermisoModel MapEntityToModel(Permiso permiso)
        {
            return new PermisoModel
            {
                Id = permiso.Id,
                Nombre = permiso.Nombre,
                IdModulo = permiso.Modulo.Id
            };
        }
        private Permiso MapModelToEntity(PermisoModel permiso)
        {
            ModuloPermiso modulo = _userBC.GetModuloPermisoPorId(permiso.IdModulo);
            return new Permiso
            {
                Id = permiso.Id,
                Nombre = permiso.Nombre,
                Modulo = modulo
            };
        }
    }
}
