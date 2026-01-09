using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SelectPdf;
using Softhouse.SigaMobile.BusinessComponent;
using Softhouse.SigaMobile.DataAccessComponents;
using Softhouse.SigaMobile.Entities;
using Softhouse.SigaMobile.Management.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Helpers;
using System.Web.Http;
using System.Windows.Shapes;
using Ubiety.Dns.Core;
//using System.Windows.Shapes;
using Utils;
using static QRCoder.PayloadGenerator;
using static System.Net.Mime.MediaTypeNames;
using Response = Softhouse.SigaMobile.Entities.Response;

namespace Softhouse.SigaMobile.Management.Controllers.api
{
    public class SigaController : ApiController
    {

        InputBC _inputBC = new InputBC();
        OutputBC _ouputBC = new OutputBC();
        GatewayBC _gatewayBC = new GatewayBC();
        UsuarioBC _userBC = new UsuarioBC();
        EmpresaBC _empBC = new EmpresaBC();

        #region WithoutApi
        [Route("api/listas/{codniv}/{seealllists}/{codsuc}/{coddepos}/{codemp}")]
        [HttpGet]
        public IEnumerable<ListaPrecio> GetAllListas(int codniv, int seealllists, int codsuc, int coddepos, int codemp)
        {
            List<ListaPrecio> lstemp = new List<ListaPrecio>();
            lstemp = _gatewayBC.GetAllListas(codniv, seealllists == 1, codsuc, coddepos, codemp);
            if (lstemp == null) { lstemp = new List<ListaPrecio>(); }
            return lstemp;
        }
        [Route("api/depositos/{coddepos}/{nombre}/{codsuc}/{codemp}")]
        [HttpGet]
        public IEnumerable<Deposito> GetAllDepositos(int coddepos, string nombre, int codsuc, int codemp)
        {
            if (nombre == "-") { nombre = ""; }
            //if (deposito == "-") { deposito = ""; }
            //if (sucursal == "-") { sucursal = ""; }
            //if (empresa == "-") { empresa = ""; }

            //Int32.TryParse(deposito, out int coddepos);
            //Int32.TryParse(sucursal, out int codsuc);
            //Int32.TryParse(empresa, out int codemp);

            return _gatewayBC.GetAllDepositos(coddepos, nombre, codsuc, codemp);
        }
        [Route("api/departamentos/{nombre}/{codemp}")]
        [HttpGet]
        public IEnumerable<Departamento> GetAllDepartamentos(string nombre, int codemp)
        {
            if (nombre == "-") { nombre = ""; }
            return _gatewayBC.GetAllDepartamentos(nombre, codemp);
        }
        [Route("api/zonas/{nombre}/{codven}/{codemp}")]
        [HttpGet]
        public IEnumerable<Zona> GetAllZonas(string nombre, int codven, int codemp)
        {
            if (nombre == "-") { nombre = ""; }
            return _gatewayBC.GetAllZonas(nombre, codven, codemp);
        }
        [Route("api/vendedores/{nombre}/{codemp}")]
        [HttpGet]
        public IEnumerable<Vendedor> GetAllVendedores(string nombre, int codemp)
        {
            if (nombre == "-") { nombre = ""; }
            return _gatewayBC.GetAllVendedores(nombre, codemp);
        }
        [Route("api/bancos/{nombre}/{codemp}")]
        [HttpGet]
        public IEnumerable<Banco> GetAllBancos(string nombre, int codemp)
        {
            if (nombre == "-") { nombre = ""; }
            return _gatewayBC.GetAllBancos(nombre, codemp);
        }
        [Route("api/preciosDiferenciados/{codemp}")]
        [HttpGet]
        public IEnumerable<Artpredif> GetAllPrecioDiferenciado(int codemp)
        {
            return _gatewayBC.GetAllPrecioDiferenciado(codemp);
        }

        [Route("api/clientes/{nombre}/{codcli}/{codven}/{codzon}/{codemp}")]
        [HttpGet]
        public IEnumerable<Clientes> GetAllClientes(string nombre, int codcli, int codven, int codzon, int codemp)
        {
            if (nombre == "-") { nombre = ""; }
            return _gatewayBC.GetAllClientes(nombre, codcli, codven, codzon, codemp);
        }
        [Route("api/clientes/NoCancelados/{codcli}/{codven}/{codemp}")]
        [HttpGet]
        public IEnumerable<CurrentAccounts> GetAllNoCancelados(int codcli, int codven, int codemp)
        {
            return _gatewayBC.GetAllNoCancelados(codcli, codven, codemp);
        }
        [Route("api/clientes/info/sucur/{codcli}/{codsuc}/{codemp}")]
        [HttpGet]
        public IEnumerable<IndicadorVentaResponse> GetInfoClienteSucursal(int codcli, int codsuc, int codemp)
        {
            return _gatewayBC.GetInfoCliente(codcli, codsuc, codemp);
        }
        [Route("api/clientes/info/sucur/{codsuc}/{codemp}")]
        [HttpGet]
        public IEnumerable<IndicadorVentaResponse> GetAllInfoClienteSucursal(int codsuc, int codemp)
        {
            return _gatewayBC.GetAllInfoCliente(codsuc, codemp);
        }
        [Route("api/clientes/info/sucur/vend/{codsuc}/{codemp}/{codven}")]
        [HttpGet]
        public IEnumerable<IndicadorVentaResponse> GetAllInfoClienteSucurVend(int codsuc, int codemp, int codven)
        {
            return _gatewayBC.GetAllInfoCliente(codsuc, codemp, codven);
        }
        [Route("api/clientes/info/{codcli}/{codemp}")]
        [HttpGet]
        public IEnumerable<IndicadorVentaResponse> GetInfoCliente(int codcli, int codemp)
        {
            return _gatewayBC.GetInfoCliente(codcli, -1, codemp);
        }
        [Route("api/clientesCombo/{nombre}/{codcli}/{codven}/{codzon}/{codemp}")]
        [HttpGet]
        public IEnumerable<NumericValueSelectListItem> GetClientesCombo(string nombre, int codcli, int codven, int codzon, int codemp)
        {
            if (nombre == "-") { nombre = ""; }
            return _gatewayBC.GetClientesCombo(nombre, codcli, codven, codzon, codemp);
        }
        [Route("api/articulos/{articulo}/{codigobarra}/{seealllists}/{seecosts}/{onlywithstock}/{codsuc}/{coddepos}/{codniv}/{actreg}/{conunitdesc}/{codemp}")]
        [HttpGet]
        public IEnumerable<Articulo> GetAllArticulos(string articulo, string codigobarra, int seealllists, int seecosts, int onlywithstock, int codsuc, int coddepos, int codniv, string actreg, int conunitdesc, int codemp)
        {
            return GetArticulos(articulo, codigobarra, seealllists, seecosts, onlywithstock, codsuc, coddepos
            , codniv, actreg, conunitdesc, codemp, "0", "0");

        }
        [Route("api/getarticulos/{articulo}/{codigobarra}/{seealllists}/{seecosts}/{onlywithstock}/{codsuc}/{coddepos}/{codniv}/{actreg}/{conunitdesc}/{codemp}/{direct}/{codven}")]
        [HttpGet]
        public IEnumerable<Articulo> GetArticulos(string articulo, string codigobarra, int seealllists, int seecosts, int onlywithstock, int codsuc, int coddepos, int codniv, string actreg, int conunitdesc, int codemp, string direct, string codven)
        {
            if (articulo == "-") { articulo = ""; }
            if (codigobarra == "-") { codigobarra = ""; }
            if (actreg == "-") { actreg = ""; }

            bool WithUnitOfMeasure = conunitdesc == 1;

            if (!string.IsNullOrEmpty(actreg))
            {
                actreg = actreg.Replace("|", "-").Replace(".", ":");
            }
            DateTime.TryParse(actreg, out DateTime fecha);
            var articulos = _gatewayBC.GetAllArticulos(articulo, codigobarra, seealllists == 1, seecosts == 1, onlywithstock == 1, codemp, codsuc, coddepos, codniv, fecha, WithUnitOfMeasure, false);
            return articulos;

        }
        [Route("api/ventasComparativo/{codemp}/{codsuc}/{coddepos}/{fecha1desde}/{fecha1hasta}/{fecha2desde}/{fecha2hasta}/{codart}/{codven}/{coddep}")]
        [HttpGet]
        public IEnumerable<IndicadorVentaResponse> GetVentasComparativo(int codemp, int codsuc, int coddepos,
            string fecha1desde, string fecha1hasta, string fecha2desde, string fecha2hasta, string codart, int codven, int coddep)
        {
            if (codart == "-") { codart = ""; }
            if (fecha1desde == "-") { fecha1desde = ""; }
            if (fecha2desde == "-") { fecha2desde = ""; }
            if (fecha1hasta == "-") { fecha1hasta = ""; }
            if (fecha2hasta == "-") { fecha2hasta = ""; }
            string format = "yyyyMMdd";
            CultureInfo provider = CultureInfo.InvariantCulture;

            DateTime desde1 = !string.IsNullOrEmpty(fecha1desde)
                ? DateTime.ParseExact(fecha1desde, format, provider) : DateTime.MinValue;

            DateTime hasta1 = !string.IsNullOrEmpty(fecha1hasta)
                ? DateTime.ParseExact(fecha1hasta, format, provider) : DateTime.MinValue;

            DateTime desde2 = !string.IsNullOrEmpty(fecha2desde)
                ? DateTime.ParseExact(fecha2desde, format, provider) : DateTime.MinValue;

            DateTime hasta2 = !string.IsNullOrEmpty(fecha2hasta)
                ? DateTime.ParseExact(fecha2hasta, format, provider) : DateTime.MinValue;

            List<IndicadorVentaResponse> ventas = _gatewayBC.GetVentasComparativo(codemp, codsuc, coddepos
                , desde1, hasta1, desde2,hasta2, codart, codven, coddep);
            return ventas;
        }

        #endregion


        [Route("api/remitos/{tipcom}/{numero}/{codsucori}/{codsucdes}/{coddeposori}/{coddeposdes}/{fechadesde}/{fechahasta}/{codusu}/{codemp}")]
        [HttpGet]
        public List<RemitoInternoModel> GetAllRemitoInterno(string tipcom, int numero, int codsucori, int codsucdes
            , int coddeposori, int coddeposdes, string fechadesde, string fechahasta, int codusu, int codemp)
        {
            if (tipcom == "-") { tipcom = ""; }
            string format = "yyyyMMdd";
            CultureInfo provider = CultureInfo.InvariantCulture;
            if (fechadesde == "-") { fechadesde = ""; }
            if (fechahasta == "-") { fechahasta = ""; }


            DateTime desde = !string.IsNullOrEmpty(fechadesde)
                ? DateTime.ParseExact(fechadesde, format, provider) : DateTime.MinValue;

            DateTime hasta = !string.IsNullOrEmpty(fechahasta)
                ? DateTime.ParseExact(fechahasta, format, provider) : DateTime.MinValue;

            var remitos = _ouputBC.GetAllRemitoInterno(null, tipcom, numero, codsucori, codsucdes,
                    coddeposori, coddeposdes, desde, hasta, codusu, codemp, true,null);

            return MapEntityToModel(remitos);
        }

        [Route("api/recibirremitos/{tipcom}/{numero}/{codsucori}/{codsucdes}/{coddeposori}/{coddeposdes}/{fechadesde}/{fechahasta}/{codusu}/{codemp}")]
        [HttpGet]
        public List<RemitoInternoModel> GetRemitoInternoSinRecibir(string tipcom, int numero, int codsucori, int codsucdes
            , int coddeposori, int coddeposdes, string fechadesde, string fechahasta, int codusu, int codemp)
        {
            if (tipcom == "-") { tipcom = ""; }
            string format = "yyyyMMdd";
            CultureInfo provider = CultureInfo.InvariantCulture;
            if (fechadesde == "-") { fechadesde = ""; }
            if (fechahasta == "-") { fechahasta = ""; }


            DateTime desde = !string.IsNullOrEmpty(fechadesde)
                ? DateTime.ParseExact(fechadesde, format, provider) : DateTime.MinValue;

            DateTime hasta = !string.IsNullOrEmpty(fechahasta)
                ? DateTime.ParseExact(fechahasta, format, provider) : DateTime.MinValue;

            var remitos = _ouputBC.GetAllRemitoInterno(null, tipcom, numero, codsucori, codsucdes,
                    coddeposori, coddeposdes, desde, hasta, codusu, codemp, true, false, null);

            return MapEntityToModel(remitos);
        }

