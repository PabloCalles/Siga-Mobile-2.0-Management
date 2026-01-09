using Newtonsoft.Json;
using Softhouse.SigaMobile.BusinessComponent;
using Softhouse.SigaMobile.DataAccessComponents;
using Softhouse.SigaMobile.Entities;
using Softhouse.SigaMobile.Management.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Http;
//using System.Windows.Shapes;
using Utils;

namespace Softhouse.SigaMobile.Management.Controllers.api
{
    public class TareaController : ApiController
    {

        TareaxUsuarioBC _tareaBC = new TareaxUsuarioBC();
        RecurrenciaTareaxUsuarioBC _recurrenciaBC = new RecurrenciaTareaxUsuarioBC();
        UsuarioBC _userBC = new UsuarioBC();
        SucursalBC _sucursalBC = new SucursalBC();
        EmpresaBC _empresaBC = new EmpresaBC();

        [Route("api/tareas/search/{sortOrder}/{searchString}/{idempresa}/{idsucursal}/{idusuario}/{estado}")]
        [HttpGet]
        public IEnumerable<TareaxUsuarioModel> BuscarTareas(string sortOrder, string searchString, string idempresa, string idsucursal, string idusuario, string estado = "0")
        {
            if (sortOrder == "all")
                sortOrder = string.Empty;
            if (searchString == "all")
                searchString = string.Empty;

            List<TareaxUsuario> lsttask = _tareaBC.BuscarTareaxUsuarios(sortOrder, searchString, idempresa, idsucursal, idusuario, estado);
            return MapEntityToModel(lsttask);
        }
        [Route("api/tareas/app/{idusuario}/{idsucursal}/{idempresa}/{fecha}/{estado}")]
        [HttpGet]
        public IEnumerable<TareaxUsuarioModel> GetTareasDiarias(string idusuario, string idsucursal, string idempresa, string fecha, string estado = "0")
        {
            if (idusuario == "-") { idusuario = ""; }
            if (idsucursal == "-") { idsucursal = ""; }
            if (idempresa == "-") { idempresa = ""; }
            if (fecha == "-") { fecha = ""; }

            List<TareaxUsuarioResponse> lsttask = _tareaBC.GetTareasDiarias(idusuario, idsucursal, idempresa, fecha, estado);
            return MapEntityToModel(lsttask);
        }
        [Route("api/tareas/upload")]
        [HttpPost]
        public IHttpActionResult Upload()
        {
            var pathResourses = AspNetUtils.GetSetting("PATH_RESOURCES");
            var resp = new Response();
            HttpPostedFile postedFile;
            string fileName = "";
            bool recurrente = false;
            string path = "";

            try
            {
                var httpRequest = HttpContext.Current.Request;
                if (httpRequest.Files.Count > 0)
                {
                    foreach (string file in httpRequest.Files)
                    {
                        postedFile = httpRequest.Files[file];
                        fileName = postedFile.FileName.Split('\\').LastOrDefault().Split('/').LastOrDefault();
                        //recurrente = fileName.Length > 26;
                        //20230719203510000000930001.jpg

                        int.TryParse(fileName.Substring(14, 8), out int idtarea);

                        var tarea = _tareaBC.GetPorId(idtarea);
                        var model = MapEntityToModel(tarea);
                        recurrente = model.Recurrente;
                        int idempresa = model.IdEmpresa;

                        //int.TryParse(fileName.Substring(30, 4), out int idempresa);

                        path = AspNetUtils.GetSetting("UrlImageTask") + System.IO.Path.DirectorySeparatorChar
                            + idempresa.ToString() + System.IO.Path.DirectorySeparatorChar + idtarea.ToString();

                        if (recurrente)
                        {
                            int.TryParse(fileName.Substring(22, 8), out int id);
                            path += System.IO.Path.DirectorySeparatorChar + "Recurrence"
                                + System.IO.Path.DirectorySeparatorChar + id.ToString();
                        }
                        var filePath = path + System.IO.Path.DirectorySeparatorChar + fileName;

                        if (!Directory.Exists(path))
                        {
                            Directory.CreateDirectory(path);
                        }

                        postedFile.SaveAs(filePath);
                        resp.IsOk = true;
                        resp.Message = "Upload " + filePath;

                    }
                }
            }
            catch (Exception ex)
            {
                resp.IsOk = false;
                resp.Message = ex.Message;
                resp.Source = ex.Source;
                if (!string.IsNullOrEmpty(ex.StackTrace)) { resp.StackTrace = ex.StackTrace; }
            }

            if (resp.IsOk)
            {
                string patronBusqueda = "Error_*.txt";
                UtilBC.DeleteFileLog(pathResourses, patronBusqueda);
                return Json(resp);
            }
            else
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("==================================================================");
                sb.AppendLine("ERROR EN:" + resp.Source);
                sb.AppendLine("ERROR DESCRPCION:" + resp.Message);
                sb.AppendLine("ERROR DESCRPCION:" + resp.StackTrace);
                sb.AppendLine("URL : api/tareas/upload");
                sb.AppendLine("fileName : " + fileName);
                sb.AppendLine("recurrente : " + recurrente);
                sb.AppendLine("path : " + path);
                sb.AppendLine("==================================================================");
                sb.AppendLine("");

                var strReq = "";
                strReq = sb.ToString();

                var filename = pathResourses + "Error_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".txt";
                if (File.Exists(filename))
                    File.Delete(filename);

                UtilDAC.WriteAllText(filename, strReq);
                string patronBusqueda = "Error_*.txt";
                UtilBC.DeleteFileLog(pathResourses, patronBusqueda);
                return InternalServerError(new Exception(resp.Message));
            }

        }
        [Route("api/tareas/app")]
        [HttpPost]
        public IHttpActionResult PostTareasApp(List<TareaxUsuarioModel> tareas)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            var resp = new Response();
            foreach (TareaxUsuarioModel task in tareas)
            {
                if (task.Recurrente)
                {
                    var model = new RecurrenciaTareaxUsuarioModel();
                    if (task.Id > 0)
                    {
                        model = GetTareaRecurrenteById(task.Id);
                    }
                    else
                    {
                        model.Fecha = task.Fecha;
                        model.IdTarea = task.IdTarea;
                    }
                    model.Estado = task.Estado;
                    model.ObservacionUsuario = task.ObservacionUsuario;
                    var recurrencia = MapModelToEntity(model);
                    resp = _recurrenciaBC.GuardarRecurrenciaTareaxUsuario(recurrencia);
                    if(!resp.IsOk)
                    {
                       break;
                    }
                    //if (task.Photos.Count > 0)
                    //{
                    //    _recurrenciaBC.SetImagenes(resp.Id, task.Photos.Select(x=> x.ImagePath).ToList());
                    //}

                    //Creamos la Recurrencia para el dia Siguiente
                    if (!_recurrenciaBC.Existe(task.Estado, model.IdTarea, recurrencia.Fecha.Value.AddDays(1)))
                    {
                        recurrencia.Id = 0;
                        recurrencia.Estado = Enums.EstadoTareaUsuario.Pendiente;
                        recurrencia.Fecha = recurrencia.Fecha.Value.AddDays(1);
                        recurrencia.ObservacionUsuario = string.Empty;
                        resp = _recurrenciaBC.GuardarRecurrenciaTareaxUsuario(recurrencia);
                        if (!resp.IsOk)
                        {
                            break;
                        }
                    }
                }
                else
                {
                    var model = GetTareaById(task.IdTarea);
                    model.Estado = task.Estado;
                    model.ObservacionUsuario = task.ObservacionUsuario;
                    var tarea = MapModelToEntity(model);
                    resp = _tareaBC.GuardarTareaxUsuario(tarea);
                    if (!resp.IsOk)
                    {
                        break;
                    }
                    //if (task.Photos.Count > 0)
                    //{
                    //    _tareaBC.SetImagenes(resp.Id, task.Photos.Select(x => x.ImagePath).ToList());
                    //}
                }

            }

