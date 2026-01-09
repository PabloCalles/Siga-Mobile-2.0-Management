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
    public class UsuarioController : ApiController
    {

        UsuarioBC _userBC = new UsuarioBC();
        SucursalBC _sucursalBC = new SucursalBC();
        EmpresaBC _empresaBC = new EmpresaBC();

        [Route("api/usuarios/search/{sortOrder}/{searchString}/{estado}/{idempresa}")]
        [HttpGet]
        public IEnumerable<UsuarioModel> BuscarUsuarios(string sortOrder, string searchString, string estado, int idempresa)
        {
            if (sortOrder == "all")
                sortOrder = string.Empty;
            if (searchString == "all")
                searchString = string.Empty;

            List<Usuario> lstuser = _userBC.BuscarUsuarios(sortOrder, searchString, estado, idempresa);
            return MapEntityToModel(lstuser);
        }
        [Route("api/usuarios/{idempresa}/{idsucursal}/{mail}/{nombre}")]
        [HttpGet]
        public IEnumerable<UsuarioModel> GetAll(int idempresa, int idsucursal, string mail, string nombre)
        {
            List<Usuario> lstemp = _userBC.GetAllUsuarios(idempresa, idsucursal, nombre != "-" ? nombre : "", mail != "-" ? mail : "", "");
            return MapEntityToModel(lstemp);
        }
        [Route("api/usuarios/{idempresa}/{idsucursal}/{estado}")]
        [HttpGet]
        public IEnumerable<UsuarioModel> GetAll(int idempresa, int idsucursal, string estado)
        {
            List<Usuario> lstemp = _userBC.GetAllUsuarios(idempresa, idsucursal, "", "", estado);
            return MapEntityToModel(lstemp);
        }
        [Route("api/usuarios/{idempresa}/{idsucursal}/combo/{estado}")]
        [HttpGet]
        public IEnumerable<NumericValueSelectListItem> GetAllCombo(int idEmpresa, int idSucursal, string estado)
        {
            return _userBC.GetAllCombo(idEmpresa, idSucursal, estado);
        }

        [Route("api/usuario/{mail}/{pass}")]
        [HttpGet]
        public UsuarioModel ValidarUsuario(string mail, string pass)
        {
            if (pass == "-")
            {
                return GetUsuarioPorEmail(mail);
            }
            else
            {
                pass = UtilUI.UnicodeToString(pass);
                pass = CryptoHelper.EncryptKeyValue(pass);

                Usuario user = _userBC.ValidarUsuario(mail, pass);
                if (user.Nombre == "Usuario Inexistente!!")
                {
                    return new UsuarioModel { Nombre = "Usuario Inexistente!!" };
                }
                var usuario= MapEntityToModel(user);

                return usuario;
            }
        }

        public UsuarioModel GetUsuarioPorEmail(string email)
        {
            Usuario user = _userBC.GetUsuarioPorEmail(email);
            if (user.Nombre == "Usuario Inexistente!!")
            {
                return new UsuarioModel { Nombre = "Usuario Inexistente!!" };
            }
            return MapEntityToModel(user);
        }

        [Route("api/validusuario/{data}")]
        [HttpGet]
        public UsuarioModel ValidUsuario(string data)
        {
            JsonSerializerSettings set = new JsonSerializerSettings();
            set.NullValueHandling = NullValueHandling.Ignore;
            set.DefaultValueHandling = DefaultValueHandling.Ignore;
            set.DateFormatHandling = DateFormatHandling.MicrosoftDateFormat;
            

            CredencialModel credencial = JsonConvert.DeserializeObject<CredencialModel>(data, set);
            Usuario user = _userBC.ValidarUsuario(credencial.Email, credencial.Password);
            if (user.Nombre == "Usuario Inexistente!!")
            {
                return new UsuarioModel { Nombre = "Usuario Inexistente!!" };
            }
            return MapEntityToModel(user);
        }
        [Route("api/suggestion/{nombre}/{mail}/{text}")]
        [HttpGet]
        public Response SuggestionUsuario(string nombre, string mail, string text)
        {
            text = text.Replace("|", "<br>");
            return MailBC.SuggestionUsuario(nombre, mail, text);
        }
        [Route("api/usuario/{id}")]
        [HttpGet]
        public UsuarioModel GetUsuarioById(int id)
        {
            var Usuario = _userBC.GetPorId(id);

            if (Usuario == null)
                throw new HttpResponseException(HttpStatusCode.NotFound);

            return MapEntityToModel(Usuario);
        }


        [Route("api/usuario/del/{id}")]
        public IHttpActionResult Delete(int id)
        {

            if (id <= 0)
                return BadRequest("No se ha identificado al usuario.");

            var usuario = _userBC.GetPorId(id);

            if (usuario == null)
                throw new HttpResponseException(HttpStatusCode.NotFound);

            usuario.LowDate = DateTime.Now;

            var response = _userBC.GuardarUsuario(usuario);
            if (response.IsOk)
            {
                return Ok();
            }
            else
            {
                return InternalServerError(new Exception(response.Message));
            }
        }
        [Route("api/usuario/permisos")]
        [HttpPost]
        public IHttpActionResult PostPermisosxUsuario(PermisoxUsuarioRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            int id = Convert.ToInt32(request.IdUsuario);

            var usuario = _userBC.GetPorId(id);

            if (request.Permisos == null)
            {
                return Ok();
            }


            if (usuario == null)
                throw new HttpResponseException(HttpStatusCode.NotFound);

            usuario.Permisos = new List<PermisoxUsuario>();
            var response = _userBC.GuardarUsuario(usuario);

            var isOk = response.IsOk;
            if (!isOk)
            {
                return InternalServerError(new Exception(response.Message));
            }

            List<PermisoxUsuario> lst = MapModelToEntity(request.Permisos).ToList();
            lst.ForEach(x =>
            {
                response = _userBC.GuardarPermisoxUsuario(x);
                isOk = response.IsOk;

                if (!isOk)
                {
                    return;
                }
            }
            );



            if (isOk)
            {

                return Ok();
            }
            else
            {
                return InternalServerError(new Exception(response.Message));
            }


        }

        private IEnumerable<UsuarioModel> MapEntityToModel(List<Usuario> result)
        {
            var Usuarios = new List<UsuarioModel>();

            result.ForEach(x =>
            {
                Usuarios.Add(MapEntityToModel(x));
            });

            return Usuarios;
        }

        private UsuarioModel MapEntityToModel(Usuario Usuario)
        {
            var user =  new UsuarioModel
            {
                Id = Usuario.Id,
                Nombre = Usuario.Nombre,
                IdEmpresa = Usuario.Empresa.Id,
                NombreEmpresa = Usuario.Empresa.Nombre,
                Perfil = Usuario.Empresa.Perfil,
                IdSucursal = Usuario.Sucursal != null ? Usuario.Sucursal.Id : 0,
                NombreSucursal = Usuario.Sucursal != null ? Usuario.Sucursal.Nombre : "",
                CodigoInternoSucursal = Usuario.Sucursal != null ? Usuario.Sucursal.CodigoInterno : 0,
                Email = Usuario.Email,
                Password = Usuario.Password,
                IsFirstAccess = Usuario.IsFirstAccess,
                Estado = Usuario.Estado,
                UrlApi = Usuario.Empresa.UrlApi,
                IsSuperUser = Usuario.IsSuperUser || (Usuario.Empresa.EmailSuperUser == Usuario.Email &&
                Usuario.Empresa.PassSuperUser == Usuario.Password),
                NroVendedor = string.IsNullOrEmpty(Usuario.NroVendedor) ? "" : Usuario.NroVendedor,
                IdLista = Usuario.IdLista >= 0 ? Usuario.IdLista : Usuario.Empresa.IdLista >= 0 ? Usuario.Empresa.IdLista:-1,
                IdZona = Usuario.IdZona,
                Permisos = MapEntityToModel(Usuario.Permisos, Usuario.Id),
                ExtendedWorkDay = Usuario.ExtendedWorkDay,
            };
            user.OpenWorkDay = MapEntityToModel(_userBC.GetOpenWorkDay(user.Id));
            return user;
        }

        private JornadaLaboralModel MapEntityToModel(JornadaLaboral jl)
        {
            if (jl == null) { return null; }


            return new JornadaLaboralModel
            {
                CantidadNoCompra = jl.CantidadNoCompra,
                CantidadPedido= jl.CantidadPedido,
                CantidadRecibo= jl.CantidadRecibo,
                CodigoVendedor = jl.CodigoVendedor,
                CodigoZona = jl.CodigoZona,
                FechaApertura = jl.FechaApertura,
                FechaCierre = jl.FechaCierre,
                Id = jl.Id,
                IdEmpresa = jl.Empresa.Id,
                IdUsuario= jl.Usuario.Id,
                MontoApertura= jl.MontoApertura,
                TotalPedido= jl.TotalPedido,
                TotalRecibo = jl.TotalRecibo

            };
        }

        private IList<PermisoxUsuarioModel> MapEntityToModel(IList<PermisoxUsuario> permisos, int idUsuario)
        {
            var lstPermisos = new List<PermisoxUsuarioModel>();
            permisos.ToList().ForEach(x => {
                lstPermisos.Add(MapEntityToModel(x.Permiso, idUsuario));
            });
            //var allPermisos = _userBC.GetAllPermiso("", 0);
            //allPermisos.ToList().ForEach(x => {
            //    lstPermisos.Add(MapEntityToModel(x, idUsuario));
            //});
            //permisos.ToList().ForEach(x => {
            //    for (int c = 0; c < lstPermisos.Count(); c++)
            //    {
            //        if (lstPermisos[c].IdPermiso == x.Permiso.Id)
            //        {
            //            lstPermisos[c].Id = x.Id;
            //            lstPermisos[c].IdUsuario = x.Usuario.Id;
            //            lstPermisos[c].IsAwarded = true;
            //        }
            //    }

            //});
            return lstPermisos;
        }

        private PermisoxUsuarioModel MapEntityToModel(Permiso permiso, int idUsuario)
        {
            return new PermisoxUsuarioModel
            {
                Id = 0,
                IdPermiso = permiso.Id,
                IdUsuario = idUsuario,
                NombrePermiso = permiso.Nombre,
                IsAwarded = true
            };
        }

        private PermisoxUsuarioModel MapEntityToModel(PermisoxUsuario permiso)
        {
            return new PermisoxUsuarioModel {
                Id = permiso.Id,
                IdPermiso = permiso.Permiso.Id,
                IdUsuario = permiso.Usuario.Id,
                NombrePermiso = permiso.Permiso.Nombre
            };
        }



        private IList<PermisoxUsuario> MapModelToEntity(IList<PermisoxUsuarioModel> permisos)
        {
            var result = new List<PermisoxUsuario>();
            if (permisos !=null)
            {
                permisos.ToList().ForEach(x =>
                 {
                     result.Add(MapModelToEntity(x));
                 });

            }
            return result;
        }

        private Usuario MapModelToEntity(UsuarioModel usuario)
        {
            var emp = _empresaBC.GetPorId(usuario.IdEmpresa);
            var suc = _sucursalBC.GetPorId(usuario.IdSucursal);
            return new Usuario
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre,
                Empresa = emp,
                Sucursal = suc,
                Email = usuario.Email,
                Password = usuario.Password,
                IsFirstAccess = usuario.IsFirstAccess,
                IsSuperUser = usuario.IsSuperUser,
                Estado = usuario.Estado,
                NroVendedor = string.IsNullOrEmpty(usuario.NroVendedor) ? "" : usuario.NroVendedor,
                IdLista = usuario.IdLista > 0 ? usuario.IdLista : emp.IdLista,
                IdZona = usuario.IdZona,
                Permisos = MapModelToEntity(usuario.Permisos),
                ExtendedWorkDay = usuario.ExtendedWorkDay

            };
        }


        private PermisoxUsuario MapModelToEntity(PermisoxUsuarioModel model)
        {
            var permiso = _userBC.GetPermisoPorId(model.IdPermiso);
            var usuario = _userBC.GetPorId(model.IdUsuario);
            return new PermisoxUsuario
            {
                Id = model.Id,
                Usuario = usuario,
                Permiso = permiso,
                CreateDate = DateTime.Now
            };
        }

        public IHttpActionResult Put(UsuarioModel usuario)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");


            if (usuario.Id == 0)
                return BadRequest("Datos Inválidos.");

            usuario.Password = CryptoHelper.EncryptKeyValue(usuario.Password);
            Usuario user = MapModelToEntity(usuario);
            Usuario existuser = _userBC.GetPorId(usuario.Id);
            user.CreateDate = existuser.CreateDate;
            //user.Permisos = new List<PermisoxUsuario>();
            existuser.Permisos.ToList().ForEach(x =>
            {
                if (user.Permisos.ToList().Exists(c => c.Usuario.Id == x.Usuario.Id
                 && c.Permiso.Id == x.Permiso.Id))
                {
                    user.Permisos.First(c => c.Usuario.Id == x.Usuario.Id
                && c.Permiso.Id == x.Permiso.Id).CreateDate = x.CreateDate;

                }
                else
                {
                    _userBC.EliminarPermisoxUsuario(x.Id);
                }
            });

            var response = _userBC.GuardarUsuario(user);
            if (response.IsOk)
            {
                return Ok();
            }
            else
            {
                return InternalServerError(new Exception(response.Message));
            }


        }

       public IHttpActionResult PostUsuario(UsuarioModel usuario)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            usuario.Password = CryptoHelper.EncryptKeyValue(usuario.Password);
            Usuario user = MapModelToEntity(usuario);
            var response = _userBC.GuardarUsuario(user);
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