        [Route("api/devoluciones/{tipcom}/{nrodev}/{coddepos}/{codsuc}/{fechadesde}/{fechahasta}/{codusu}/{codemp}")]
        [HttpGet]
        public List<DevolucionMercaderiaModel> GetAllDevolucionMercaderia(
        string tipcom = "", int nrorec = 0, int coddepos = 0, int codsuc = 0
        , string fechadesde = null, string fechahasta = null, int codusu = 0, int codemp = 0)
        {
            string format = "yyyyMMdd";
            CultureInfo provider = CultureInfo.InvariantCulture;
            if (tipcom == "-") { tipcom = ""; }
            if (fechadesde == "-") { fechadesde = ""; }
            if (fechahasta == "-") { fechahasta = ""; }

            DateTime desde = !string.IsNullOrEmpty(fechadesde)
                ? DateTime.ParseExact(fechadesde, format, provider) : DateTime.MinValue;

            DateTime hasta = !string.IsNullOrEmpty(fechahasta)
                ? DateTime.ParseExact(fechahasta, format, provider) : DateTime.MinValue;

            var devolucion = _ouputBC.GetAllDevolucionMercaderia(null, tipcom, nrorec, coddepos, codsuc, desde, hasta
                , codusu, codemp, true, null);

            return MapEntityToModel(devolucion);
        }
        [Route("api/recepciones/{tipcom}/{nrorec}/{coddepos}/{codsuc}/{fechadesde}/{fechahasta}/{codusu}/{codemp}")]
        [HttpGet]
        public List<RecepcionMercaderiaModel> GetAllRecepcionMercaderia(
        string tipcom = "", int nrorec = 0, int coddepos = 0, int codsuc = 0
        , string fechadesde = null, string fechahasta = null, int codusu = 0, int codemp = 0)
        {
            string format = "yyyyMMdd";
            CultureInfo provider = CultureInfo.InvariantCulture;
            if (tipcom == "-") { tipcom = ""; }
            if (fechadesde == "-") { fechadesde = ""; }
            if (fechahasta == "-") { fechahasta = ""; }

            DateTime desde = !string.IsNullOrEmpty(fechadesde)
                ? DateTime.ParseExact(fechadesde, format, provider) : DateTime.MinValue;

            DateTime hasta = !string.IsNullOrEmpty(fechahasta)
                ? DateTime.ParseExact(fechahasta, format, provider) : DateTime.MinValue;

            var recepcion = _ouputBC.GetAllRecepcionMercaderia(null, tipcom, nrorec, coddepos, codsuc, desde, hasta
                , codusu, codemp, true, null);

            return MapEntityToModel(recepcion);

        }
        [Route("api/ordenes/{codsuc}/{fechadesde}/{fechahasta}/{codusu}/{codemp}")]
        [HttpGet]
        public List<OrdenCompra> GetAllOrdenCompra(int codsuc = 0
       , string fechadesde = null, string fechahasta = null, int codusu = 0, int codemp = 0)
        {
            string format = "yyyyMMdd";
            CultureInfo provider = CultureInfo.InvariantCulture;
            if (fechadesde == "-") { fechadesde = ""; }
            if (fechahasta == "-") { fechahasta = ""; }

            DateTime desde = !string.IsNullOrEmpty(fechadesde)
                ? DateTime.ParseExact(fechadesde, format, provider) : DateTime.MinValue;

            DateTime hasta = !string.IsNullOrEmpty(fechahasta)
                ? DateTime.ParseExact(fechahasta, format, provider) : DateTime.MinValue;

            var recepcion = _ouputBC.GetAllOrdenCompra(codsuc, desde, hasta
                , codusu, codemp, true, null);

            return recepcion;

        }
        [Route("api/inventarios/{coddepos}/{numero}/{fechadesde}/{fechahasta}/{codusu}/{codemp}")]
        [HttpGet]
        public List<Inventario> GetAllInventario(int coddepos, int numero, string fechadesde
            , string fechahasta, int codusu, int codemp)
        {
            string format = "yyyyMMdd";
            CultureInfo provider = CultureInfo.InvariantCulture;

            if (fechadesde == "-") { fechadesde = ""; }
            if (fechahasta == "-") { fechahasta = ""; }

            DateTime desde = !string.IsNullOrEmpty(fechadesde)
                ? DateTime.ParseExact(fechadesde, format, provider) : DateTime.MinValue;

            DateTime hasta = !string.IsNullOrEmpty(fechahasta)
                ? DateTime.ParseExact(fechahasta, format, provider) : DateTime.MinValue;

            return _ouputBC.GetAllInventario(coddepos, null, numero, desde, hasta, codusu, codemp, true, null);
        }
        [Route("api/ajustes/{coddepos}/{numero}/{fechadesde}/{fechahasta}/{codusu}/{codemp}")]
        [HttpGet]
        public List<Ajuste> GetAllAjuste(int coddepos, int numero, string fechadesde
            , string fechahasta, int codusu, int codemp)
        {
            string format = "yyyyMMdd";
            CultureInfo provider = CultureInfo.InvariantCulture;

            if (fechadesde == "-") { fechadesde = ""; }
            if (fechahasta == "-") { fechahasta = ""; }

            DateTime desde = !string.IsNullOrEmpty(fechadesde)
                ? DateTime.ParseExact(fechadesde, format, provider) : DateTime.MinValue;

            DateTime hasta = !string.IsNullOrEmpty(fechahasta)
                ? DateTime.ParseExact(fechahasta, format, provider) : DateTime.MinValue;

            return _ouputBC.GetAllAjuste(coddepos, null, numero, desde, hasta, codusu, codemp, true, null);
        }


        [Route("api/proveedores/{codpro}/{nombre}/{cuit}/{codemp}")]
        [HttpGet]
        public List<Proveedor> GetAllProveedores(int codpro, string nombre, string cuit, int codemp)
        {
            if (nombre == "-") { nombre = ""; }
            if (cuit == "-") { cuit = ""; }
            return _gatewayBC.GetAllProveedores(codpro, nombre, cuit, codemp);
        }
        [Route("api/etiqueta")]
        [HttpPost]
        public IHttpActionResult PostEtiqueta(List<EtiquetaModel> etiquetas)
        {

            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            var resp = new Response();
            string correctos = "";
            for (int i = 0; i < etiquetas.Count; i++)
            {
                var etiqueta = etiquetas[i];
                if (resp.IsOk)
                {
                    Etiqueta eti = MapModelToEntity(etiqueta);
                    resp = _ouputBC.GuardarEtiqueta(eti);
                    if (resp.IsOk)
                    {
                        if (!string.IsNullOrEmpty(correctos))
                            correctos += "|";

                        correctos += resp.Message;
                    }
                }

            }
            //etiquetas.ForEach(etiqueta =>
            //{
            //    if (resp.IsOk)
            //    {
            //        Etiqueta eti = MapModelToEntity(etiqueta);
            //        resp = _ouputBC.GuardarEtiqueta(eti);
            //        if (resp.IsOk)
            //        {
            //            if (!string.IsNullOrEmpty(correctos))
            //                correctos += "|";

            //            correctos += resp.Message;
            //        }
            //    }
            //});
            if (resp.IsOk)
            {
                resp.Message = correctos;
                return Json(resp);
            }
            else
            {
                resp.Message = correctos + "|" + resp.Message;
                return InternalServerError(new Exception(resp.Message));
            }


        }
        [Route("api/etiquetaenviada")]
        [HttpPost]
        public IHttpActionResult PostEtiquetaEnviada(List<int> idsIN)
        {

            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");


            var resp = new Response();
            resp = _ouputBC.GuardarEtiqueta(idsIN);
            if (resp.IsOk)
            {
                return Json(resp);
            }
            else
            {
                return InternalServerError(new Exception(resp.Message));
            }

        }
        [Route("api/etiquetas/{codart}/{codbarra}/{fechadesde}/{fechahasta}/{coddepos}/{codsuc}/{idusuario}/{codemp}/{state}")]
        [HttpGet]
        public IEnumerable<EtiquetaModel> GetAllEtiquetas(string codart, string codbarra, string fechadesde
            , string fechahasta, int coddepos, int codsuc, int idusuario, int codemp, int state)
        {
            if (codart == "-") { codart = ""; }
            if (codbarra == "-") { codbarra = ""; }
            string format = "yyyyMMdd";
            CultureInfo provider = CultureInfo.InvariantCulture;

            DateTime desde = !string.IsNullOrEmpty(fechadesde)
                ? DateTime.ParseExact(fechadesde, format, provider) : DateTime.MinValue;

            DateTime hasta = !string.IsNullOrEmpty(fechahasta)
                ? DateTime.ParseExact(fechahasta, format, provider) : DateTime.MinValue;


            var lstetiquetas =  _ouputBC.GetAllEtiquetas(codart, codbarra, desde, hasta, coddepos, codsuc, idusuario, codemp, state);
            List<EtiquetaModel> lstmodel = MapEntityToModel(lstetiquetas);
            return lstmodel;
        }
        [Route("api/etiquetas/{codart}/{codbarra}/{coddepos}/{codsuc}/{idusuario}/{codemp}/{state}")]
        [HttpGet]
        public IEnumerable<EtiquetaModel> GetAllEtiquetas(string codart, string codbarra, int coddepos, int codsuc, int idusuario, int codemp, int state)
        {
            if (codart == "-") { codart = ""; }
            if (codbarra == "-") { codbarra = ""; }
            var lstetiquetas = _ouputBC.GetAllEtiquetas(codart, codbarra, null, null, coddepos, codsuc, idusuario, codemp, state);
            List<EtiquetaModel> lstmodel = MapEntityToModel(lstetiquetas);
            return lstmodel;
        }

        [Route("api/buscarpedidos/{sortOrder}/{searchString}/{idEmpresa}/{codcli}/{codven}/{codzon}/{fechadesde}/{fechahasta}/{isDirectSale}/{idWorkDay}")]
        [HttpGet]
        public IEnumerable<PedidoModel> BuscarPedidos(string sortOrder, string searchString, int idEmpresa = 0, int codcli = 0, int codven = 0, int codzon = 0, string fechadesde = "", string fechahasta = "", int isDirectSale = 0, int idWorkDay = 0)
        {
            if (sortOrder == "all")
                sortOrder = string.Empty;
            if (searchString == "all")
                searchString = string.Empty;

            string format = "yyyyMMdd";
            CultureInfo provider = CultureInfo.InvariantCulture;

            DateTime desde = !string.IsNullOrEmpty(fechadesde)
                ? DateTime.ParseExact(fechadesde, format, provider) : DateTime.MinValue;

            DateTime hasta = !string.IsNullOrEmpty(fechahasta)
                ? DateTime.ParseExact(fechahasta, format, provider) : DateTime.MinValue;

            List<Pedidos> pedlst = _ouputBC.BuscarPedidos(sortOrder, searchString, idEmpresa, codcli, codven, codzon, desde, hasta, isDirectSale, idWorkDay);
            List<PedidoModel> lstmodel = MapEntityToModel(pedlst);
            return lstmodel;
        }
        [Route("api/pedidos/{codemp}/{state}/{isDirectSale}/{idWorkDay}")]
        [HttpGet]
        public IEnumerable<PedidoModel> GetAllPedido(int codemp = 0, int state = 0, int isDirectSale = 0, int idWorkDay = 0)
        {
            var pedlst = _ouputBC.GetAllPedido("", null, null, 0, 0, 0, 0, codemp, state, isDirectSale, idWorkDay, 0);
            List<PedidoModel> lstmodel = MapEntityToModel(pedlst);
            return lstmodel;

        }

        [Route("api/pedidos/{codart}/{fechadesde}/{fechahasta}/{codcli}/{codven}/{codsuc}/{idusuario}/{codemp}/{state}/{isDirectSale}/{idWorkDay}")]
        [HttpGet]
        public IEnumerable<PedidoModel> GetAllPedido(string codart = "", string fechadesde = "", string fechahasta = "", int codcli = 0, int codven = 0, int codsuc = 0, int idUsuario = 0,  int codemp = 0, int state = 0, int isDirectSale = 0, int idWorkDay = 0)
        {
            if (codart == "-") { codart = ""; }
            string format = "yyyyMMdd";
            CultureInfo provider = CultureInfo.InvariantCulture;

            DateTime desde = !string.IsNullOrEmpty(fechadesde)
                ? DateTime.ParseExact(fechadesde, format, provider) : DateTime.MinValue;

            DateTime hasta = !string.IsNullOrEmpty(fechahasta)
                ? DateTime.ParseExact(fechahasta, format, provider) : DateTime.MinValue;

            var pedlst = _ouputBC.GetAllPedido(codart, desde, hasta, codcli, codven, idUsuario, codsuc, codemp, state, isDirectSale, idWorkDay, 0);
            List<PedidoModel> lstmodel = MapEntityToModel(pedlst);
            return lstmodel;

        }