            if (resp.IsOk)
            {
                return Json(resp);
            }
            else
            {
                return InternalServerError(new Exception(resp.Message));
            }

        }
        public IEnumerable<NumericValueSelectListItem> GetAllCombo(int idEmpresa, int idsucursal, string estado)
        {
            return _userBC.GetAllCombo(idEmpresa, idsucursal, estado);
        }
        private IEnumerable<TareaxUsuarioModel> MapEntityToModel(List<TareaxUsuario> result)
        {
            var Usuarios = new List<TareaxUsuarioModel>();

            result.ForEach(x =>
            {
                Usuarios.Add(MapEntityToModel(x));
            });

            return Usuarios;
        }
        private IEnumerable<TareaxUsuarioModel> MapEntityToModel(List<TareaxUsuarioResponse> result)
        {
            var Usuarios = new List<TareaxUsuarioModel>();

            result.ForEach(x =>
            {
                Usuarios.Add(MapEntityToModel(x));
            });

            return Usuarios;
        }
        private TareaxUsuarioModel MapEntityToModel(TareaxUsuario tarea)
        {
            var idSucursal = 0;
            if (tarea.Usuario.Sucursal != null)
                idSucursal = tarea.Usuario.Sucursal.Id;

            var idempresa = 0;
            if (tarea.Usuario.Empresa != null)
                idempresa = tarea.Usuario.Empresa.Id;


            if ((int)tarea.Estado == 2)
            {
                tarea.Estado = Enums.EstadoTareaUsuario.Cumplida;
            }
            return new TareaxUsuarioModel
            {
                Id = tarea.Id,
                Descripcion = tarea.Descripcion,
                IdEmpresa = idempresa,
                IdSucursal = idSucursal,
                Fecha = tarea.Fecha,
                IdUsuario = tarea.Usuario.Id,
                Estado = tarea.Estado,
                NombreUsuario = !string.IsNullOrEmpty(tarea.Usuario.Nombre) ? tarea.Usuario.Nombre : tarea.Usuario.Email,
                ObservacionUsuario = tarea.ObservacionUsuario,
                Recurrente = tarea.Recurrente,
                Recurrencias = MapEntityToModel(tarea.Recurrencias, tarea.Id),
                IdTarea = tarea.Id
        };
        }
        private TareaxUsuarioModel MapEntityToModel(TareaxUsuarioResponse tarea)
        {
            if ((int)tarea.Estado == 2)
            {
                tarea.Estado = 3;
            }
            return new TareaxUsuarioModel
            {
                Id = tarea.Id,
                Descripcion = tarea.Descripcion,
                IdEmpresa = tarea.IdEmpresa,
                IdSucursal = tarea.IdSucursal,
                Fecha = tarea.Fecha,
                IdUsuario = tarea.IdUsuario,
                Estado = (Enums.EstadoTareaUsuario)tarea.Estado,
                ObservacionUsuario = tarea.ObservacionUsuario,
                Recurrente = tarea.Recurrente == "SI",
                NombreUsuario = _userBC.GetPorId(tarea.IdUsuario).Nombre,
                CodigoInterno = tarea.CodigoInterno,
                IdTarea = tarea.IdTarea,
                Photos = MapEntityToModel(tarea.Id, tarea.IdTarea, tarea.Photos)

            };
        }
        private List<PhotoModel> MapEntityToModel(int id, int idTarea, List<string> photos)
        {
            List<PhotoModel> lstreturn = new List<PhotoModel>();
            if (photos == null || photos.Count == 0)
                return lstreturn;


            photos.ForEach(x => {
                lstreturn.Add(new PhotoModel { 
                    Id = id,
                    IdTarea = idTarea,
                    ImagePath = x
                });
            });
           return lstreturn;
        }
        private IList<RecurrenciaTareaxUsuarioModel> MapEntityToModel(IList<RecurrenciaTareaxUsuario> recurrencias, int idtarea)
        {
            var lstrecuTask = new List<RecurrenciaTareaxUsuarioModel>();
            recurrencias.ToList().ForEach(x => {
                lstrecuTask.Add(MapEntityToModel(x));
            });
            return lstrecuTask;
        }
        private RecurrenciaTareaxUsuarioModel MapEntityToModel(RecurrenciaTareaxUsuario recurrencia)
        {
            return new RecurrenciaTareaxUsuarioModel
            {
                Id = recurrencia.Id,
                IdTarea = recurrencia.Tarea.Id,
                DescripcionTarea = recurrencia.Tarea.Descripcion,
                Estado = recurrencia.Estado,
                Fecha = recurrencia.Fecha,
                ObservacionUsuario = recurrencia.ObservacionUsuario
            };
        }

        [Route("api/tarea/{id}")]
        [HttpGet]
        public TareaxUsuarioModel GetTareaById(int id)
        {
            var task = _tareaBC.GetPorId(id);

            if (task == null)
                throw new HttpResponseException(HttpStatusCode.NotFound);

            return MapEntityToModel(task);
        }
        [Route("api/tarea/recurrencia/{id}")]
        [HttpGet]
        public RecurrenciaTareaxUsuarioModel GetTareaRecurrenteById(int id)
        {
            var task = _recurrenciaBC.GetPorId(id);

            if (task == null)
                throw new HttpResponseException(HttpStatusCode.NotFound);

            return MapEntityToModel(task);
        }
        [Route("api/tarea/del/{id}")]
        public IHttpActionResult Delete(int id)
        {

            if (id <= 0)
                return BadRequest("No se ha identificado la tarea.");

            var task = _tareaBC.GetPorId(id);

            if (task == null)
                throw new HttpResponseException(HttpStatusCode.NotFound);

            task.LowDate = DateTime.Now;

            var response = _tareaBC.GuardarTareaxUsuario(task);
            if (response.IsOk)
            {
                return Ok();
            }
            else
            {
                return InternalServerError(new Exception(response.Message));
            }
        }
        [Route("api/tarea/recurrencia/del/{id}")]
        public IHttpActionResult DeleteRecurrencia(int id)
        {

            if (id <= 0)
                return BadRequest("No se ha identificado la tarea.");

            var recurrencia = _recurrenciaBC.GetPorId(id);

            if (recurrencia == null)
                throw new HttpResponseException(HttpStatusCode.NotFound);

            recurrencia.LowDate = DateTime.Now;

            var response = _recurrenciaBC.GuardarRecurrenciaTareaxUsuario(recurrencia);
            if (response.IsOk)
            {
                return Ok();
            }
            else
            {
                return InternalServerError(new Exception(response.Message));
            }
        }
        [Route("api/tarea/{id}/recurrencias")]
        [HttpPost]
        public IHttpActionResult PostRecurrenciaTareaxUsuario(int id, List<RecurrenciaTareaxUsuarioModel> recurrencias)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            var task = _tareaBC.GetPorId(id);

            if (task == null)
                throw new HttpResponseException(HttpStatusCode.NotFound);

            task.Recurrencias = new List<RecurrenciaTareaxUsuario>();
            var response = _tareaBC.GuardarTareaxUsuario(task);
            var isOk = response.IsOk;
            if (!isOk)
            {
                return InternalServerError(new Exception(response.Message));
            }

            List<RecurrenciaTareaxUsuario> lstrecTask = MapModelToEntity(recurrencias).ToList();
            lstrecTask.ForEach(x =>
                {
                    response = _recurrenciaBC.GuardarRecurrenciaTareaxUsuario(x);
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
        private IList<RecurrenciaTareaxUsuario> MapModelToEntity(IList<RecurrenciaTareaxUsuarioModel> recurrencias)
        {
            var result = new List<RecurrenciaTareaxUsuario>();
            if (recurrencias !=null)
            {
                recurrencias.ToList().ForEach(x =>
                 {
                     result.Add(MapModelToEntity(x));
                 });

            }
            return result;
        }
        private TareaxUsuario MapModelToEntity(TareaxUsuarioModel task)
        {
            var usu = _userBC.GetPorId(task.IdUsuario);
            return new TareaxUsuario
            {
                Id = task.Id,
                Descripcion = task.Descripcion,
                Fecha = task.Fecha,
                Estado = task.Estado,
                ObservacionUsuario = task.ObservacionUsuario,
                Recurrente = task.Recurrente,
                Usuario  = usu,
                Recurrencias = MapModelToEntity(task.Recurrencias)
            };
        }
        private RecurrenciaTareaxUsuario MapModelToEntity(RecurrenciaTareaxUsuarioModel model)
        {
            var task = _tareaBC.GetPorId(model.IdTarea);
            return new RecurrenciaTareaxUsuario
            {
                Id = model.Id,
                Estado = model.Estado,
                Fecha = model.Fecha,
                ObservacionUsuario = model.ObservacionUsuario,
                Tarea  = task,
                CreateDate = DateTime.Now
            };
        }
        public IHttpActionResult Put(TareaxUsuarioModel tarea)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");


            if (tarea.Id == 0)
                return BadRequest("Datos Inválidos.");

            TareaxUsuario task = MapModelToEntity(tarea);
            var response = _tareaBC.GuardarTareaxUsuario(task);
            if (response.IsOk)
            {
                return Ok();
            }
            else
            {
                return InternalServerError(new Exception(response.Message));
            }


        }
        [Route("api/tarea/recurrencias")]
        [HttpPut]
        public IHttpActionResult PutRecurrencia(RecurrenciaTareaxUsuarioModel recurrencia)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");


            if (recurrencia.Id == 0)
                return BadRequest("Datos Inválidos.");

            RecurrenciaTareaxUsuario task = MapModelToEntity(recurrencia);
            var response = _recurrenciaBC.GuardarRecurrenciaTareaxUsuario(task);
            if (response.IsOk)
            {
                return Ok();
            }
            else
            {
                return InternalServerError(new Exception(response.Message));
            }


        }
        [Route("api/tarea/recurrencias")]
        [HttpPost]
        public IHttpActionResult PostRecurrencia(RecurrenciaTareaxUsuarioModel recurrencia)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            RecurrenciaTareaxUsuario task = MapModelToEntity(recurrencia);
            var response = _recurrenciaBC.GuardarRecurrenciaTareaxUsuario(task);
            if (response.IsOk)
            {
                return Ok();
            }
            else
            {
                return InternalServerError(new Exception(response.Message));
            }



        }
        public IHttpActionResult PostTarea(TareaxUsuarioModel task)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            TareaxUsuario tarea = MapModelToEntity(task);
            var response = _tareaBC.GuardarTareaxUsuario(tarea);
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