        [Route("api/pedidos/{codart}/{fechadesde}/{fechahasta}/{codcli}/{codven}/{codsuc}/{idusuario}/{codemp}/{codzon}/{state}/{isDirectSale}/{idWorkDay}")]
        [HttpGet]
        public IEnumerable<PedidoModel> GetAllPedido(string codart = "", string fechadesde = "", string fechahasta = "", int codcli = 0, int codven = 0, int codsuc = 0, int idUsuario = 0, int codemp = 0, int codzon = 0, int state = 0, int isDirectSale = 0, int idWorkDay = 0)
        {
             if (codart == "-") { codart = ""; }
            string format = "yyyyMMdd";
            CultureInfo provider = CultureInfo.InvariantCulture;

            DateTime desde = !string.IsNullOrEmpty(fechadesde)
                ? DateTime.ParseExact(fechadesde, format, provider) : DateTime.MinValue;

            DateTime hasta = !string.IsNullOrEmpty(fechahasta)
                ? DateTime.ParseExact(fechahasta, format, provider) : DateTime.MinValue;

            var pedlst = _ouputBC.GetAllPedido(codart, desde, hasta, codcli, codven, idUsuario, codsuc, codemp, state, isDirectSale, idWorkDay, codzon);
            List<PedidoModel> lstmodel = MapEntityToModel(pedlst);
            return lstmodel;

        }
        [Route("api/cantidadesVendidas/{mes}/{anio}/{codemp}/{codsuc}/{codzon}/{codven}/{coddep}/{tipo}/{isDirectSale}/{idWorkDay}")]
        [HttpGet]
        public IEnumerable<IndicadorVentaResponse> GetCantidadesVendidas(string mes = "0", string anio = "0", int codemp = 0, int codsuc = 0, int codzon = 0, int codven = 0, int coddep = 0, int tipo = 2, int isDirectSale = 0, int idWorkDay = 0) 
        {
            if (mes == "-") { mes = "0"; }
            if (anio == "-") { anio = "0"; }
            int.TryParse(mes, out int month);
            int.TryParse(anio, out int year);
            if (month == 0) { year = DateTime.Now.Month; }
            if (year == 0) { year = DateTime.Now.Year; }

            return _ouputBC.GetCantidadesVendidas(month, year, codemp, codsuc, codzon, codven, coddep, isDirectSale, idWorkDay, tipo);
        }
        [Route("api/buscarrecibos/{sortOrder}/{searchString}/{idEmpresa}/{codcli}/{codven}/{codzon}/{fechadesde}/{fechahasta}/{isDirectSale}/{idWorkDay}")]
        [HttpGet]
        public IEnumerable<CobranzaModel> BuscarRecibos(string sortOrder, string searchString, int idEmpresa = 0, int codcli = 0, int codven = 0, int codzon=0, string fechadesde = "", string fechahasta = "", int isDirectSale = 0, int idWorkDay = 0)
        {
            if (sortOrder == "all")
                sortOrder = string.Empty;
            if (searchString == "all")
                searchString = string.Empty;

            string format = "yyyyMMdd";
            CultureInfo provider = CultureInfo.InvariantCulture;

            DateTime desde = !string.IsNullOrEmpty(fechadesde)
                ? DateTime.ParseExact(fechadesde, format, provider) : DateTime.MinValue;

            DateTime hasta = !string.IsNullOrEmpty(fechahasta)
                ? DateTime.ParseExact(fechahasta, format, provider) : DateTime.MinValue;

            List<Cobranza> pedlst = _ouputBC.BuscarRecibos(sortOrder, searchString, idEmpresa, codcli, codven, codzon, desde, hasta,isDirectSale,idWorkDay);
            List<CobranzaModel> lstmodel = MapEntityToModel(pedlst);
            return lstmodel;
        }
        [Route("api/recibos/{codemp}/{state}/{isDirectSale}/{idWorkDay}")]
        [HttpGet]
        public IEnumerable<CobranzaModel> GetAllRecibo(int codemp = 0, int state = 0, int isDirectSale = 0, int idWorkDay = 0)
        {
            var reclst = _ouputBC.GetAllRecibo("", null, null, 0, 0, 0, 0, 0, 0, codemp, state, isDirectSale, idWorkDay, 0);
            List<CobranzaModel> lstmodel = MapEntityToModel(reclst);
            return lstmodel;

        }
        [Route("api/recibos/{comprobante}/{fechadesde}/{fechahasta}/{codcli}/{codven}/{codsuc}/{idusuario}/{codemp}/{state}/{codpag}/{codneg}/{isDirectSale}/{idWorkDay}")]
        [HttpGet]
        public IEnumerable<CobranzaModel> GetAllRecibo(string comprobante = "", string fechadesde = "", string fechahasta = "", int codcli = 0, int codven = 0, int codsuc = 0, int idUsuario = 0, int codemp = 0, int state = 0, int codpag = 0, int codneg = 0, int isDirectSale = 0, int idWorkDay = 0)
        {
            if (comprobante == "-") { comprobante = ""; }
            string format = "yyyyMMdd";
            CultureInfo provider = CultureInfo.InvariantCulture;

            DateTime desde = !string.IsNullOrEmpty(fechadesde)
                ? DateTime.ParseExact(fechadesde, format, provider) : DateTime.MinValue;

            DateTime hasta = !string.IsNullOrEmpty(fechahasta)
                ? DateTime.ParseExact(fechahasta, format, provider) : DateTime.MinValue;

            var reclst = _ouputBC.GetAllRecibo(comprobante, desde, hasta, codcli, codven, codpag, codneg, idUsuario, codsuc, codemp, state, isDirectSale, idWorkDay, 0);
            List<CobranzaModel> lstmodel = MapEntityToModel(reclst);
            return lstmodel;

        }
        [Route("api/recibospormedio/{comprobante}/{fechadesde}/{fechahasta}/{codcli}/{codven}/{codsuc}/{idusuario}/{codemp}/{state}/{codpag}/{codneg}/{isDirectSale}/{idWorkDay}")]
        [HttpGet]
        public IEnumerable<IndicadorVentaResponse> GetAllRecibos(string motivo = "", string fechadesde = "", string fechahasta = "", int codcli = 0, int codven = 0, int codsuc = 0, int idUsuario = 0, int codemp = 0, int state = 0, int codpag = 0, int codneg = 0, int isDirectSale = 0, int idWorkDay = 0)
        {
            if (motivo == "-") { motivo = ""; }
            string format = "yyyyMMdd";
            CultureInfo provider = CultureInfo.InvariantCulture;

            DateTime desde = !string.IsNullOrEmpty(fechadesde)
                ? DateTime.ParseExact(fechadesde, format, provider) : DateTime.MinValue;

            DateTime hasta = !string.IsNullOrEmpty(fechahasta)
                ? DateTime.ParseExact(fechahasta, format, provider) : DateTime.MinValue;

            return _ouputBC.GetAllRecibos(motivo, desde, hasta, codcli, codven, codpag, codneg, idUsuario, codsuc, codemp, state, isDirectSale, idWorkDay);

        }

        [Route("api/buscarnocompras/{sortOrder}/{searchString}/{IdMotivo}/{idEmpresa}/{codcli}/{codven}/{codzon}/{fechadesde}/{fechahasta}/{isDirectSale}/{idWorkDay}")]
        [HttpGet]
        public IEnumerable<NoCompraModel> BuscarNoCompras(string sortOrder, string searchString, int IdMotivo = 0, int idEmpresa = 0, int codcli = 0
            , int codven = 0, int codzon=0, string fechadesde = "", string fechahasta = "", int isDirectSale = 0, int idWorkDay = 0)
        {
            if (sortOrder == "all")
                sortOrder = string.Empty;
            if (searchString == "all")
                searchString = string.Empty;

            string format = "yyyyMMdd";
            CultureInfo provider = CultureInfo.InvariantCulture;

            DateTime desde = !string.IsNullOrEmpty(fechadesde)
                ? DateTime.ParseExact(fechadesde, format, provider) : DateTime.MinValue;

            DateTime hasta = !string.IsNullOrEmpty(fechahasta)
                ? DateTime.ParseExact(fechahasta, format, provider) : DateTime.MinValue;

            List<NoCompra> pedlst = _ouputBC.BuscarNoCompras(sortOrder, searchString, IdMotivo, idEmpresa, codcli, codven, codzon, desde, hasta, isDirectSale, idWorkDay);
            List<NoCompraModel> lstmodel = MapEntityToModel(pedlst);
            return lstmodel;
        }
        [Route("api/NoCompras/{motivo}/{fechadesde}/{fechahasta}/{codcli}/{codven}/{idusuario}/{codemp}/{codmot}/{isDirectSale}/{idWorkDay}")]
        [HttpGet]
        public IEnumerable<NoCompraModel> GetAllNotBuy(string motivo = "", string fechadesde = "", string fechahasta = "", int codcli = 0, int codven = 0
            , int idUsuario = 0, int codemp = 0, int codmot = 0, int isDirectSale = 0, int idWorkDay = 0)
        {
            if (motivo == "-") { motivo = ""; }
            string format = "yyyyMMdd";
            CultureInfo provider = CultureInfo.InvariantCulture;

            DateTime desde = !string.IsNullOrEmpty(fechadesde)
                ? DateTime.ParseExact(fechadesde, format, provider) : DateTime.MinValue;

            DateTime hasta = !string.IsNullOrEmpty(fechahasta)
                ? DateTime.ParseExact(fechahasta, format, provider) : DateTime.MinValue;

            var reclst = _ouputBC.GetAllNotBuy(motivo, desde, hasta, codcli, codven, idUsuario, codemp, codmot, 0, isDirectSale, idWorkDay);
            List<NoCompraModel> lstmodel = MapEntityToModel(reclst);
            return lstmodel;

        }

        [Route("api/nocompraspormotivo/{fechadesde}/{fechahasta}/{codcli}/{codven}/{idusuario}/{codemp}/{codzon}/{sucursales}/{isDirectSale}/{idWorkDay}")]
        [HttpGet]
        public IEnumerable<NoCompraModel> GetAllNotBuy(string fechadesde = "", string fechahasta = "", int codcli = 0, int codven = 0, int idUsuario = 0
            , int codemp = 0, int codzon = 0, string sucursales="", int isDirectSale = 0, int idWorkDay = 0)
        {
            if (sucursales == "-") { sucursales = ""; }
            string format = "yyyyMMdd";
            CultureInfo provider = CultureInfo.InvariantCulture;

            DateTime desde = !string.IsNullOrEmpty(fechadesde)
                ? DateTime.ParseExact(fechadesde, format, provider) : DateTime.MinValue;

            DateTime hasta = !string.IsNullOrEmpty(fechahasta)
                ? DateTime.ParseExact(fechahasta, format, provider) : DateTime.MinValue;


            int[] lstSucur = JsonConvert.DeserializeObject<int[]>(sucursales);

            List<NoCompra> reclst = _ouputBC.GetAllNotBuy(desde, hasta, codcli, codven, idUsuario, codemp, codzon, lstSucur, isDirectSale, idWorkDay);
            List<NoCompraModel> lstmodel = MapEntityToModel(reclst);
            return lstmodel;

        }


        [Route("api/buscarjornada/{sortOrder}/{searchString}/{idEmpresa}/{codven}/{codzon}/{fechadesde}/{fechahasta}/{isDirectSale}/{idWorkDay}")]
        [HttpGet]
        public IEnumerable<JornadaLaboralModel> BuscarJornadasLaborales(string sortOrder, string searchString, int IdMotivo = 0, int idEmpresa = 0, int codcli = 0
            , int codven = 0, int codzon = 0, string fechadesde = "", string fechahasta = "", int isDirectSale = 0, int idWorkDay = 0)
        {
            if (sortOrder == "all")
                sortOrder = string.Empty;
            if (searchString == "all")
                searchString = string.Empty;
            if (fechadesde == "-") { fechadesde = ""; }
            if (fechahasta == "-") { fechahasta = ""; }

            string format = "yyyyMMdd";
            CultureInfo provider = CultureInfo.InvariantCulture;

            DateTime desde = !string.IsNullOrEmpty(fechadesde)
                ? DateTime.ParseExact(fechadesde, format, provider) : DateTime.MinValue;


            DateTime hasta = !string.IsNullOrEmpty(fechahasta)
                ? DateTime.ParseExact(fechahasta, format, provider) : DateTime.MinValue;

            List<JornadaLaboral> pedlst = _ouputBC.BuscarJornadasLaborales(sortOrder, searchString, idEmpresa, codven, codzon, desde, hasta, isDirectSale, idWorkDay);
            List<JornadaLaboralModel> lstmodel = new List<JornadaLaboralModel>();
            try
            {
                pedlst.ToList().ForEach(x =>
                {
                    lstmodel.Add(new JornadaLaboralModel
                    {
                        Id = x.Id,
                        CantidadNoCompra = x.CantidadNoCompra,
                        CantidadPedido = x.CantidadPedido,
                        CantidadRecibo = x.CantidadRecibo,
                        CodigoVendedor = x.CodigoVendedor,
                        CodigoZona = x.CodigoZona,
                        FechaApertura = x.FechaApertura,
                        FechaCierre = x.FechaCierre,
                        IdEmpresa = x.Empresa.Id,
                        IdUsuario = x.Usuario.Id,
                        MontoApertura = x.MontoApertura,
                        TotalPedido = x.TotalPedido,
                        TotalRecibo = x.TotalRecibo

                    });
                });

            }
            catch (Exception ex)
            {
                lstmodel = new List<JornadaLaboralModel>();
            }

            return lstmodel;
        }

        [Route("api/GuardarPedido")]
        [HttpPost]
        public IHttpActionResult PostGuardarPedido(PedidoModel pedido)
        {

            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            var resp = new Response();
            pedido.Token = CryptoHelper.EncryptKeyValue(pedido.Token);
            Pedidos ped = MapModelToEntity(pedido);

            resp = _ouputBC.GuardarPedido(ped);


            if (resp.IsOk)
            {
                return Json(resp);
            }
            else
            {
                StringBuilder sb = new StringBuilder();
                var _empDAC= new EmpresaDAC();
                var emp = _empDAC.GetPorId(pedido.IdEmpresa);

                sb.AppendLine("Empresa: " + emp.Nombre);
                sb.AppendLine("ERROR GUARDANDO PEDIDO");
                sb.Append("|" + "ERROR DESCRPCION=" + resp.Message.ToString() );
                var strReq = "";
                strReq = sb.ToString();

                string path = AspNetUtils.GetSetting("PATH_RESOURCES");
                string patronBusqueda = "Pedido_Error*.txt";
                UtilBC.DeleteFileLog(path, patronBusqueda);

                var filename = AspNetUtils.GetSetting("PATH_RESOURCES") + "Pedido_Error" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".txt";

                UtilDAC.WriteAllText(filename, strReq);

                return new HttpActionResult(HttpStatusCode.InternalServerError, resp.Message); 

            }
            //return InternalServerError(new Exception(resp.Message));
            //}
        }
        [Route("api/PedidoEnviado")]
        [HttpPost]
        public IHttpActionResult PostPedidoEnviado(GenericRequest ids)
        {
            if(ids==null || ids.Detalle==null || ids.Detalle.Count<=0)
                return BadRequest("Datos Inválidos.");

            var resp = new Response();
            ids.Detalle.ToList().ForEach( x =>
                resp = _ouputBC.PedidoEnviado(x)
            );

            if (resp.IsOk)
            {
                return Json(resp);
            }
            else
            {
                return InternalServerError(new Exception(resp.Message));
            }
        }


        [Route("api/GuardarCobranza")]
        [HttpPost]
        public IHttpActionResult PostGuardarCobranza(CobranzaModel cobranza)
        {

            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            var resp = new Response();
            Cobranza rec = MapModelToEntity(cobranza);
            resp = _ouputBC.GuardarCobranza(rec);



            if (resp.IsOk)
            {
                return Json(resp);
            }
            else
            {
                return InternalServerError(new Exception(resp.Message));
            }
        }
        [Route("api/ReciboEnviado")]
        [HttpPost]
        public IHttpActionResult PostReciboEnviado(GenericRequest ids)
        {
            if (ids == null || ids.Detalle == null || ids.Detalle.Count <= 0)
                return BadRequest("Datos Inválidos.");

            var resp = new Response();
            resp = _ouputBC.ReciboEnviado(ids.Detalle[0], ids.Detalle[1], ids.Detalle[2]);

            if (resp.IsOk)
            {
                return Json(resp);
            }
            else
            {
                return InternalServerError(new Exception(resp.Message));
            }
        }
        [Route("api/recibo/{id}")]
        [HttpGet]
        public CobranzaModel GetCobanzaById(int id)
        {
            Cobranza recibo = _ouputBC.GetCobanzaById(id);

            if (recibo == null)
                throw new HttpResponseException(HttpStatusCode.NotFound);

            return MapEntityToModel(recibo);
        }

        [Route("api/GuardarNoCompra")]
        [HttpPost]
        public IHttpActionResult PostGuardarNoCompra(NoCompraModel nocompra)
        {

            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            var resp = new Response();
            NoCompra notBuy = MapModelToEntity(nocompra);
            resp = _ouputBC.GuardarNoyBuy(notBuy);

            if (resp.IsOk)
            {
                return Json(resp);
            }
            else
            {
                return InternalServerError(new Exception(resp.Message));
            }
        }

        [Route("api/GuardarJornadaLaboral")]
        [HttpPost]
        public IHttpActionResult PostGuardarJornadaLaboral(JornadaLaboralModel workday)
        {

            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            var resp = new Response();
            JornadaLaboral jornada = MapModelToEntity(workday);
            resp = _ouputBC.GuardarJornadaLaboral(jornada);

            if (resp.IsOk)
            {
                return Json(resp);
            }
            else
            {
                return InternalServerError(new Exception(resp.Message));
            }
        }
        [Route("api/resumenJornadaLaboral/{idEmpresa}/{idWorkDay}/{idCliente}")]
        [HttpGet]
        public List<IndicadorVentaResponse> ResumenJornadaLaboral(int idEmpresa, int idWorkDay, int idCliente) 
        {
            return _ouputBC.ResumenJornadaLaboral(idEmpresa, idWorkDay, idCliente);
        }
        [Route("api/getmasvendidospreventa/{fechadesde}/{fechahasta}/{codcli}/{codven}/{codsuc}/{idusuario}/{codemp}/{state}/{isDirectSale}/{idWorkDay}/{limit}")]
        [HttpGet]
        public List<IndicadorVentaResponse> GetMasVendidosPreventa(string fechadesde = "", string fechahasta = "", int codcli = 0, int codven = 0, int codsuc = 0, int idUsuario = 0, int codemp = 0, int state = 0, int isDirectSale = 0, int idWorkDay = 0, int limit = 10)
        {
            string format = "yyyyMMdd";
            CultureInfo provider = CultureInfo.InvariantCulture;

            DateTime desde = !string.IsNullOrEmpty(fechadesde)
                ? DateTime.ParseExact(fechadesde, format, provider) : DateTime.MinValue;

            DateTime hasta = !string.IsNullOrEmpty(fechahasta)
                ? DateTime.ParseExact(fechahasta, format, provider) : DateTime.MinValue;

            return _ouputBC.GetMasVendidosPreventa(desde, hasta, codcli, codven, codsuc, idUsuario, codemp, state, isDirectSale, idWorkDay, limit);

        }

        [Route("api/GuardarDevolucionMercaderia")]
        [HttpPost]
        public IHttpActionResult PostGuardarDevolucionMercaderia(DevolucionMercaderia devolucion)
        {

            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            var resp = _ouputBC.GuardarDevolucionMercaderia(devolucion, true);
            if (resp.IsOk)
            {
                return Json(resp);
            }
            else
            {
                return InternalServerError(new Exception(resp.Message));
            }


        }
        [Route("api/GuardarRecepcionMercaderia")]
        [HttpPost]
        public IHttpActionResult PostGuardarRecepcionMercaderia(RecepcionMercaderia recepcion)
        {

            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            var resp = _ouputBC.GuardarRecepcionMercaderia(recepcion, true);
            if (resp.IsOk)
            {
                return Json(resp);
            }
            else
            {
                return InternalServerError(new Exception(resp.Message));
            }


        }
        [Route("api/GuardarInventario")]
        [HttpPost]
        public IHttpActionResult PostGuardarInventario(InventarioRequest inventarios)
        {

            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            var resp = new Response();
            string correctos = "";
            inventarios.Detalle.ToList().ForEach(inventario =>
            {
                if (resp.IsOk)
                {
                    // 04/04/2025 Si o si el StockInicial debe ser lo inventariado (StockActual) 
                    inventario.StockInicial = inventario.StockActual;

                    if (string.IsNullOrEmpty(inventario.NombreArticulo))
                        inventario.NombreArticulo = _gatewayBC.GetArticuloPorCodigo(inventario.CodigoArticulo
                        , inventario.IdEmpresa, inventario.CodigoDeposito).Descripcion;

                    if (string.IsNullOrEmpty(inventario.NombreDeposito))
                        inventario.NombreDeposito = _gatewayBC.GetDepositoPorCodigo(inventario.CodigoDeposito, inventario.IdEmpresa).NombreDeposito;

                    var response = _ouputBC.GuardarInventario(inventario, true);
                    if (!response.IsOk)
                    {
                        resp = response;
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(correctos))
                            correctos += "|";

                        correctos += resp.Message;
                    }
                }

            });

            resp.Message = correctos + resp.Message;
            if (resp.IsOk)
            {
                return Json(resp);
            }
            else
            {
                return InternalServerError(new Exception(resp.Message));
            }


        }
        [Route("api/GuardarAjuste")]
        [HttpPost]
        public IHttpActionResult PostGuardarAjuste(AjusteRequest ajuste)
        {

            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            var resp = new Response();
            string correctos = "";
            ajuste.Detalle.ToList().ForEach(ajustk =>
            {
                if (resp.IsOk)
                {
                    if (string.IsNullOrEmpty(ajustk.NombreArticulo))
                        ajustk.NombreArticulo = _gatewayBC.GetArticuloPorCodigo(ajustk.CodigoArticulo
                        , ajustk.IdEmpresa, ajustk.CodigoDeposito).Descripcion;

                    if (string.IsNullOrEmpty(ajustk.NombreDeposito))
                        ajustk.NombreDeposito = _gatewayBC.GetDepositoPorCodigo(ajustk.CodigoDeposito, ajustk.IdEmpresa).NombreDeposito;

                    var response = _ouputBC.GuardarAjuste(ajustk, true);
                    if (!response.IsOk)
                    {
                        resp = response;
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(correctos))
                            correctos += "|";

                        correctos += resp.Message;
                    }
                }

            });

            resp.Message = correctos + resp.Message;
            if (resp.IsOk)
            {
                return Json(resp);
            }
            else
            {
                return InternalServerError(new Exception(resp.Message));
            }


        }
        [Route("api/GuardarRemitoInterno")]
        [HttpPost]
        public IHttpActionResult PostGuardarRemitoInterno(RemitoInterno remito)
        {

            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            var resp = _ouputBC.GuardarRemitoInterno(remito, true);
            if (resp.IsOk)
            {
                return Json(resp);
            }
            else
            {
                return InternalServerError(new Exception(resp.Message));
            }


        }
        [Route("api/articulo/low/{codemp}/{codart}")]
        [HttpDelete]
        public IHttpActionResult BajaArticulo(int codemp, string codart)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            Response resp = _gatewayBC.EliminarArticulo(codemp, codart);

            if (resp.IsOk)
            {
                return Json(resp);
            }
            else
            {
                return InternalServerError(new Exception(resp.Message));
            }
        }
        [Route("api/articulo/delxempresa/{codemp}")]
        [HttpDelete]
        public IHttpActionResult DeleteArticulo(int codemp)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            Response resp = _gatewayBC.EliminarArticulo(codemp);

            if (resp.IsOk)
            {
                return Json(resp);
            }
            else
            {
                return InternalServerError(new Exception(resp.Message));
            }
        }
        [Route("api/articulo")]
        [HttpPost]
        public IHttpActionResult PostArticulo(List<Articulo> articulos)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            Response resp = new Response();
            articulos.ForEach(articulo => {
                resp = _gatewayBC.GuardarArticulo(articulo);
            });

            if (resp.IsOk)
            {
                return Json(resp);
            }
            else
            {
                return InternalServerError(new Exception(resp.Message));
            }

        }
        [Route("api/BulkArticulo")]
        [HttpPost]
        public IHttpActionResult PostBulkArticulo(List<Articulo> articulos)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            Response resp = new Response();
            resp = _gatewayBC.BulkArticulo(articulos);

            if (resp.IsOk)
            {
                return Json(resp);
            }
            else
            {
                return InternalServerError(new Exception(resp.Message));
            }

        }

        [Route("api/lista")]
        [HttpPost]
        public IHttpActionResult PostLista(List<ListaPrecio> listas)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            Response resp = new Response();
            listas.ForEach(lista => {
                resp = _gatewayBC.GuardarListaPrecio(lista);
            });

            if (resp.IsOk)
            {
                return Json(resp);
            }
            else
            {
                return InternalServerError(new Exception(resp.Message));
            }
        }
        [Route("api/deposito")]
        [HttpPost]
        public IHttpActionResult PostDeposito(List<Deposito> depositos)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");


            Response resp = new Response();
            depositos.ForEach(deposito => {
                resp = _gatewayBC.GuardarDeposito(deposito);
            });

            if (resp.IsOk)
            {
                return Json(resp);
            }
            else
            {
                return InternalServerError(new Exception(resp.Message));
            }
        }
        [Route("api/proveedor")]
        [HttpPost]
        public IHttpActionResult PostProveedor(List<Proveedor> proveedores)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            Response resp = new Response();
            proveedores.ForEach(proveedor => {
                resp = _gatewayBC.GuardarProveedor(proveedor);
            });

            if (resp.IsOk)
            {
                return Json(resp);
            }
            else
            {
                return InternalServerError(new Exception(resp.Message));
            }
        }
        [Route("api/vendedor")]
        [HttpPost]
        public IHttpActionResult PostVendedor(List<Vendedor> vendedores)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            Response resp = new Response();
            resp = _gatewayBC.EliminarVendedores(vendedores[0].IdEmpresa);

            vendedores.ForEach(vendedor => {
                resp = _gatewayBC.GuardarVendedor(vendedor);
            });

            if (resp.IsOk)
            {
                return Json(resp);
            }
            else
            {
                return InternalServerError(new Exception(resp.Message));
            }
        }
        [Route("api/vendxcli")]
        [HttpPost]
        public IHttpActionResult PostVendxCli(List<vendxclie> vendxclilst)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");



            Response resp = new Response();
            resp = _gatewayBC.EliminarVendxCli(vendxclilst[0].IdEmpresa);


            vendxclilst.ForEach(vendxcli => {
                resp = _gatewayBC.GuardarVendxCli(vendxcli);
            });

            if (resp.IsOk)
            {
                return Json(resp);
            }
            else
            {
                return InternalServerError(new Exception(resp.Message));
            }
        }
        [Route("api/zona")]
        [HttpPost]
        public IHttpActionResult PostZona(List<Zona> zonas)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            Response resp = new Response();
            resp = _gatewayBC.EliminarZonas(zonas[0].IdEmpresa);

            zonas.ForEach(zona => {
                resp = _gatewayBC.GuardarZona(zona);
            });

            if (resp.IsOk)
            {
                return Json(resp);
            }
            else
            {
                return InternalServerError(new Exception(resp.Message));
            }
        }
        [Route("api/vendxzona")]
        [HttpPost]
        public IHttpActionResult PostVendxZona(List<vendxzona> vendxzonalst)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            Response resp = new Response();
            resp = _gatewayBC.EliminarVendxZona(vendxzonalst[0].IdEmpresa);

            vendxzonalst.ForEach(vendxzona => {
                resp = _gatewayBC.GuardarVendxZona(vendxzona);
            });

            if (resp.IsOk)
            {
                return Json(resp);
            }
            else
            {
                return InternalServerError(new Exception(resp.Message));
            }
        }
        [Route("api/precioDiferenciado")]
        [HttpPost]
        public IHttpActionResult PostPrecioDiferenciado(List<Artpredif> artPreDiflst)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            Response resp = new Response();
            artPreDiflst.ForEach(artPreDif => {
                resp = _gatewayBC.GuardarPrecioDiferenciado(artPreDif);
            });

            if (resp.IsOk)
            {
                return Json(resp);
            }
            else
            {
                return InternalServerError(new Exception(resp.Message));
            }
        }
        [Route("api/banco")]
        [HttpPost]
        public IHttpActionResult PostBanco(List<Banco> bancos)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            Response resp = new Response();
            bancos.ForEach(banco => {
                resp = _gatewayBC.GuardarBanco(banco);
            });

            if (resp.IsOk)
            {
                return Json(resp);
            }
            else
            {
                return InternalServerError(new Exception(resp.Message));
            }
        }
        [Route("api/infoCliente")]
        [HttpPost]
        public IHttpActionResult PostInfoCliente(List<LimiteCreditoxCliente> limCrexClilst)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            Response resp = new Response();
            //Borrar todos los Limites de credito de la empresa previamente
            resp = _gatewayBC.EliminarLimiteCreditoDeCliente(limCrexClilst[0].IdEmpresa);

            limCrexClilst.ForEach(limCrexCli => {
                resp = _gatewayBC.GuardarInfoCliente(limCrexCli);
            });

            if (resp.IsOk)
            {
                return Json(resp);
            }
            else
            {
                return InternalServerError(new Exception(resp.Message));
            }
        }
        [Route("api/listasxClientes")]
        [HttpPost]
        public IHttpActionResult PostListasxClientes(List<ListaPrecioxCliente> lisPrexClilst)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            Response resp = new Response();
            //Borrar todos las lstas de precios del cliente  de la empresa previamente
            resp = _gatewayBC.EliminarListasPrecioDeCliente(lisPrexClilst[0].IdEmpresa);

            lisPrexClilst.ForEach(lisPrexCli => {
                resp = _gatewayBC.GuardarListaPrecioDeCliente(lisPrexCli);
            });

            if (resp.IsOk)
            {
                return Json(resp);
            }
            else
            {
                return InternalServerError(new Exception(resp.Message));
            }
        }

        [Route("api/noCanceladoCliente")]
        [HttpPost]
        public IHttpActionResult PostNoCanceladoCliente(List<NoCancelado> noCancelados)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            Response resp = new Response();
            //Borrar todos los NoCancelados de la empresa previamente
            resp = _gatewayBC.EliminarNoCanceladosCliente(noCancelados[0].IdEmpresa);


            if (resp.IsOk)
            {
                noCancelados.ForEach(noCancelado =>
                {
                    resp = _gatewayBC.GuardarNoCanceladoCliente(noCancelado);
                });

                if (resp.IsOk)
                {
                    return Json(resp);
                }
                else
                {
                    return InternalServerError(new Exception(resp.Message));
                }

            }
            else
            {
                return InternalServerError(new Exception(resp.Message));
            }
        }
        [Route("api/noCanceladoCliente/cuotas")]
        [HttpPost]
        public IHttpActionResult PostCuotasNoCanceladoCliente(List<Cuotas> cuotas)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            Response resp = new Response();
            //Borrar todos cuotas de los NoCancelados de la empresa previamente
            resp = _gatewayBC.EliminarCuotasNoCanceladosCliente(cuotas[0].IdEmpresa);
            if (resp.IsOk)
            {


                cuotas.ForEach(cuota =>
                {
                    resp = _gatewayBC.GuardarCuotasNoCanceladoCliente(cuota);
                });

                if (resp.IsOk)
                {
                    return Json(resp);
                }
                else
                {
                    return InternalServerError(new Exception(resp.Message));
                }

            }
            else
            {
                return InternalServerError(new Exception(resp.Message));
            }
        }

        [Route("api/noCanceladoCliente/{codcli}/{codemp}")]
        [HttpGet]
        public IEnumerable<NoCancelado> GetAllNoCancelados(int codcli, int codemp)
        {
            return _gatewayBC.GetAllNoCancelados(codcli, codemp);
        }
        [Route("api/noCanceladoCliente/cuotas/{codcli}/{codemp}/{cotipo}/{coletra}/{coprecom}/{conumero}")]
        [HttpGet]
        public IEnumerable<Cuotas> GetAllCuotasNoCancelados(int codcli, int codemp, string cotipo, string coletra, string coprecom, string conumero)
        {
            if (cotipo == "-") { cotipo = ""; }
            if (coletra == "-") { coletra = ""; }
            if (coprecom == "-") { coprecom = ""; }
            if (conumero == "-") { conumero = ""; }
            return _gatewayBC.GetAllCuotasNoCancelados(codcli, codemp, cotipo, coletra, coprecom, conumero);
        }
        [Route("api/cliente/low/{codemp}/{codcli}")]
        [HttpDelete]
        public IHttpActionResult BajaCliente(int codemp, string codcli)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            Response resp = _gatewayBC.EliminarCliente(codemp, codcli);

            if (resp.IsOk)
            {
                return Json(resp);
            }
            else
            {
                return InternalServerError(new Exception(resp.Message));
            }
        }
        [Route("api/cliente/delxempresa/{codemp}")]
        [HttpDelete]
        public IHttpActionResult DeleteCliente(int codemp)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            Response resp = _gatewayBC.EliminarCliente(codemp);

            if (resp.IsOk)
            {
                return Json(resp);
            }
            else
            {
                return InternalServerError(new Exception(resp.Message));
            }
        }
 
        [Route("api/cliente")]
        [HttpPost]
        public IHttpActionResult PostCliente(List<Clientes> clientes)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            Response resp = new Response();


            //Borrar todos los clientes de la empresa previamente
            //resp = _gatewayBC.EliminarCliente(clientes[0].IdEmpresa);


            clientes.ForEach(cliente => {
                resp = _gatewayBC.GuardarCliente(cliente);
            });

            if (resp.IsOk)
            {
                return Json(resp);
            }
            else
            {
                return InternalServerError(new Exception(resp.Message));
            }
        }
        [Route("api/BulkCliente")]
        [HttpPost]
        public IHttpActionResult PostBulkCliente(List<Clientes> clientes)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos Inválidos.");

            Response resp = new Response();
            resp = _gatewayBC.BulkCliente(clientes);

            if (resp.IsOk)
            {
                return Json(resp);
            }
            else
            {
                return InternalServerError(new Exception(resp.Message));
            }

        }
        [Route("api/seguimiento/{sortOrder}/{searchString}/{idEmpresa}/{codcli}/{codven}/{codzon}/{fechadesde}/{fechahasta}/{isDirectSale}/{idWorkDay}")]
        [HttpGet]
        public IEnumerable<SeguimientoModel> GetSeguimiento(string sortOrder, string searchString, int idEmpresa = 0, int codcli = 0, int codven = 0, int codzon = 0, string fechadesde = "", string fechahasta = "", int isDirectSale = 0, int idWorkDay = 0)
        {
            if (sortOrder == "all")
                sortOrder = string.Empty;
            if (searchString == "all")
                searchString = string.Empty;

            string format = "yyyyMMdd";
            CultureInfo provider = CultureInfo.InvariantCulture;

            DateTime desde = !string.IsNullOrEmpty(fechadesde)
                ? DateTime.ParseExact(fechadesde, format, provider) : DateTime.MinValue;

            DateTime hasta = !string.IsNullOrEmpty(fechahasta)
                ? DateTime.ParseExact(fechahasta, format, provider) : DateTime.MinValue;

            List<Pedidos> pedlst = _ouputBC.BuscarPedidos(sortOrder, searchString, idEmpresa, codcli, codven, codzon, desde, hasta, isDirectSale, idWorkDay);
            List<PedidoModel> lstpedmodel = MapEntityToModel(pedlst);
            List<Cobranza> reclst = _ouputBC.BuscarRecibos(sortOrder, searchString, idEmpresa, codcli, codven, codzon, desde, hasta, isDirectSale, idWorkDay);
            List<CobranzaModel> lstrecmodel = MapEntityToModel(reclst);
            //, IdMotivo por ahora
            List<NoCompra> notlst = _ouputBC.BuscarNoCompras(sortOrder, searchString, 0, idEmpresa, codcli, codven, codzon, desde, hasta, isDirectSale, idWorkDay);
            List<NoCompraModel> lsnottmodel = MapEntityToModel(notlst);
            var returnValue = new List<SeguimientoModel>();

            var count = lstpedmodel != null ? lstpedmodel.Count : 0;
            if (count > 0)
            {
                lstpedmodel.ForEach(p =>
                {
                    returnValue.Add(new SeguimientoModel
                    {

                        FechaSeguimiento = p.FechaPedido,
                        IdCliente = p.IdCliente,
                        IdWorkDay = p.IdWorkDay,
                        IsDirectSale = p.IsDirectSale,
                        Latitud = p.Latitud,
                        Longitud = p.Longitud,
                        NombreCliente = p.NombreCliente,
                        NombreVendedor = p.NombreVendedor,
                        NroVendedor = p.NroVendedor,
                        Total = p.TotalComprobante,
                        Origen ="Pedido", 
                        LatitudCliente=p.LatitudCliente,
                        LongitudCliente=p.LongitudCliente,
                        CantidadItems= p.Items.Count()
                    });
                });
            }
            count = lstrecmodel != null ? lstrecmodel.Count : 0;
            if (count > 0)
            {
                lstrecmodel.ForEach(p =>
                {
                    returnValue.Add(new SeguimientoModel
                    {
                        FechaSeguimiento = p.FechaRecibo,
                        IdCliente = p.IdCliente,
                        IdWorkDay = p.IdWorkDay,
                        IsDirectSale = p.IsDirectSale,
                        Latitud = p.Latitud,
                        Longitud = p.Longitud,
                        NombreCliente = p.NombreCliente,
                        NombreVendedor = p.NombreVendedor,
                        NroVendedor = p.NroVendedor,
                        Total = p.TotalRecibo,
                        Origen = "Recibo",
                        LatitudCliente = p.LatitudCliente,
                        LongitudCliente = p.LongitudCliente,
                        CantidadItems=p.Details.Count()
                    });
                });
            }
            count = lsnottmodel != null ? lsnottmodel.Count : 0;
            if (count > 0)
            {
                lsnottmodel.ForEach(p =>
                {
                    returnValue.Add(new SeguimientoModel
                    {
                        FechaSeguimiento = p.FechaMotivo,
                        IdCliente = Convert.ToInt32(p.IdCliente),
                        IdWorkDay = p.IdWorkDay,
                        IsDirectSale = p.IsDirectSale,
                        Latitud = p.Latitud,
                        Longitud = p.Longitud,
                        NombreCliente = p.NombreCliente,
                        NombreVendedor = p.NombreVendedor,
                        NroVendedor = p.NroVendedor,
                        Total =  0,
                        Origen = "NoCompra",
                        LatitudCliente = p.LatitudCliente,
                        LongitudCliente = p.LongitudCliente,
                        CantidadItems=0,
                        MotivoNoCompra = p.NombreMotivo
                    });
                });
            }

            return returnValue;
        }
        [Route("api/existeoperacioncliente/{idEmpresa}/{codcli}/{codven}/{codzon}/{fechadesde}/{fechahasta}")]
        [HttpGet]
        public bool ExisteOperacionCliente(int idEmpresa = 0, int codcli = 0, int codven = 0, int codzon = 0, string fechadesde = "", string fechahasta = "") 
        {
            string format = "yyyyMMdd";
            CultureInfo provider = CultureInfo.InvariantCulture;

            DateTime desde = !string.IsNullOrEmpty(fechadesde)
                ? DateTime.ParseExact(fechadesde, format, provider) : DateTime.MinValue;

            DateTime hasta = !string.IsNullOrEmpty(fechahasta)
                ? DateTime.ParseExact(fechahasta, format, provider) : DateTime.MinValue;


            return _ouputBC.ExisteOperacionCliente(desde,hasta, idEmpresa,codcli,codven,codzon); 
        }
        [Route("api/bugreport/{nombre}/{mail}/{error}")]
        [HttpGet]
        public Response BugReport(string nombre, string mail, string error)
        {
            error = error.Replace("|", "\n");

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("==================================================================");
            sb.AppendLine("ERROR NOMBRE:" + nombre);
            sb.AppendLine("ERROR MAIL:" + mail);
            sb.AppendLine("ERROR DESCRPCION:" + error);
            sb.AppendLine("==================================================================");
            sb.AppendLine("");

            var strReq = "";
            strReq = sb.ToString();

            string path = AspNetUtils.GetSetting("PATH_RESOURCES");
            string patronBusqueda = "Envio_Pedido_Error*.txt";
            UtilBC.DeleteFileLog(path, patronBusqueda);

            var filename = AspNetUtils.GetSetting("PATH_RESOURCES") + "Envio_Pedido_Error" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".txt";

            UtilDAC.WriteAllText(filename, strReq);
            return new Entities.Response { IsOk = true };
            //return MailBC.BugReport(nombre, mail, error);
        }
        [Route("api/GeolicacionCliente")]
        [HttpPost]
        public IHttpActionResult PostGeolicacionCliente(GenericRequest updCliente)
        {
            if (updCliente == null || updCliente.Detalle == null || updCliente.Detalle.Count <= 0)
                return BadRequest("Datos Inválidos.");

            var resp = new Response();
            //_gatewayBC
            var withoutApi = updCliente.Detalle[5] == "1";

            if (!withoutApi)
            {
                Task<Response> response = Task.Run(async () => await SetGeolicacionCliente(updCliente));
                response.Wait();
                resp = response.Result;

            }
            else
            {
                int.TryParse(updCliente.Detalle[4], out int idEmpresa);
                var emp = _empBC.GetPorId(idEmpresa);
                if (emp != null && (!emp.WithoutApiAPP || !emp.WithoutApiPanel))
                {
                    Task<Response> response = Task.Run(async () => await SetGeolicacionCliente(updCliente));
                    response.Wait();
                    resp = response.Result;


                }
                else
                {
                    resp = _gatewayBC.SetGeolicacionCliente(updCliente.Detalle[0], updCliente.Detalle[1], updCliente.Detalle[2]
                        , updCliente.Detalle[3], updCliente.Detalle[4]);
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

        private async Task<Response> SetGeolicacionCliente(GenericRequest updCliente)
        {
            var resp = new Response();
            var emp = _empBC.GetPorId(Convert.ToInt32(updCliente.Detalle[4]));

            try
            {
                using (var client = new HttpClient())
                {
                    JsonSerializerSettings set = new JsonSerializerSettings();
                    set.NullValueHandling = NullValueHandling.Ignore;
                    set.DefaultValueHandling = DefaultValueHandling.Ignore;
                    set.DateFormatHandling = DateFormatHandling.MicrosoftDateFormat;

                    HttpResponseMessage cliresponse = null;
                    string responseJson = null;
                    var URL = emp.UrlApi + "SetGeolicacionCliente";


                    var jsonRequest = JsonConvert.SerializeObject(updCliente, set);
                    var stringContent = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                    cliresponse = await client.PostAsync(URL, stringContent);
                    responseJson = await cliresponse.Content.ReadAsStringAsync();


                    if (cliresponse.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        resp = JsonConvert.DeserializeObject<Response>(responseJson);
                    }
                }

            }
            catch (Exception ex)
            {

                resp.IsOk = false;
                resp.Message = ex.Message;
                if (ex.InnerException != null)
                    resp.Message += Environment.NewLine + ex.InnerException.Message;

                resp.StackTrace = ex.StackTrace;
            }
            return resp;
        }

        #region METODOS ESPECIALES
        [Route("api/GetCurrentTime")]
        [HttpGet]
        public string GetCurrentTime() => DateTime.Now.ToString("yyyyMMdd HHmmss");
        [Route("api/GetHtmlToPdf/{id}/{origen}")]
        [HttpGet]
        public byte[] GetHtmlToPdf(string id, string origen)
        {
            if (id == "-") { id = "0"; }
            if (string.IsNullOrEmpty(id)) { id = "0"; }

            var culture = System.Globalization.CultureInfo.CreateSpecificCulture("es-AR");//
            string pathResources = AspNetUtils.GetSetting("PATH_RESOURCES");
            string urlImage = AspNetUtils.GetSetting("UrlImage");
            string plantilla = pathResources;
            string fullNameOutput = pathResources;
            var detalle = pathResources;
            var payment = pathResources;

            if (origen == "orders")
            {
                fullNameOutput += "pedido" + (id == "0" ? "" : id) + ".pdf";
                plantilla += "TemplateNewOrder.html";
                detalle += "TemplateOrderDetail.html";
            }
            else if (origen == "collection")
            {
                fullNameOutput += "recibo" + (id == "0" ? "" : id) + ".pdf";
                plantilla += "TemplateNewCollection.html";
                detalle += "TemplateInvoicesDetail.html";
                payment += "TemplatePaymentDetail.html";
            }
            else { plantilla += "TemplateDefault.html"; }

            var nombre = "Desconocido";
            var fechaComprobante = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

            var body = new StringBuilder(System.IO.File.ReadAllText(plantilla));
            var bodyDetails = new StringBuilder(System.IO.File.ReadAllText(detalle));

            if (origen == "orders")
            {
                Int32.TryParse(id, out int idPedido);
                Pedidos pedido = new Pedidos();
                PedidoDAC pedidoDac = new PedidoDAC();
                if (idPedido > 0)
                {
                    pedido = pedidoDac.GetById(idPedido);
                    nombre = pedido.NombreCliente;
                    fechaComprobante = pedido.FechaPedido.Value.ToString("dd/MM/yyyy HH:mm:ss");
                    var sb = new StringBuilder();

                    foreach (var item in pedido.Items)
                    {
                        var row = bodyDetails.ToString();
                        row = row.Replace("[Cantidad]", Convert.ToInt32(item.Cantidad).ToString())
                        .Replace("[PrecioUnitario]", "$ " + item.PrecioUnitario.ToString("N2", culture))
                        .Replace("[Total]", "$ " + item.Total.ToString("N2", culture));
                        row = row.Replace("[Descripcion]", item.NombreArticulo);
                        sb.AppendLine(row);
                    }
                    body.Replace("[PEDIDO]", idPedido.ToString());
                    body.Replace("[Detalle]", sb.ToString());
                    body.Replace("[Total]", "$ " + pedido.TotalComprobante.ToString("N2", culture));
                    var emp = _empBC.GetPorId(pedido.IdEmpresa);
                    body.Replace("[EMPRESA]", emp.Nombre);
                    if (!string.IsNullOrEmpty(emp.Logo)) { body.Replace("[LOGOEMPRESA]", emp.Logo); }
                    else { body.Replace("[LOGOEMPRESA]", urlImage + "SinLogo.png"); }
                    if (!string.IsNullOrEmpty(emp.UrlSite)) { body.Replace("[WEBEMPRESA]", emp.UrlSite); }
                    else { body.Replace("[WEBEMPRESA]", "#"); }
                    //[LOGOEMPRESA] = "http://66.97.46.18:52291/Resources/isologo_transparent.png"
                    //[WEBEMPRESA] = "https://soft-house.com.ar/"

                }

                body.Replace("[FECHA_HORA_COMPROBANTE]", fechaComprobante);

            }
            else if (origen == "collection")
            {
                var bodypayment = new StringBuilder(System.IO.File.ReadAllText(payment));
                Int32.TryParse(id, out int idRecibo);
                Cobranza recibo = new Cobranza();
                ReciboDAC reciboDAC = new ReciboDAC();
                CurrentAccountsDAC _compDAC = new CurrentAccountsDAC();
                DetallePagosRecibosDAC _detPagDAC = new DetallePagosRecibosDAC();
                if (idRecibo > 0)
                {
                    recibo = reciboDAC.GetById(idRecibo);
                    nombre = recibo.NombreCliente;
                    if (recibo.Details == null || recibo.Details.Count == 0)
                    {
                        recibo.Details = _compDAC.GetAllCurrentAccounts(recibo.Id);
                    }
                    if (recibo.Payments == null || recibo.Payments.Count == 0)
                    {
                        recibo.Payments = _detPagDAC.GetAllDetallePagosRecibos(recibo.Id);
                    }

                    fechaComprobante = recibo.Fecrec.Value.ToString("dd/MM/yyyy");
                    var sb = new StringBuilder();
                    foreach (var item in recibo.Details)
                    {
                        var row = bodyDetails.ToString();
                        row = row.Replace("[Comprobante]", item.Comprobante)
                        .Replace("[Vencimiento]", item.FechaVencimiento)
                        .Replace("[ImportePagado]", "$ " + item.ImportePagado.ToString("N2", culture));
                        row = row.Replace("[Descripcion]", item.Descripcion);
                        sb.AppendLine(row);
                    }
                    body.Replace("[DETALLECOMPROBANTES]", sb.ToString());
                    sb = new StringBuilder();

                    foreach (var item in recibo.Payments)
                    {
                        var row = bodypayment.ToString();

                        row = row.Replace("[NomprePago]", item.CodigoPago == 3 ? "CHEQUE DE TERCERO"
                            : item.CodigoPago == 4 ? "MERCADO PAGO"
                            : item.CodigoPago == 5 ? "TRANSFERENCIA BANCARIA" : "CONTADO EFECTIVO")
                       .Replace("[TotalPago]", "$ " + item.TotalPago.ToString("N2", culture));

                        sb.AppendLine(row);
                    }
                    body.Replace("[DETALLEMEDIOS]", sb.ToString());
                    body.Replace("[FECHARECIBO]", fechaComprobante);
                    body.Replace("[TOTALRECIBO]", "$ " + recibo.TotalRecibo.ToString("N2", culture));
                    var emp = _empBC.GetPorId(recibo.IdEmpresa);
                    body.Replace("[EMPRESA]", emp.Nombre);
                    if (!string.IsNullOrEmpty(emp.Logo)) { body.Replace("[LOGOEMPRESA]", emp.Logo); }
                    else { body.Replace("[LOGOEMPRESA]", urlImage + "SinLogo.png"); }
                    if (!string.IsNullOrEmpty(emp.UrlSite)) { body.Replace("[WEBEMPRESA]", emp.UrlSite); }
                    else { body.Replace("[WEBEMPRESA]", "#"); }

                }

            }

            body.Replace("[NOMBRE]", nombre);
            body.Replace("[YEAR]", DateTime.Now.ToString("yyyy"));



            string fullNameInput = fullNameOutput.Replace("pdf", "html");

            try
            {
                if (File.Exists(fullNameInput))
                { File.Delete(fullNameInput); }

            }
            catch
            {
            }
            UtilDAC.WriteAllText(fullNameInput, body.ToString());

            byte[] pdfBytes = null;

            try
            {
                var htmlToPdf = new NReco.PdfGenerator.HtmlToPdfConverter();
                htmlToPdf.GeneratePdfFromFile(fullNameInput, null, fullNameOutput);
                pdfBytes = htmlToPdf.GeneratePdfFromFile(fullNameInput, null);
            }
            catch (Exception ex)
            {
                var LblMessage = "An error occurred: " + ex.Message;
            }

            //string patronBusqueda = "pedido*.pdf";
            //UtilBC.DeleteFileLog(pathResources, patronBusqueda);
            //patronBusqueda = "pedido*.html";
            //UtilBC.DeleteFileLog(pathResources, patronBusqueda);

            //Hay que encontrar otro momento ralentiza el proceso

            return pdfBytes;


        }
        [Route("api/GetPersona/{cuit}")]
        [HttpGet]
        public PersonaAFIP GetPersona(long cuit)
        {
            if (cuit > 0)
            {
                var persona = new PersonaAFIP();
                Task<PersonaAFIP> response = Task.Run(async () => await ObtenerPersonaAFIP(cuit));
                response.Wait();
                persona = response.Result;

                return persona;
            }
            else
                return new PersonaAFIP
                {
                    errorRegimenGeneral = new ErrorGeneral
                    {
                        mensaje = " No existe persona con el CUIT " + cuit
                    }
                };
        }

        private async Task<PersonaAFIP> ObtenerPersonaAFIP(long cuit)
        {
            var path = AspNetUtils.GetSetting("PATH_RESOURCES");
            PersonaAFIP persona = new PersonaAFIP();
            try
            {
                string baseUrl = AspNetUtils.GetSetting("UrlFEApi") + "GetPersona/?cuit=" + cuit;
                using (var client = new System.Net.Http.HttpClient())
                {
                    CultureInfo provider = CultureInfo.CreateSpecificCulture("es-AR");

                    var cliresponse = await client.GetAsync(baseUrl);
                    var responseJson = await cliresponse.Content.ReadAsStringAsync();

                    JsonSerializerSettings jsonSetting = new JsonSerializerSettings
                    {
                        NullValueHandling = NullValueHandling.Ignore,
                        DefaultValueHandling = DefaultValueHandling.Ignore,
                        DateFormatHandling = DateFormatHandling.MicrosoftDateFormat
                    };
                    responseJson = responseJson.Replace("Field", "");
                    persona = JsonConvert.DeserializeObject<PersonaAFIP>(responseJson, jsonSetting);
                    //persona = UtilUI.Deserialize<PersonaAFIP>(responseJson, true);
                }


            }
            catch (Exception ex)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("==================================================================");
                sb.AppendLine("ERROR EN:" + ex.Source);
                sb.AppendLine("ERROR DESCRPCION:" + ex.Message);
                sb.AppendLine("ERROR DESCRPCION:" + ex.StackTrace);
                sb.AppendLine("==================================================================");
                sb.AppendLine("");

                var strReq = "";
                strReq = sb.ToString();

                var filename = path + "GetPersona_Error_" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".txt";

                UtilDAC.WriteAllText(filename, strReq);
                persona = new PersonaAFIP
                {
                    errorRegimenGeneral = new ErrorGeneral
                    {
                        mensaje = " Error obteniendo persona con el CUIT " + cuit,
                        error = new string[] { strReq }
                    }
                };

            }
            string patronBusqueda = "GetPersona_Error_*.txt";
            UtilDAC.DeleteFileLog(path, patronBusqueda);

            return persona;
        }
        [Route("api/BugFileMobile/{fileName}")]
        [HttpGet]
        public string BugFileMobile(string fileName)
        {
            var returnValue = "";
            string pathResources = AspNetUtils.GetSetting("PATH_RESOURCES");
            const Int32 BufferSize = 128;
            using (var fileStream = File.OpenRead(pathResources + fileName.Trim().ToUpper() + ".TXT"))
            using (var streamReader = new StreamReader(fileStream, Encoding.UTF8, true, BufferSize))
            {
                String line;
                while ((line = streamReader.ReadLine()) != null)
                {
                    var array = line.Split("|".ToCharArray());
                    if (fileName.Trim().ToUpper() == "ARTICULO" && array.Length != 14)
                    { returnValue = "Bad Record " + line; break; }


                }


            }
            return returnValue;
        }
        [Route("api/TableIsBlocked/{entidad}/{idEmpresa}")]
        [HttpGet]
        public bool GetTableIsBlocked(string entidad, int idEmpresa = 0)
        {
            var returnValue = false;
            try
            {
                if (!string.IsNullOrEmpty(entidad) && idEmpresa > 0)
                {
                    entidad = entidad.ToUpper().Trim();
                    returnValue = _gatewayBC.GetTableIsBlocked(entidad, idEmpresa);
                }


            }
            catch
            {
                returnValue = false;
            }
            return returnValue;
        }
        [Route("api/TableBlocked/{entidad}/{idEmpresa}/{blocked}/{motivo}/{apporigen}")]
        [HttpGet]
        public void SetTableBlocked(string entidad, int idEmpresa = 0, int blocked = 0, string motivo = "Actualización", string apporigen = "Integrador")
        {
            try
            {
                if (!string.IsNullOrEmpty(entidad) && idEmpresa > 0)
                {
                    entidad = entidad.ToUpper().Trim();
                    _gatewayBC.SetTableBlocked(entidad, idEmpresa, blocked==1, motivo, apporigen);
                }


            }
            catch
            {
            }
        }
        [HttpPost]
        [Route("api/returnpedido")]
        public IHttpActionResult ReturnPedido([FromBody] PedidoResult data)
        {
            if (data == null || string.IsNullOrEmpty(data.ResultTransaction))
                return BadRequest("Payload inválido");

            // Procesar el log recibido
            return Ok(new
            {
                status = "recibido",
                Id = data.Id,
                log = data.ResultTransaction,
                pedidoId = data.Pedido.Id,
            });
        }

        //[Route("api/LastPendingSettlement/{idEmpresa}")]
        #endregion    

        #region MAP MODEL TO ENTITY TO MODEL
        private CobranzaModel MapEntityToModel(Cobranza cobranza)
        {
            return new CobranzaModel
            {
                Id = cobranza.Id,
                IdCliente = Convert.ToInt32(cobranza.IdCliente),
                NombreCliente = cobranza.NombreCliente,
                CuitCliente = cobranza.CuitCliente,
                FechaRecibo = cobranza.Fecrec,
                Latitud = cobranza.Latitud,
                Longitud = cobranza.Longitud,
                TotalRecibo = cobranza.TotalRecibo,
                IdUsuario = cobranza.IdUsuario,
                IdSucursal = cobranza.IdSucursal,
                IdEmpresa = cobranza.IdEmpresa,
                Enviado = cobranza.Enviado,
                Details = MapEntityToModel(cobranza.Details.ToList()),
                Payments = MapEntityToModel(cobranza.Payments.ToList()),
                NombreUsuario = _userBC.GetPorId(cobranza.IdUsuario).Nombre,
                NumeroSiga = cobranza.NumeroSiga,
                Observacion=cobranza.Observacion,
                NroVendedor = cobranza.NroVendedor,
                CreateDate = cobranza.CreateDate,
                IsDirectSale = cobranza.IsDirectSale,
                IdWorkDay = cobranza.IdWorkDay,
                LatitudCliente=cobranza.LatitudCliente,
                LongitudCliente = cobranza.LongitudCliente,
                RecargoPunitorio = cobranza.RecargoPunitorio,
                DescuentoOtorgado = cobranza.DescuentoOtorgado
            };
        }
        private List<NoCompraModel> MapEntityToModel(List<NoCompra> notBuylst)
        {
            List<NoCompraModel> lstmodel = new List<NoCompraModel>();
            notBuylst.ForEach(x =>
            {
                lstmodel.Add(MapEntityToModel(x));
            });
            return lstmodel;
        }
        private IList<CurrentAccountsModel> MapEntityToModel(List<CurrentAccounts> currentAccounts)
        {
            List<CurrentAccountsModel> lstmodel = new List<CurrentAccountsModel>();
            currentAccounts.ForEach(x =>
            {
                lstmodel.Add(MapEntityToModel(x));
            });
            return lstmodel;
        }
        private NoCompra MapModelToEntity(NoCompraModel model)
        {

            return new NoCompra
            {
                Id = model.Id,
                IdCliente = model.IdCliente,
                NombreCliente = model.NombreCliente,
                Motivo = _ouputBC.GetMotimoById(model.IdMotivo),
                IdUsuario = model.IdUsuario,
                Latitud = model.Latitud,
                Longitud = model.Longitud,
                Enviado = model.Enviado,
                FechaMotivo=model.FechaMotivo,
                IdEmpresa=model.IdEmpresa,
                Nota=model.Nota,
                IdSucursal = model.IdSucursal,
                NroVendedor=model.NroVendedor,
                IsDirectSale = model.IsDirectSale,
                IdWorkDay = model.IdWorkDay,
                LatitudCliente = model.LatitudCliente,
                LongitudCliente = model.LongitudCliente,
                IdZona = model.IdZona,
            };
        }
        private NoCompraModel MapEntityToModel(NoCompra model) => new NoCompraModel
        {
            Id = model.Id,
            FechaMotivo = model.FechaMotivo,
            IdCliente = model.IdCliente,
            NombreCliente = model.NombreCliente,
            IdMotivo = model.Motivo.Id,
            NombreMotivo = model.Motivo.Nombre,
            IdUsuario = model.IdUsuario,
            Latitud = model.Latitud,
            Longitud = model.Longitud,
            Enviado = model.Enviado,
            IdEmpresa=model.IdEmpresa,
            Nota = model.Nota,
                IdSucursal = model.IdSucursal,
            NombreUsuario = _userBC.GetPorId(model.IdUsuario).Nombre,
            NroVendedor = model.NroVendedor,
            IsDirectSale = model.IsDirectSale,
            IdWorkDay = model.IdWorkDay,
            CreateDate = model.CreateDate,
            LatitudCliente = model.LatitudCliente,
            LongitudCliente = model.LongitudCliente


        };
        private CurrentAccountsModel MapEntityToModel(CurrentAccounts model) => new CurrentAccountsModel
        {
            Id = model.Id,
            IdCliente = model.IdCliente,
            NombreCliente = model.NombreCliente,
            ImportePagado = model.ImportePagado,
            FechaComprobante = model.FechaComprobante,
            FechaVencimiento = model.FechaVencimiento,
            TotalComprobante = model.TotalComprobante,
            CodigoNegocio = model.UnidadNegocio,
            Comprobante = model.Comprobante,
            NroCuota = model.NumeroCuota,
            Tipo = model.Tipo,
            Letra = model.Letra,
            Precom = model.Precom,
            Numero = model.Numero,
            IdRecibo = model.Recibo.Id,
            Descripcion = model.Descripcion,
            Cuotas = model.Cuotas,
            IdSucursal = model.IdSucursal
        };
        private IList<DetallePagosRecibosModel> MapEntityToModel(List<DetallePagosRecibos> detallePagosRecibos)
        {
            List<DetallePagosRecibosModel> lstmodel = new List<DetallePagosRecibosModel>();
            detallePagosRecibos.ForEach(x =>
            {
                lstmodel.Add(MapEntityToModel(x));
            });
            return lstmodel;
        }
        private DetallePagosRecibosModel MapEntityToModel(DetallePagosRecibos pago) => new DetallePagosRecibosModel
        {
            Id = pago.Id,
            CodigoPago = pago.CodigoPago,
            CheckNumber = pago.CheckNumber,
            CodigoBanco = pago.CodigoBanco,
            FechaPago = pago.FechaPago,
            FechaVencimiento = pago.FechaVencimiento,
            TotalPago = pago.TotalPago
        };
        private Cobranza MapModelToEntity(CobranzaModel cobranza)
        {
            return new Cobranza
            {
                Id=cobranza.Id,
                IdCliente = cobranza.IdCliente.ToString(),
                NombreCliente = cobranza.NombreCliente,
                CuitCliente = cobranza.CuitCliente,
                Fecrec = cobranza.FechaRecibo,
                Latitud=cobranza.Latitud,
                Longitud = cobranza.Longitud,
                TotalRecibo = cobranza.TotalRecibo,
                IdUsuario = cobranza.IdUsuario,
                IdSucursal = cobranza.IdSucursal,
                IdEmpresa = cobranza.IdEmpresa,
                Details = MapEntityToModel(cobranza.Details.ToList()),
                Payments = MapEntityToModel(cobranza.Payments.ToList()),
                NroVendedor = cobranza.NroVendedor,
                IsDirectSale = cobranza.IsDirectSale,
                IdWorkDay = cobranza.IdWorkDay,
                LatitudCliente=cobranza.LatitudCliente,
                LongitudCliente = cobranza.LongitudCliente,
                RecargoPunitorio = cobranza.RecargoPunitorio,
                DescuentoOtorgado = cobranza.DescuentoOtorgado,
                IdZona = cobranza.IdZona,
            };
        }
        private IList<DetallePagosRecibos> MapEntityToModel(List<DetallePagosRecibosModel> detallePagosRecibosModels)
        {
            List<DetallePagosRecibos> lstmodel = new List<DetallePagosRecibos>();
            detallePagosRecibosModels.ForEach(x =>
            {
                lstmodel.Add(MapEntityToModel(x));
            });
            return lstmodel;
        }
        private DetallePagosRecibos MapEntityToModel(DetallePagosRecibosModel pago) => new DetallePagosRecibos
        {
            Id=pago.Id,
            CodigoPago=pago.CodigoPago,
            CheckNumber = pago.CheckNumber,
            CodigoBanco=pago.CodigoBanco,
            FechaPago=pago.FechaPago,
            FechaVencimiento = pago.FechaVencimiento,
            TotalPago=pago.TotalPago
        };
        private IList<CurrentAccounts> MapEntityToModel(List<CurrentAccountsModel> currentAccountsModels)
        {
            List<CurrentAccounts> lstmodel = new List<CurrentAccounts>();
            currentAccountsModels.ForEach(x =>
            {
                lstmodel.Add(MapEntityToModel(x));
            });
            return lstmodel;
        }
        private CurrentAccounts MapEntityToModel(CurrentAccountsModel model)
        {
            var account= new CurrentAccounts
            {
                Id = model.Id,
                IdCliente = model.IdCliente,
                NombreCliente = model.NombreCliente,
                ImportePagado = model.ImportePagado,
                FechaComprobante = model.FechaComprobante,
                FechaVencimiento = model.FechaVencimiento,
                TotalComprobante = model.TotalComprobante,
                UnidadNegocio = model.CodigoNegocio,
                Comprobante = model.Comprobante,
                Descripcion=model.Descripcion,
                NumeroCuota = model.NroCuota,
                Tipo = model.Tipo,
                Letra = model.Letra,
                Precom = model.Precom,
                Numero = model.Numero,
                //Cuotas = model.Cuotas,
                IdSucursal = model.IdSucursal

            };
            if(model.IdRecibo> 0)
            {
                ReciboDAC _reciboDac = new ReciboDAC();
                account.Recibo = _reciboDac.GetById(model.IdRecibo);
            }
            return account;
        }
        private Pedidos MapModelToEntity(PedidoModel pedido) => new Pedidos
        {
            TotalDescuento = pedido.TotalDescuento,
            IdCliente = pedido.IdCliente,
            IdSucursal = pedido.IdSucursal,
            IdUsuario = pedido.IdUsuario,
            Convta = pedido.Codvta,
            Destino = pedido.Destino,
            EmailProporcionado = pedido.EmailProporcionado,
            FechaPedido = pedido.FechaPedido,
            Id = pedido.Id,
            Impint = pedido.Impint,
            Items = MapEntityToModel(pedido.Items.ToList()),
            Latitud=pedido.Latitud,
            Longitud=pedido.Longitud,
            TotalNeto=pedido.TotalNeto,
            Nota=pedido.Nota,
            TelefonoProporcionado=pedido.TelefonoProporcionado,
            TotalItems=pedido.TotalItems,
            TotalRecargo=pedido.TotalRecargo,
            TotalComprobante=pedido.TotalComprobante,
            IdEmpresa = pedido.IdEmpresa,
            Enviado=pedido.Enviado,
            IdLista= pedido.IdLista,
            NombreCliente=pedido.NombreCliente,
            NroVendedor=pedido.NroVendedor,
            IsDirectSale = pedido.IsDirectSale,
            IdWorkDay=pedido.IdWorkDay,
            LatitudCliente = pedido.LatitudCliente,
            LongitudCliente = pedido.LongitudCliente,
            IdZona=pedido.IdZona,
            Token=pedido.Token,
            ImpperIIBB=pedido.ImpperIIBB,
            PorperIIBB=pedido.PorperIIBB

        };
        private List<DetallePedidos> MapEntityToModel(List<DetallePedidoModel> detallePedidoModels)
        {
            List<DetallePedidos> lstmodel = new List<DetallePedidos>();
            detallePedidoModels.ForEach(x =>
            {
                lstmodel.Add(MapEntityToModel(x));
            });
            return lstmodel;
        }
        private DetallePedidos MapEntityToModel(DetallePedidoModel detalle)
        {
            return new DetallePedidos { 
                Cantidad=detalle.Cantidad,
                CodigoArticulo=detalle.CodigoArticulo,
                CodigoBarra=detalle.CodigoBarra,
                Id =detalle.Id,
                PrecioUnitario=detalle.PrecioUnitario,
                Total=detalle.Total,
                CostoNeto=detalle.CostoNeto,
                Descuento = detalle.Descuento,
                ImpInt = detalle.ImpInt,
                Poriva = detalle.Poriva,
                IsITF = detalle.IsITF,
                NombreArticulo=detalle.NombreArticulo
            };
        }
        Etiqueta MapModelToEntity(EtiquetaModel etiqueta)
        {
            if (string.IsNullOrEmpty(etiqueta.NombreDeposito))
                etiqueta.NombreDeposito = "";

            return new Etiqueta
            {
                Id = etiqueta.Id,
                Cantidad = etiqueta.Cantidad,
                CodigoArticulo = etiqueta.CodigoArticulo,
                CodigoBarra = etiqueta.CodigoBarra,
                DescripcionArticulo = etiqueta.DescripcionArticulo,
                Fecha = etiqueta.Fecha,
                IdUsuario = etiqueta.IdUsuario,
                IdDeposito = etiqueta.IdDeposito,
                Impresa = etiqueta.Impresa,
                IdLista = etiqueta.IdLista,
                NombreDeposito = etiqueta.NombreDeposito.Replace("Depósito ", ""),
                Total = etiqueta.Total
            };
        }
        private List<EtiquetaModel> MapEntityToModel(List<Etiqueta> lstetiquetas)
        {
            List<EtiquetaModel> lstmodel = new List<EtiquetaModel>();
            for (int i = 0; i < lstetiquetas.Count; i++)
            {
                var etiqueta = lstetiquetas[i];
                lstmodel.Add(MapEntityToModel(etiqueta));

            }
            //lstetiquetas.ForEach(x =>
            //{
            //    lstmodel.Add(MapEntityToModel(x));
            //});
            return lstmodel;
        }
        private List<CobranzaModel> MapEntityToModel(List<Cobranza> reclst)
        {
            List<CobranzaModel> lstmodel = new List<CobranzaModel>();
            reclst.ForEach(x =>
            {
                lstmodel.Add(MapEntityToModel(x));
            });
            return lstmodel;
        }
        private List<PedidoModel> MapEntityToModel(List<Pedidos> pedlst)
        {
            List<PedidoModel> lstmodel = new List<PedidoModel>();
            pedlst.ForEach(x =>
            {
                lstmodel.Add(MapEntityToModel(x));
            });
            return lstmodel;
        }
        private PedidoModel MapEntityToModel(Pedidos pedido) => new PedidoModel
        {
            TotalDescuento = pedido.TotalDescuento,
            IdCliente = pedido.IdCliente,
            IdSucursal = pedido.IdSucursal,
            IdUsuario = pedido.IdUsuario,
            Codvta = pedido.Convta,
            Destino = pedido.Destino,
            EmailProporcionado = pedido.EmailProporcionado,
            FechaPedido = pedido.FechaPedido,
            Id = pedido.Id,
            Impint = pedido.Impint,
            Items = MapEntityToModel(pedido.Items.ToList()),
            Latitud = pedido.Latitud,
            Longitud = pedido.Longitud,
            TotalNeto = pedido.TotalNeto,
            Nota = pedido.Nota,
            TelefonoProporcionado = pedido.TelefonoProporcionado,
            TotalItems = pedido.TotalItems,
            TotalRecargo = pedido.TotalRecargo,
            TotalComprobante = pedido.TotalComprobante,
            IdEmpresa = pedido.IdEmpresa,
            Enviado = pedido.Enviado,
            IdLista = pedido.IdLista,
            NombreCliente=pedido.NombreCliente,
            NombreUsuario = _userBC.GetPorId(pedido.IdUsuario).Nombre,
            NroVendedor = pedido.NroVendedor,
            IsDirectSale = pedido.IsDirectSale,
            IdWorkDay = pedido.IdWorkDay,
            CreateDate = pedido.CreateDate,
            LatitudCliente = pedido.LatitudCliente,
            LongitudCliente = pedido.LongitudCliente,
            IdZona = pedido.IdZona,
            ImpperIIBB=pedido.ImpperIIBB,
            PorperIIBB=pedido.PorperIIBB
        };
        private IList<DetallePedidoModel> MapEntityToModel(List<DetallePedidos> detallePedido)
        {
            List<DetallePedidoModel> lstmodel = new List<DetallePedidoModel>();
            detallePedido.ForEach(x =>
            {
                lstmodel.Add(MapEntityToModel(x));
            });
            return lstmodel;
        }
        private DetallePedidoModel MapEntityToModel(DetallePedidos detalle)
        {
            return new DetallePedidoModel
            {
                Cantidad = detalle.Cantidad,
                CodigoArticulo = detalle.CodigoArticulo,
                CodigoBarra = detalle.CodigoBarra,
                Id = detalle.Id,
                PrecioUnitario = detalle.PrecioUnitario,
                Total = detalle.Total,
                CostoNeto = detalle.CostoNeto,
                Descuento = detalle.Descuento,
                ImpInt = detalle.ImpInt,
                Poriva = detalle.Poriva,
                IsITF = detalle.IsITF,
                IdPedido=detalle.Pedido.Id,
                NombreArticulo=detalle.NombreArticulo
                
            };
        }
        private JornadaLaboral MapModelToEntity(JornadaLaboralModel workday)
        {
            return new JornadaLaboral
            {
                Id=workday.Id,
                CantidadNoCompra = workday.CantidadNoCompra,
                CantidadPedido = workday.CantidadPedido,
                CantidadRecibo = workday.CantidadRecibo,
                CodigoVendedor = workday.CodigoVendedor,
                CodigoZona = workday.CodigoZona,
                Empresa = _empBC.GetPorId(workday.IdEmpresa),
                FechaApertura = workday.FechaApertura,
                FechaCierre = workday.FechaCierre,
                MontoApertura = workday.MontoApertura,
                TotalPedido = workday.TotalPedido,
                TotalRecibo = workday.TotalRecibo,
                Usuario = _userBC.GetPorId(workday.IdUsuario)
            };
        }

        private List<RemitoInternoModel> MapEntityToModel(List<RemitoInterno> remitos)
        {
            List<RemitoInternoModel> lstmodel = new List<RemitoInternoModel>();
            remitos.ForEach(x =>
            {
                lstmodel.Add(MapEntityToModel(x));
            });
            return lstmodel;
        }
        private List<DevolucionMercaderiaModel> MapEntityToModel(List<DevolucionMercaderia> devoluciones)
        {
            List<DevolucionMercaderiaModel> lstmodel = new List<DevolucionMercaderiaModel>();
            devoluciones.ForEach(x =>
            {
                lstmodel.Add(MapEntityToModel(x));
            });
            return lstmodel;
        }
        private List<RecepcionMercaderiaModel> MapEntityToModel(List<RecepcionMercaderia> recepciones)
        {
            List<RecepcionMercaderiaModel> lstmodel = new List<RecepcionMercaderiaModel>();
            recepciones.ForEach(x =>
            {
                lstmodel.Add(MapEntityToModel(x));
            });
            return lstmodel;
        }
        private List<InventarioModel> MapEntityToModel(List<Inventario> inventarios)
        {
            List<InventarioModel> lstmodel = new List<InventarioModel>();
            inventarios.ForEach(x =>
            {
                lstmodel.Add(MapEntityToModel(x));
            });
            return lstmodel;
        }

        private InventarioModel MapEntityToModel(Inventario entity)
        {
            return new InventarioModel { 
                CodigoArticulo = entity.CodigoArticulo,
                CodigoDeposito = entity.CodigoDeposito,
                CostoFinal = entity.CostoFinal,
                CostoNeto = entity.CostoNeto,
                Enviado = entity.Enviado,
                Fecha = entity.Fecha,
                IdEmpresa = entity.IdEmpresa,
                IdUsuario = entity.IdUsuario,
                ImpuestosInternos = entity.ImpuestosInternos,
                NombreArticulo = _gatewayBC.GetArticuloPorCodigo(entity.CodigoArticulo
                , entity.IdEmpresa, entity.CodigoDeposito).Descripcion,
                NombreDeposito = _gatewayBC.GetDepositoPorCodigo(entity.CodigoDeposito, entity.IdEmpresa).NombreDeposito,
                Numero = entity.Numero,
                PorcentajeIva = entity.PorcentajeIva,
                StockActual = entity.StockActual,
                StockAnterior = entity.StockAnterior,
                StockInicial = entity.StockInicial,
                UnidadInicial = entity.UnidadInicial,
                VentaFinal = entity.VentaFinal,
                VentaNeta = entity.VentaNeta
                
            };
        }

        private RemitoInternoModel MapEntityToModel(RemitoInterno entity)
        {
            return new RemitoInternoModel
            {
                Id = entity.Id,
                CountRecord = entity.CountRecord,
                DepositoDestino = entity.DepositoDestino,
                DepositoOrigen = entity.DepositoOrigen,
                Enviado = entity.Enviado,
                Fecha = entity.Fecha,
                IdEmpresa = entity.IdEmpresa,
                IdUsuario = entity.IdUsuario,
                Items = MapEntityToModel(entity.Items.ToList()),
                Letra = entity.Letra,
                NombreDepositoDestino = entity.NombreDepositoDestino,
                NombreDepositoOrigen = entity.NombreDepositoOrigen,
                NroLink = entity.NroLink,
                Numero = entity.Numero,
                Observacion = entity.Observacion,
                Precom = entity.Precom,
                Tipo = entity.Tipo,
                Total = entity.Total,
                TotalCantidad = entity.TotalCantidad,
                TotalIva = entity.TotalIva,
                TotalNeto = entity.TotalNeto
            };
        }
        private DevolucionMercaderiaModel MapEntityToModel(DevolucionMercaderia entity)
        {
            return new DevolucionMercaderiaModel
            {
                Id = entity.Id,
                CodigoDeposito = entity.CodigoDeposito,
                CodigoProveedor = entity.CodigoProveedor,
                CreateDate = entity.CreateDate,
                Enviado = entity.Enviado,
                Fecha = entity.Fecha,
                FechaDevolucion = entity.FechaDevolucion,
                IdEmpresa = entity.IdEmpresa,
                IdSucursal = entity.IdSucursal,
                IdUsuario = entity.IdUsuario,
                ImporteIVA = entity.ImporteIVA,
                Items = MapEntityToModel(entity.Items.ToList()),
                Letra = entity.Letra,
                LetraNC = entity.LetraNC,
                NombreDeposito = entity.NombreDeposito,
                NombreProveedor = entity.NombreProveedor,
                Numero = entity.Numero,
                NumeroDevolucion = entity.NumeroDevolucion,
                NumeroNC = entity.NumeroNC,
                NumeroOrden = entity.NumeroOrden,
                Observacion = entity.Observacion,
                OrigenDevolucion = entity.OrigenDevolucion,
                Precom = entity.Precom,
                PrecomNC = entity.PrecomNC,
                Tipo = entity.Tipo,
                TipoNC = entity.TipoNC,
                Total = entity.Total,
                TotalNeto = entity.TotalNeto,
                Destino=entity.Destino,
            };
        }
        private RecepcionMercaderiaModel MapEntityToModel(RecepcionMercaderia entity)
        {
            return new RecepcionMercaderiaModel
            {
                Id = entity.Id,
                CodigoDeposito = entity.CodigoDeposito,
                CodigoProveedor = entity.CodigoProveedor,
                NombreDeposito = entity.NombreDeposito,
                NombreProveedor = entity.NombreProveedor,
                CreateDate = entity.CreateDate,
                Enviado = entity.Enviado,
                Fecha = entity.Fecha,
                FechaRecepcion = entity.FechaRecepcion,
                IdEmpresa = entity.IdEmpresa,
                IdSucursal = entity.IdSucursal,
                IdUsuario = entity.IdUsuario,
                ImporteIVA = entity.ImporteIVA,
                Items = MapEntityToModel(entity.Items.ToList()),
                Letra = entity.Letra,
                Numero = entity.Numero,
                NumeroRecepcion = entity.NumeroRecepcion,
                NumeroOrden = entity.NumeroOrden,
                OrigenRecepcion = entity.OrigenRecepcion,
                Precom = entity.Precom,
                Tipo = entity.Tipo,
                Total = entity.Total,
                TotalNeto = entity.TotalNeto,
                Destino=entity.Destino,
                HoraEntrega=entity.HoraEntrega
            };
        }
        private List<DetalleRemitoInternoModel> MapEntityToModel(List<DetalleRemitoInterno> items)
        {
            List<DetalleRemitoInternoModel> lstmodel = new List<DetalleRemitoInternoModel>();
            items.ForEach(x =>
            {
                lstmodel.Add(MapEntityToModel(x));
            });
            return lstmodel;
        }
        private List<DetalleDevolucionMercaderiaModel> MapEntityToModel(List<DetalleDevolucionMercaderia> items)
        {
            List<DetalleDevolucionMercaderiaModel> lstmodel = new List<DetalleDevolucionMercaderiaModel>();
            items.ForEach(x =>
            {
                lstmodel.Add(MapEntityToModel(x));
            });
            return lstmodel;
        }
        private List<DetalleRecepcionMercaderiaModel> MapEntityToModel(List<DetalleRecepcionMercaderia> items)
        {
            List<DetalleRecepcionMercaderiaModel> lstmodel = new List<DetalleRecepcionMercaderiaModel>();
            items.ForEach(x =>
            {
                lstmodel.Add(MapEntityToModel(x));
            });
            return lstmodel;
        }
        private DetalleRemitoInternoModel MapEntityToModel(DetalleRemitoInterno detalle)
        {
            return new DetalleRemitoInternoModel
            {
                Cantidad = detalle.Cantidad,
                CodigoArticulo = detalle.CodigoArticulo,
                CodigoBarra = detalle.CodigoBarra,
                FechaElaboracion = detalle.FechaElaboracion,
                FechaVencimiento = detalle.FechaVencimiento,
                Id = detalle.Id,
                IdRemito = detalle.Remito.Numero,
                ImporteIva = detalle.ImporteIva,
                Neto = detalle.Neto,
                PorcentajeIva = detalle.PorcentajeIva,
                PrecioUnitario = detalle.PrecioUnitario,
                Total = detalle.Total,
                Unidades = detalle.Unidades,
                NombreArticulo = detalle.NombreArticulo
            };
        }
        private DetalleDevolucionMercaderiaModel MapEntityToModel(DetalleDevolucionMercaderia detalle)
        {
            return new DetalleDevolucionMercaderiaModel
            {
                Cantidad = detalle.Cantidad,
                CodigoArticulo = detalle.CodigoArticulo,
                CodigoBarra = detalle.CodigoBarra,
                FechaElaboracion = detalle.FechaElaboracion,
                FechaVencimiento = detalle.FechaVencimiento,
                Id = detalle.Id,
                PorcentajeIva = detalle.PorcentajeIva,
                PrecioUnitario = detalle.PrecioUnitario,
                Total = detalle.Total,
                Unidades = detalle.Unidades,
                CantidadBonificada = detalle.CantidadBonificada,
                Costo = detalle.Costo,
                NroItem = detalle.NroItem,
                NumeroDevolucion = detalle.Devolucion.NumeroDevolucion,
                UnidadxBulto = detalle.UnidadxBulto,
                NombreArticulo = detalle.NombreArticulo
            };
        }
        private DetalleRecepcionMercaderiaModel MapEntityToModel(DetalleRecepcionMercaderia detalle)
        {
            return new DetalleRecepcionMercaderiaModel
            {
                Cantidad = detalle.Cantidad,
                CodigoArticulo = detalle.CodigoArticulo,
                CodigoBarra = detalle.CodigoBarra,
                FechaElaboracion = detalle.FechaElaboracion,
                FechaVencimiento = detalle.FechaVencimiento,
                Id = detalle.Id,
                PorcentajeIva = detalle.PorcentajeIva,
                PrecioUnitario = detalle.PrecioUnitario,
                Total = detalle.Total,
                Unidades = detalle.Unidades,
                CantidadBonificada = detalle.CantidadBonificada,
                NroItem = detalle.NroItem,
                NumeroRecepcion = detalle.Recepcion.NumeroRecepcion,
                UnidadxBulto = detalle.UnidadxBulto,
                CantidadPedida = detalle.CantidadPedida,
                NombreArticulo = detalle.NombreArticulo
            };
        }
        private EtiquetaModel MapEntityToModel(Etiqueta entity)
        {
            var codsuc = 1;
            var usuario = _userBC.GetPorId(entity.IdUsuario);
            if (usuario.Sucursal != null)
                codsuc=usuario.Sucursal.CodigoInterno;

            return new EtiquetaModel
            {
                Id = entity.Id,
                Cantidad = entity.Cantidad,
                CodigoArticulo = entity.CodigoArticulo,
                CodigoBarra = entity.CodigoBarra,
                DescripcionArticulo = entity.DescripcionArticulo,
                Fecha = entity.Fecha,
                IdUsuario = entity.IdUsuario,
                IdDeposito = entity.IdDeposito,
                Impresa = entity.Impresa,
                IdLista = entity.IdLista,
                NombreDeposito = entity.NombreDeposito,
                CodigoSucursal = codsuc,
                Total = entity.Total

            };
        }
        #endregion


    }
    public class HttpActionResult : IHttpActionResult
    {
        private readonly string _message;
        private readonly HttpStatusCode _statusCode;

        public HttpActionResult(HttpStatusCode statusCode, string message)
        {
            _statusCode = statusCode;
            _message = message;
        }

        public Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
        {
            HttpResponseMessage response = new HttpResponseMessage(_statusCode)
            {
                Content = new StringContent(_message),
                ReasonPhrase = _message
                
            };
            return Task.FromResult(response);
        }
    }
}
