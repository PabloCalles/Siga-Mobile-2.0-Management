using Google.Protobuf.WellKnownTypes;
using Newtonsoft.Json;
using PagedList;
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
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Utils;
using static OfficeOpenXml.ExcelErrorValue;

namespace Softhouse.SigaMobile.Management.Controllers
{
    [SessionTimeout]
    public class DashboardController : Controller
    {

        UsuarioBC _userBC = new UsuarioBC();
        InputBC _inputBC = new InputBC();
        public decimal TotalVentas { get; set; }
        public decimal TotalTarjetas { get; set; }
        public decimal TotalCupones { get; set; }
        public List<IndicadorVentaResponse> VentasSucursal { get; set; }
        public bool WithoutApi { get; set; }
        public int IdEmpresa { get; set; }
        // GET: Usuarios
        public ActionResult Index(TableroModel tablero)
        {
            /*
                TIPCOM	ORDER
                VTADPTO	1
                VTAMDP	2
                VTASUC	3
                CZAMDP	4
                CUPTAR	5
                PGOMDP	6
                VTAVEN	7
                SALCTE	8
                VTAMAR	8
                SALPRO	9
                VTAPRO	9
                VTACAJ	10
                RIR	    11
                RIP	    12
                RQR	    13
                RQP	    14
                RM	    15
                DM	    16
                INV	    17
                OCR	    18
                OCP	    19
                EG	    20
                VALSTK	21
                OBJSUC	22
                TARUSU	23
                VTATAR  24
             * */
            var indicadores = new List<IndicadorModel>();
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(Environment.NewLine + "FECHA :" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + Environment.NewLine);
            sb.AppendLine("INICIO; " + DateTime.Now.ToString("HH:mm:ss"));
            var user = new UsuarioModel();
            if (Session["_user"] != null)
            {
                user = (UsuarioModel)Session["_user"];
                var empresa = (EmpresaModel)Session["_Empresa_"];
                string baseUrl = user.UrlApi;

                //if (Debugger.IsAttached)
                //    baseUrl = "http://localhost:5550/ApiService.svc";

                IdEmpresa = user.IdEmpresa;
                WithoutApi = user.WithoutApi && empresa.WithoutApiPanel;

                

                if (WithoutApi) { baseUrl = AspNetUtils.GetSetting("URIWEBAPI"); }

                var isVtaDirecta = Security.TienePermiso(Security.Permisos.VentaDirecta, user)
                                    ||Security.TienePermiso(Security.Permisos.GenerarPedidoVtaDirecta, user)
                                    || Security.TienePermiso(Security.Permisos.GenerarCobranzaVtaDirecta, user)
                                    || Security.TienePermiso(Security.Permisos.GenerarNoCompraVtaDirecta, user)
                                    || Security.TienePermiso(Security.Permisos.ConsultarClientesVtaDirecta, user);



                tablero.ValorizeStockWith = (int)empresa.ValorizeStockWith;
                ViewBag.IdSucursal = 0;
                ViewBag.Sucursales = (IEnumerable<NumericValueSelectListItem>)GetSucursalesCombo(user.IdEmpresa, user.IsBackdoor || user.IsSuperUser);
                Session["sucur"] = ViewBag.Sucursales;
                sb.AppendLine("GetSucursalesCombo; " + DateTime.Now.ToString("HH:mm:ss"));

                ViewBag.SucursalesDestino = (IEnumerable<NumericValueSelectListItem>)GetSucursalesCombo(user.IdEmpresa, user.IsBackdoor || user.IsSuperUser);
                Session["sucurDestino"] = ViewBag.SucursalesDestino;
                sb.AppendLine("GetSucursalesComboDestino; " + DateTime.Now.ToString("HH:mm:ss"));
                ViewBag.Depositos = new List<NumericValueSelectListItem>{
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Deposito",
                        Value = 0
                    }};
                Session["Depos"] = ViewBag.Depositos;

                ViewBag.DepositosDestino = new List<NumericValueSelectListItem>{
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Deposito",
                        Value = 0
                    }};
                Session["DeposDestino"] = ViewBag.DepositosDestino;

                //if (isVtaDirecta)
                //{
                //    ViewBag.ZonasDS = GetZonasCombo(baseUrl);
                //    Session["Zonas"] = ViewBag.ZonasDS;
                //    sb.AppendLine("GetZonasCombo; " + DateTime.Now.ToString("HH:mm:ss"));
                //}

                ViewBag.Departamentos = GetDepartamentosCombo(user);
                if (ViewBag.Departamentos!=null)
                {
                    Session["Departamentos"] = ViewBag.Departamentos;
                    sb.AppendLine("GetDepartamentosCombo; " + DateTime.Now.ToString("HH:mm:ss"));

                    ViewBag.Vendedores = GetVendedoresCombo(user);
                    Session["Vendedores"] = ViewBag.Vendedores;
                    sb.AppendLine("GetVendedoresCombo; " + DateTime.Now.ToString("HH:mm:ss"));

                    if (!tablero.FechaDesde.HasValue || tablero.FechaDesde == DateTime.MinValue)
                        tablero.FechaDesde = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
                    else if (tablero.FechaDesde.HasValue)
                        tablero.FechaDesde = new DateTime(tablero.FechaDesde.Value.Year, tablero.FechaDesde.Value.Month, tablero.FechaDesde.Value.Day, 0, 0, 0);
                    if (!tablero.FechaHasta.HasValue || tablero.FechaHasta == DateTime.MinValue)
                        tablero.FechaHasta = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 23, 59, 59);
                    else if (tablero.FechaHasta.HasValue)
                        tablero.FechaHasta = new DateTime(tablero.FechaHasta.Value.Year, tablero.FechaHasta.Value.Month, tablero.FechaHasta.Value.Day, 23, 59, 59);

                    if (ViewBag.Sucursales != null && ((IEnumerable<NumericValueSelectListItem>)ViewBag.Sucursales).ToList().Count > 0)
                    {
                        var tipcom = "";
                        tablero.Indicadores = new List<IndicadorModel>();
                        tablero.IdEmpresa = user.IdEmpresa;
                        try
                        {
                            if (WithoutApi)
                            {
                                tipcom = "EG";
                                tablero.IdUsuario = user.Id;

                                if (user.IsBackdoor || user.IsSuperUser)
                                    tablero.IdUsuario = 0;

                                if (Security.TienePermiso(Security.Permisos.EtiquetasGondola, user))
                                {
                                    GetEtiquetasGondola(tablero, AspNetUtils.GetSetting("URIWEBAPI"), tipcom);
                                    sb.AppendLine("GetEtiquetasGondola; " + DateTime.Now.ToString("HH:mm:ss"));
                                }
                                if (Security.TienePermiso(Security.Permisos.TareasCumplidas, user))
                                {
                                    tipcom = "TARUSU";
                                    GetAvanceTareasUsuarios(tablero, AspNetUtils.GetSetting("URIWEBAPI"), tipcom);
                                    sb.AppendLine("GetAvanceTareasUsuarios; " + DateTime.Now.ToString("HH:mm:ss"));
                                }
                                if (Security.TienePermiso(Security.Permisos.ObjetivosPorSucursal, user) && !isVtaDirecta)
                                {
                                    GetObjetivosPorSucursal(tablero);
                                    sb.AppendLine("GetObjetivosPorSucursal; " + DateTime.Now.ToString("HH:mm:ss"));
                                }
                            }
                            else
                            {
                                GetVentasComparativo(tablero, baseUrl);
                                sb.AppendLine("GetVentasComparativo; " + DateTime.Now.ToString("HH:mm:ss"));
                                if (Security.TienePermiso(Security.Permisos.CierresZFaltantes, user))
                                {
                                    GetFaltanteCierreZ(tablero, baseUrl);
                                    sb.AppendLine("GetFaltanteCierreZ; " + DateTime.Now.ToString("HH:mm:ss"));
                                }
                                if (Security.TienePermiso(Security.Permisos.VentaPorSucursal, user))
                                {
                                    GetVentasPorSucursal(tablero, baseUrl);
                                    sb.AppendLine("GetVentasPorSucursal; " + DateTime.Now.ToString("HH:mm:ss"));
                                }
                                if (Security.TienePermiso(Security.Permisos.ObjetivosPorSucursal, user) && !isVtaDirecta)
                                {
                                    try
                                    {
                                        GetObjetivosPorSucursal(tablero);
                                        sb.AppendLine("GetObjetivosPorSucursal; " + DateTime.Now.ToString("HH:mm:ss"));

                                    }
                                    catch
                                    {
                                    }                                
                                }
                                if (Security.TienePermiso(Security.Permisos.VentaPorDepartamento, user))
                                {
                                    GetVentasPorDepartamento(tablero, baseUrl);
                                    sb.AppendLine("GetVentasPorDepartamento; " + DateTime.Now.ToString("HH:mm:ss"));
                                }
                                if (Security.TienePermiso(Security.Permisos.CuponesPorTarjetasCreditoDebito, user))
                                {
                                    GetCupones(tablero, baseUrl);
                                    sb.AppendLine("GetCupones; " + DateTime.Now.ToString("HH:mm:ss"));
                                }
                                if (Security.TienePermiso(Security.Permisos.VentaPorMediodePago, user))
                                {
                                    GetVentasPorMedioPago(tablero, baseUrl);
                                    sb.AppendLine("GetVentasPorMedioPago; " + DateTime.Now.ToString("HH:mm:ss"));
                                    VentasTarjetas(tablero);
                                    sb.AppendLine("VentasTarjetas; " + DateTime.Now.ToString("HH:mm:ss"));
                                }
                                if (Security.TienePermiso(Security.Permisos.CobranzaPorMediodePago, user))
                                {
                                    GetCobranzasPorMedioPago(tablero, baseUrl);
                                    sb.AppendLine("GetCobranzasPorMedioPago; " + DateTime.Now.ToString("HH:mm:ss"));
                                }
                                if (Security.TienePermiso(Security.Permisos.VentaPorMarca, user))
                                {
                                    GetVentasPorMarca(tablero, baseUrl);
                                    sb.AppendLine("GetVentasPorMarca; " + DateTime.Now.ToString("HH:mm:ss"));
                                }
                                if (Security.TienePermiso(Security.Permisos.PermiteVisualizarVentaPorProveedor, user))
                                {
                                    GetVentasPorProveedor(tablero, baseUrl);
                                    sb.AppendLine("GetVentasPorProveedor; " + DateTime.Now.ToString("HH:mm:ss"));
                                }
                                if (Security.TienePermiso(Security.Permisos.VentaPorVendedor, user))
                                {
                                    GetVentasPorVendedor(tablero, baseUrl);
                                    sb.AppendLine("GetVentasPorVendedor; " + DateTime.Now.ToString("HH:mm:ss"));
                                }
                                if (Security.TienePermiso(Security.Permisos.PagosPorMedioPago, user))
                                {
                                    GetPagosPorMedioPago(tablero, baseUrl);
                                    sb.AppendLine("GetPagosPorMedioPago; " + DateTime.Now.ToString("HH:mm:ss"));
                                }
                                if (Security.TienePermiso(Security.Permisos.SaldoClientes, user))
                                {
                                    GetSaldoCliente(tablero, baseUrl);
                                    sb.AppendLine("GetSaldoCliente; " + DateTime.Now.ToString("HH:mm:ss"));
                                }
                                if (Security.TienePermiso(Security.Permisos.SaldoProveedores, user))
                                {
                                    GetSaldoProveedores(tablero, baseUrl);
                                    sb.AppendLine("GetSaldoProveedores; " + DateTime.Now.ToString("HH:mm:ss"));
                                }
                                if (Security.TienePermiso(Security.Permisos.RemitosInternosPendientes, user) ||
                                    Security.TienePermiso(Security.Permisos.RemitosInternosRecibidos, user))
                                {
                                    tipcom = "RI";
                                    GetRemitoInterno(tablero, baseUrl, tipcom, user);
                                    sb.AppendLine("GetRemitoInterno; " + DateTime.Now.ToString("HH:mm:ss"));
                                }
                                if (Security.TienePermiso(Security.Permisos.RequerimientosInternosPendientes, user) ||
                                    Security.TienePermiso(Security.Permisos.RequerimientosInternosRealizados, user))
                                {
                                    tipcom = "RQ";
                                    GetRemitoInterno(tablero, baseUrl, tipcom, user);
                                    sb.AppendLine("GetRequerimientoInterno; " + DateTime.Now.ToString("HH:mm:ss"));
                                }

                                if (Security.TienePermiso(Security.Permisos.PermiteVisualizarSobrantesInternos, user))
                                {
                                    tipcom = "SI";
                                    GetRemitoInterno(tablero, baseUrl, tipcom, user);
                                    sb.AppendLine("GetSobranteInterno; " + DateTime.Now.ToString("HH:mm:ss"));
                                }
                                if (Security.TienePermiso(Security.Permisos.PermiteVisualizarFaltantesInternos, user))
                                {
                                    tipcom = "FI";
                                    GetRemitoInterno(tablero, baseUrl, tipcom, user);
                                    sb.AppendLine("GetFaltanteInterno; " + DateTime.Now.ToString("HH:mm:ss"));
                                }

                                if (Security.TienePermiso(Security.Permisos.RecepcionesMercaderias, user))
                                {
                                    tipcom = "RM";
                                    GetRecepcionMercaderia(tablero, baseUrl, tipcom);
                                    sb.AppendLine("GetRecepcionMercaderia; " + DateTime.Now.ToString("HH:mm:ss"));
                                }
                                if (Security.TienePermiso(Security.Permisos.DevolucionesMercaderias, user))
                                {
                                    tipcom = "DM";
                                    GetDevolucionMercaderia(tablero, baseUrl, tipcom);
                                    sb.AppendLine("GetDevolucionMercaderia; " + DateTime.Now.ToString("HH:mm:ss"));
                                }
                                if (Security.TienePermiso(Security.Permisos.InventariosStock, user))
                                {
                                    tipcom = "INV";
                                    GetInventario(tablero, baseUrl, tipcom);
                                    sb.AppendLine("GetInventario; " + DateTime.Now.ToString("HH:mm:ss"));
                                }
                                if (Security.TienePermiso(Security.Permisos.OrdenesCompraEfectuadas, user) ||
                                    Security.TienePermiso(Security.Permisos.OrdenesCompraRecepcionadas, user))
                                {
                                    tipcom = "OC";
                                    GetOrdenCompra(tablero, baseUrl, tipcom, user);
                                    sb.AppendLine("GetOrdenCompra; " + DateTime.Now.ToString("HH:mm:ss"));
                                }
                                if (Security.TienePermiso(Security.Permisos.PermiteVisualizarAjustesDeStock, user))
                                {
                                    tipcom = "AJ";
                                    GetAjusteDeStock(tablero, baseUrl, tipcom);
                                    sb.AppendLine("GetAjusteDeStock; " + DateTime.Now.ToString("HH:mm:ss"));
                                }
                                

                                tipcom = "EG";
                                tablero.IdUsuario = user.Id;

                                if (user.IsBackdoor || user.IsSuperUser)
                                    tablero.IdUsuario = 0;

                                if (Security.TienePermiso(Security.Permisos.EtiquetasGondola, user))
                                {
                                    GetEtiquetasGondola(tablero, AspNetUtils.GetSetting("URIWEBAPI"), tipcom);
                                    sb.AppendLine("GetEtiquetasGondola; " + DateTime.Now.ToString("HH:mm:ss"));
                                }
                                if (Security.TienePermiso(Security.Permisos.ValorizadoStock, user))
                                {
                                    GetValorizadoStock(tablero, baseUrl);
                                    sb.AppendLine("GetValorizadoStock; " + DateTime.Now.ToString("HH:mm:ss"));
                                }
                                if (Security.TienePermiso(Security.Permisos.TareasCumplidas, user))
                                {
                                    tipcom = "TARUSU";
                                    GetAvanceTareasUsuarios(tablero, AspNetUtils.GetSetting("URIWEBAPI"), tipcom);
                                    sb.AppendLine("GetAvanceTareasUsuarios; " + DateTime.Now.ToString("HH:mm:ss"));
                                }
                                if (Security.TienePermiso(Security.Permisos.VentaPorCajero, user))
                                {
                                    GetVentasPorCajero(tablero, baseUrl);
                                    sb.AppendLine("GetVentasPorCajero; " + DateTime.Now.ToString("HH:mm:ss"));
                                }
                            }
                        }
                        catch (Exception ex)
                        {

                            sb.AppendLine("Error Obteniendo Indicadores" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                            sb.AppendLine("==================================================================");
                            sb.AppendLine("ERROR EN:" + ex.Source);
                            sb.AppendLine("ERROR DESCRPCION:" + ex.Message);
                            sb.AppendLine("ERROR DESCRPCION:" + ex.StackTrace);
                            sb.AppendLine("==================================================================");
                            sb.AppendLine("");
                            ModelState.AddModelError(string.Empty, "Error obteniendo Indicadores. Contáctese con el administrador.");
                            WriteLog(sb);
                        }
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "No Existen Sucursales habilitadas para la empresa.");

                    }
                    var sortedIndicadores = tablero.Indicadores;
                    sortedIndicadores = sortedIndicadores.OrderBy(x => x.Order).ToList();
                    tablero.Indicadores = sortedIndicadores;

                    Session["Tablero"] = tablero;
                    sb.AppendLine("FINAL; " + DateTime.Now.ToString("HH:mm:ss"));
                    WriteLog(sb, empresa.Nombre);
                    return View(tablero);
                }
            }
            else
            {
                return RedirectToAction("Index", "Logueo");


            }
            tablero.Indicadores = new List<IndicadorModel>();
            return View(tablero); 

        }

        private void GetFaltanteCierreZ(TableroModel tablero, string baseUrl)
        {
            var ventas = new List<IndicadorVentaResponse>();
            if (WithoutApi) { }
            else
            {
                if (!string.IsNullOrEmpty(baseUrl))
                {
                    if (CheckFilterZFaltante(tablero))
                    {
                        string requestUrl = "GetFaltanteCierreZ/?data=";
                        TableroModel request = GetRequestVentas(tablero);
                        var data = JsonConvert.SerializeObject(request);
                        ventas = UtilUI.GetCollections<IndicadorVentaResponse>(baseUrl, requestUrl, data);
                        ventas = ventas.OrderByDescending(x => x.Total).ToList();
                    }

                }
            }
            if (ventas?.Any() ?? false)
            {
                var value = ventas.Sum(x => x.Total);
                var valueStr = AspNetUtils.ToStringDecimal((decimal)value, true, "es-AR", 2);

                tablero.Indicadores.Add(new IndicadorModel
                {
                    Tipcom = "FALNRZ",
                    Title = "Faltantes de Cierre Z",
                    Count = ventas.Count,
                    HeaderSupport = false
                });

                var listxsuc = ventas.GroupBy(x => x.Codigo);
                var totales = listxsuc.Select(suc =>
                {
                    var total = new TotalesModel
                    {
                        IdValor = suc.Key,
                        NombreValor = suc.FirstOrDefault()?.Nombre?.Trim()?.PadRight(21, ' '),
                        NombreAbreviadoValor = suc.FirstOrDefault()?.Nombre?.Trim()?.Length > 19
                            ? suc.FirstOrDefault()?.Nombre?.Trim()?.Substring(0, 18) + "..."
                            : suc.FirstOrDefault()?.Nombre?.Trim(),
                        Child = suc.Select(vta => new TotalesModel
                        {
                            NombreTotalGral = $"{vta.Codigo2} - {vta.Codigo3} - {vta.Nombre2.Substring(0, 10)}"
                        }).ToList()
                    };
                    return total;
                }).ToList();

                var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == "Faltantes de Cierre Z");
                if (indicador != null) indicador.Totales = totales;
            }

            //if (ventas != null)// && ventas.Count > 0)
            //{

            //    var value = ventas.Sum(x => x.Total);



            //    var valueStr = AspNetUtils.ToStringDecimal((decimal)value, true, "es-AR", 2);
            //    tablero.Indicadores.Add(new IndicadorModel
            //    {
            //        Tipcom = "FALNRZ",
            //        Title = "Faltantes de Cierre Z",
            //        Count = ventas.Count,
            //        HeaderSupport = false
            //    });
            //}

            //if (ventas != null)// && ventas.Count > 0)
            //{
            //    if (tablero.Indicadores.Count > 0)
            //    {
            //        IEnumerable<IGrouping<int, IndicadorVentaResponse>> listxsuc;
            //        listxsuc = ventas.GroupBy(x => x.Codigo);

            //        List<TotalesModel> totales = new List<TotalesModel>();

            //        foreach (var suc in listxsuc)
            //        {
            //            var total = new TotalesModel();
            //            total.IdValor = suc.Key;
            //            try
            //            {
            //                var nombreValor = suc.ElementAt(0).Nombre.Trim();
            //                total.NombreValor = nombreValor.Trim().PadRight(21, ' ');
            //                if (nombreValor.Trim().Length > 19)
            //                    total.NombreAbreviadoValor = nombreValor.Trim().Substring(0, 18) + "...";
            //                else
            //                    total.NombreAbreviadoValor = nombreValor;


            //                if (total.Child == null) { total.Child = new List<TotalesModel>(); }
            //                foreach (var vta in suc.ToList())
            //                {
            //                    var child = new TotalesModel();
            //                    child.NombreTotalGral = vta.Codigo2.ToString() + " - " + vta.Codigo3.ToString() + " - " + vta.Nombre2.Substring(0, 10);
            //                    total.Child.Add(child);

            //                }

            //                totales.Add(total);
            //            }
            //            catch
            //            {
            //            }

            //        }

            //        var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == "Faltantes de Cierre Z");
            //        indicador.Totales = totales;
            //    }
            //}
        }
        public async Task GetFaltanteCierreZAsync(TableroModel tablero, string baseUrl)
        {
            var ventas = new List<IndicadorVentaResponse>();

            if (!WithoutApi && !string.IsNullOrEmpty(baseUrl))
            {
                if (CheckFilterZFaltante(tablero))
                {
                    string requestUrl = "GetFaltanteCierreZ/?data=";
                    var request = GetRequestVentas(tablero);
                    var data = JsonConvert.SerializeObject(request);

                    ventas = await UtilUI.GetCollectionsAsync<IndicadorVentaResponse>(baseUrl, requestUrl, data);
                    ventas = ventas.OrderByDescending(x => x.Total).ToList();
                }
            }

            if (ventas?.Any() ?? false)
            {
                var value = ventas.Sum(x => x.Total);
                var valueStr = AspNetUtils.ToStringDecimal((decimal)value, true, "es-AR", 2);

                tablero.Indicadores.Add(new IndicadorModel
                {
                    Tipcom = "FALNRZ",
                    Title = "Faltantes de Cierre Z",
                    Count = ventas.Count,
                    HeaderSupport = false
                });

                var listxsuc = ventas.GroupBy(x => x.Codigo);
                var totales = listxsuc.Select(suc =>
                {
                    var total = new TotalesModel
                    {
                        IdValor = suc.Key,
                        NombreValor = suc.FirstOrDefault()?.Nombre?.Trim()?.PadRight(21, ' '),
                        NombreAbreviadoValor = suc.FirstOrDefault()?.Nombre?.Trim()?.Length > 19
                            ? suc.FirstOrDefault()?.Nombre?.Trim()?.Substring(0, 18) + "..."
                            : suc.FirstOrDefault()?.Nombre?.Trim(),
                        Child = suc.Select(vta => new TotalesModel
                        {
                            NombreTotalGral = $"{vta.Codigo2} - {vta.Codigo3} - {vta.Nombre2.Substring(0, 10)}"
                        }).ToList()
                    };
                    return total;
                }).ToList();

                var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == "Faltantes de Cierre Z");
                if (indicador != null) indicador.Totales = totales;
            }
        }
        //public void GetFaltanteCierreZ(TableroModel tablero, string baseUrl)
        //{
        //    GetFaltanteCierreZAsync(tablero, baseUrl).GetAwaiter().GetResult();
        //}

        private void GetVentasComparativo(TableroModel tablero, string baseUrl)
        {
            var requestTipo = "VTACOM";
            var ventas = new List<IndicadorVentaResponse>();
            string requestUrl = "GetVentasComparativo/?data=";
            if (!string.IsNullOrEmpty(baseUrl))
            {
                if (CheckFilterComparativo(tablero))
                {
                    TableroModel request = GetRequestVentas(tablero);
                    var data = JsonConvert.SerializeObject(request);
                    if (WithoutApi)
                    {
                        requestUrl = "ventasComparativo/" + data + "/" + IdEmpresa;
                        ventas = UtilUI.GetAsyncApi<IndicadorVentaResponse>(baseUrl+ requestUrl);
                    }
                    else
                    {
                        ventas = UtilUI.GetCollections<IndicadorVentaResponse>(baseUrl, requestUrl, data);
                    }
                }

            }
            if (ventas?.Count > 0)
            {
                tablero.Indicadores.Add(new IndicadorModel
                {
                    Tipcom = requestTipo,
                    Title = "Comparativo de Ventas",
                    Count = ventas.Count,
                    HeaderSupport = false,
                });

                if (tablero.Indicadores.Any())
                {
                    List<TotalesModel> totales = ventas.Select(vta => new TotalesModel
                    {
                        IdValor = vta.Codigo,
                        ColumnSucName = $"DIA {vta.Codigo}",
                        Valor = (decimal)vta.Total,
                        Valorstr = AspNetUtils.ToStringDecimal((decimal)vta.Total, true, "es-AR", 2),
                        NombreValor = "VENTA 1",
                        NombreAbreviadoValor = vta.Nombre,
                        Participacionstr = vta.Nombre2,
                        TotalGral = (decimal)vta.Cantidad,
                        TotalGralStr = AspNetUtils.ToStringDecimal((decimal)vta.Cantidad, true, "es-AR", 2),
                        NombreTotalGral = "VENTA 2"
                    }).ToList();

                    var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == "Comparativo de Ventas");
                    if (indicador != null)
                    {
                        indicador.CharData = GetCharAreaData(totales, tablero.FiltroComparativo, indicador.Count);
                    }
                }
            }

        }
        private bool CheckFilterComparativo(TableroModel tablero)
        {
            var returnvalue = true;
            if (tablero.FiltroComparativo == null || !tablero.FiltroComparativo.Fecha1Desde.HasValue
                || tablero.FiltroComparativo.Fecha1Desde.Value == DateTime.MinValue)
            {

                if (tablero.FiltroComparativo == null)
                {
                    tablero.FiltroComparativo = new ComparativoModel();
                };

                tablero.FiltroComparativo.Fecha1Desde = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0).AddDays(-13);
                tablero.FiltroComparativo.Fecha1Hasta = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 23, 59, 59).AddDays(-7);
                tablero.FiltroComparativo.Fecha2Desde = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0).AddDays(-6);
                tablero.FiltroComparativo.Fecha2Hasta = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 23, 59, 59);
            }
            else if (!tablero.FiltroComparativo.Fecha2Desde.HasValue
                || tablero.FiltroComparativo.Fecha2Desde.Value == DateTime.MinValue)
            {
                tablero.FiltroComparativo.Fecha2Desde = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0).AddDays(-6);
                tablero.FiltroComparativo.Fecha2Hasta = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 23, 59, 59);
            }


            TimeSpan difFechas = tablero.FiltroComparativo.Fecha1Hasta.Value - tablero.FiltroComparativo.Fecha1Desde.Value;
            var dia1 = difFechas.Days;
            if (dia1 < 0)
            {
                ModelState.AddModelError("Fecha1Hasta", "La fecha hasta no puede ser anterior an la fecha desde del períodos");
                returnvalue = false;
            }

            difFechas = tablero.FiltroComparativo.Fecha2Hasta.Value - tablero.FiltroComparativo.Fecha2Desde.Value;
            var dia2 = difFechas.Days;
            if (dia2 < 0)
            {
                ModelState.AddModelError("Fecha2Hasta", "La fecha hasta no puede ser anterior an la fecha desde del períodos");
                returnvalue = false;
            }

            if (dia1 != dia2)
            {
                ModelState.AddModelError("Fecha2Hasta", "Ambos períodos deben tener el mismo rango de días");
                returnvalue = false;
            }

            difFechas = DateTime.Now - tablero.FiltroComparativo.Fecha1Desde.Value;
            var diaact = difFechas.Days;
            if (diaact < 0)
            {
                ModelState.AddModelError("Fecha1Desde", "La fecha desde del período no puede ser posterior a la fecha actual");
                returnvalue = false;
            }

            difFechas = DateTime.Now - tablero.FiltroComparativo.Fecha1Hasta.Value;
            diaact = difFechas.Days;
            if (diaact < 0)
            {
                ModelState.AddModelError("Fecha1Hasta", "La fecha hasta del período no puede ser posterior a la fecha actual");
                returnvalue = false;
            }

            difFechas = DateTime.Now - tablero.FiltroComparativo.Fecha2Desde.Value;
            diaact = difFechas.Days;
            if (diaact < 0)
            {
                ModelState.AddModelError("Fecha2Desde", "La fecha desde del período no puede ser posterior a la fecha actual");
                returnvalue = false;
            }

            difFechas = DateTime.Now - tablero.FiltroComparativo.Fecha2Hasta.Value;
            diaact = difFechas.Days;
            if (diaact < 0)
            {
                ModelState.AddModelError("Fecha2Hasta", "La fecha hasta del período no puede ser posterior a la fecha actual");
                returnvalue = false;
            }

            return returnvalue;
        }
        private bool CheckFilterZFaltante(TableroModel tablero)
        {
            var returnvalue = true;
            var now = DateTime.Now;//.AddMonths(-1);
            if (tablero.FilterZFaltante == null || !tablero.FilterZFaltante.FechaDesde.HasValue
                || tablero.FilterZFaltante.FechaDesde.Value == DateTime.MinValue)
            {

                if (tablero.FilterZFaltante == null)
                {
                    tablero.FilterZFaltante = new FilterZFaltanteModel();
                };

                tablero.FilterZFaltante.FechaDesde = new DateTime(now.Year, now.Month, 1, 0, 0, 0);
                var fechahasta = tablero.FilterZFaltante.FechaDesde.Value.AddMonths(1).AddDays(-1);
                tablero.FilterZFaltante.FechaHasta = new DateTime(fechahasta.Year, fechahasta.Month, fechahasta.Day, 23, 59, 59);
            }
            else
            {
                tablero.FilterZFaltante.FechaHasta = new DateTime(tablero.FilterZFaltante.FechaHasta.Value.Year
                    , tablero.FilterZFaltante.FechaHasta.Value.Month, tablero.FilterZFaltante.FechaHasta.Value.Day, 23, 59, 59);
            }

            TimeSpan difFechas = tablero.FilterZFaltante.FechaHasta.Value - tablero.FilterZFaltante.FechaDesde.Value;
            var dia1 = difFechas.Days;
            if (dia1 < 0)
            {
                ModelState.AddModelError("FechaHasta", "La fecha hasta no puede ser anterior an la fecha desde del período");
                returnvalue = false;
            }



            difFechas = DateTime.Now - tablero.FilterZFaltante.FechaDesde.Value;
            var diaact = difFechas.Days;
            if (diaact < 0)
            {
                ModelState.AddModelError("FechaDesde", "La fecha desde del período no puede ser posterior a la fecha actual");
                returnvalue = false;
            }

            return returnvalue;
        }
        private void GetAvanceTareasUsuarios(TableroModel tablero, string baseUrl, string tipcom)
        {
            using (HttpClient client = new HttpClient())
            {
                string URL = baseUrl + "tareas/app/";
                URL += tablero.IdUsuario + "/";
                URL += tablero.IdSucursal + "/";
                URL += tablero.IdEmpresa + "/";
                if (tablero.FechaDesde.HasValue)
                {
                    CultureInfo provider = CultureInfo.CreateSpecificCulture("es-AR");
                    URL += tablero.FechaDesde.Value.ToString("dd|MM|yyyy", provider) + "/";
                }
                else
                {
                    URL += "-/";
                }

                URL += "0";

                var responseTask = client.GetAsync(URL);
                responseTask.Wait();
                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<List<TareaxUsuarioModel>>();
                    readTask.Wait();
                    var responseJson = result.Content.ReadAsStringAsync();
                    var tareas = readTask.Result;
                    if (tablero.Sucursales != null && tablero.Sucursales.Length > 0)
                    {
                        tareas = tareas.Where(x => tablero.Sucursales.Contains(x.IdSucursal)).ToList();

                    }


                    if (tareas != null && tareas.Count > 0)
                    {
                        tareas = tareas.Where(x =>
                            ((IEnumerable<NumericValueSelectListItem>)ViewBag.Sucursales).ToList()
                            .Exists(c => c.Value == x.CodigoInterno)).ToList();

                        //if (tareas.Count(x => x.Estado == Enums.EstadoTareaUsuario.Cumplida) == 0)
                        //    return;


                        var value = tareas.Count;
                        var valueStr = AspNetUtils.ToStringDecimal(value, true, "es-AR", 2);
                        tablero.Indicadores.Add(new IndicadorModel
                        {
                            Tipcom = tipcom,
                            Title = "Tareas Cumplidas",
                            Count = tareas.Count,
                            Value = value,
                            ValueStr = valueStr,
                            Order = 23,
                            HeaderSupport = false
                        }); ;
                    }

                    if (tareas.Count > 0)
                    {
                        if (tablero.Indicadores.Count > 0)
                        {
                            IEnumerable<IGrouping<int, TareaxUsuarioModel>> listxsuc;
                            listxsuc = tareas.GroupBy(x => x.IdUsuario);

                            List<TotalesModel> totales = new List<TotalesModel>();
                            foreach (var suc in listxsuc)
                            {
                                var total = new TotalesModel();
                                total.IdValor = suc.Key;
                                total.Valor = suc.ToList().Count(x=> x.Estado != Enums.EstadoTareaUsuario.Pendiente);
                                total.Count = suc.ToList().Count(x => x.Estado != Enums.EstadoTareaUsuario.Pendiente);
                                total.TotalGral = suc.ToList().Count();
                                //if (total.Count == 0)
                                //    continue;
                                total.Valorstr = AspNetUtils.ToStringDecimal(total.Valor, true, "es-AR", 2);
                                try
                                {
                                    var nombreValor  = suc.ElementAt(0).NombreUsuario;
                                    if (suc.ElementAt(0).IdUsuario == -99)
                                        nombreValor = "SoftHouse";


                                    total.NombreValor = nombreValor.Trim().PadRight(21, ' ');
                                    if (nombreValor.Trim().Length > 18)
                                        total.NombreAbreviadoValor = nombreValor.Trim().Substring(0, 18) + "...";
                                    else
                                        total.NombreAbreviadoValor = nombreValor;

                                    

                                    //total.Child = GetTareasCumplidasPorUsuario(suc.Where(x => x.Estado != Enums.EstadoTareaUsuario.Pendiente).OrderBy(x => x.Descripcion).ToList(), tablero);
                                    total.Child = GetTareasCumplidasPorUsuario(suc.OrderBy(x => x.Id).OrderBy(x=> x.Descripcion).ToList(), tablero);
                                    totales.Add(total);
                                }
                                catch
                                {
                                }

                            }

                            SetParticipacion(totales, tareas.Count);

                            var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == "Tareas Cumplidas");
                            indicador.Totales = totales;
                        }
                    }

                }
            }
        }
        private List<TotalesModel> GetTareasCumplidasPorUsuario(List<TareaxUsuarioModel> tareas, TableroModel tablero)
        {
            List<TotalesModel> totales = new List<TotalesModel>();
            foreach (var vta in tareas)
            {
                var total = new TotalesModel();
                total.IdValor = vta.IdUsuario;
                total.NombreValor = vta.Descripcion;
                total.TotalGralStr = vta.NombreUsuario;
                total.NombreAbreviadoValor = vta.ObservacionUsuario;
                if ((int)vta.Estado == 2) { vta.Estado = Enums.EstadoTareaUsuario.Cumplida; }
                total.Valorstr = AspNetUtils.EnumToStr((int)vta.Estado, typeof(Enums.EstadoTareaUsuario));
                total.ChildJson = JsonConvert.SerializeObject(vta);
                totales.Add(total);

            }

            return totales;
        }
        private static void WriteLog(StringBuilder sb, string nombreEmpresa = "SoftHouse")
        {
            if (System.Diagnostics.Debugger.IsAttached || AspNetUtils.GetSetting("developer") == "1")
            {
                string path = AspNetUtils.GetSetting("PATH_RESOURCES");
                string patronBusqueda = "DashBoard_Performance_*.txt";
                UtilBC.DeleteFileLog(path, patronBusqueda);
                var filename = path + "DashBoard_Performance_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".txt";

                try
                {
                    if (System.IO.File.Exists(filename))
                        System.IO.File.Delete(filename);
                }
                catch
                {
                }

                UtilDAC.WriteAllText(filename, "DashBoard Performance " + nombreEmpresa + Environment.NewLine +
                    sb.ToString());
            }
        }
        private void GetVentasPorVendedor(TableroModel tablero, string baseUrl)
        {
            var ventas = new List<IndicadorVentaResponse>();
            if (WithoutApi) { }
            else
            {
                if (!string.IsNullOrEmpty(baseUrl))
                {
                    var fechadesde = tablero.FechaDesde.Value;
                    var fechahasta = tablero.FechaHasta.Value;
                    //if (fechadesde == DateTime.MinValue)
                    //{
                    //    fechadesde = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    //}
                    //if (fechahasta == DateTime.MinValue)
                    //{
                    //    fechahasta = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month));
                    //}

                    tablero.FechaDesde = new DateTime(fechadesde.Year, fechadesde.Month, fechadesde.Day, 0, 0, 0);
                    tablero.FechaHasta = new DateTime(fechahasta.Year, fechahasta.Month, fechahasta.Day, 23, 59, 59);

                    //tablero.FechaDesde = new DateTime(tablero.FechaDesde.Value.Year, tablero.FechaDesde.Value.Month, 1, 0, 0, 0);
                    //tablero.FechaHasta = new DateTime(tablero.FechaHasta.Value.Year, tablero.FechaHasta.Value.Month, DateTime.DaysInMonth(tablero.FechaHasta.Value.Year, tablero.FechaHasta.Value.Month), 23, 59, 59);

                    string requestUrl = "GetVentasPorVendedor/?data=";
                    TableroModel request = GetRequestVentas(tablero);
                    var data = JsonConvert.SerializeObject(request);
                    ventas = UtilUI.GetCollections<IndicadorVentaResponse>(baseUrl, requestUrl, data);


                    ventas = ventas.OrderByDescending(x => x.Total).ToList();

                    tablero.FechaDesde = fechadesde;
                    tablero.FechaHasta = fechahasta;
                }
            }

            if (ventas != null && ventas.Count > 0)
            {

                var value = ventas.Sum(x => x.Total);
                TotalVentas = (decimal)value;


                var valueStr = AspNetUtils.ToStringDecimal((decimal)value, true, "es-AR", 2);
                tablero.Indicadores.Add(new IndicadorModel
                {
                    Tipcom = "VTAVEN",
                    Title = "Venta por vendedor",
                    Count = ventas.Count,
                    Value = (decimal)value,
                    ValueStr = valueStr,
                    Order = 7,
                    //SubTitle = totalArticulos.ToString() + " Articulos",
                    //ListData = GetListData(remitos),
                    //ListArt = GetListData(detalles)
                });
            }

            if (ventas.Count > 0)
            {
                if (tablero.Indicadores.Count > 0)
                {
                    List<TotalesModel> totales = new List<TotalesModel>();
                    foreach (var vta in ventas)
                    {
                        var total = new TotalesModel();
                        total.IdValor = vta.Codigo;
                        total.Valor = (decimal)vta.Total;
                        total.Count = 0;
                        total.Valorstr = AspNetUtils.ToStringDecimal(total.Valor, true, "es-AR", 2);
                        total.NombreValor = vta.Nombre.Trim().PadRight(21, ' ');
                        if (vta.Nombre.Trim().Length > 18)
                            total.NombreAbreviadoValor = vta.Nombre.Trim().Substring(0, 18) + "...";
                        else
                            total.NombreAbreviadoValor = total.NombreValor;

                        totales.Add(total);

                    }
                    SetParticipacion(totales);

                    var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == "Venta por vendedor");
                    indicador.Totales = totales;
                    //indicador.CharData = GetCharData(totales, indicador.Count);
                }
            }
        }
        private void GetVentasPorCajero(TableroModel tablero, string baseUrl)
        {
            var ventas = new List<IndicadorVentaResponse>();
            if (WithoutApi) { }
            else
            {
                if (!string.IsNullOrEmpty(baseUrl))
                {
                    var fechadesde = tablero.FechaDesde.Value;
                    var fechahasta = tablero.FechaHasta.Value;

                    tablero.FechaDesde = new DateTime(fechadesde.Year, fechadesde.Month, fechadesde.Day, 0, 0, 0);
                    tablero.FechaHasta = new DateTime(fechahasta.Year, fechahasta.Month, fechahasta.Day, 23, 59, 59);

                    string requestUrl = "GetVentasPorCajero/?data=";
                    TableroModel request = GetRequestVentas(tablero);
                    var data = JsonConvert.SerializeObject(request);
                    ventas = UtilUI.GetCollections<IndicadorVentaResponse>(baseUrl, requestUrl, data);


                    ventas = ventas.OrderByDescending(x => x.Total).ToList();

                    tablero.FechaDesde = fechadesde;
                    tablero.FechaHasta = fechahasta;
                }
            }

            if (ventas != null && ventas.Count > 0)
            {

                var value = ventas.Sum(x => x.Total);
                TotalVentas = (decimal)value;


                var valueStr = AspNetUtils.ToStringDecimal((decimal)value, true, "es-AR", 2);
                tablero.Indicadores.Add(new IndicadorModel
                {
                    Tipcom = "VTACAJ",
                    Title = "Venta por cajero",
                    Count = ventas.Count,
                    Value = (decimal)value,
                    ValueStr = valueStr,
                    Order = 10,
                });
            }

            if (ventas.Count > 0)
            {
                if (tablero.Indicadores.Count > 0)
                {
                    List<TotalesModel> totales = new List<TotalesModel>();
                    foreach (var vta in ventas)
                    {
                        var total = new TotalesModel();
                        total.IdValor = vta.Codigo;
                        total.Valor = (decimal)vta.Total;
                        total.Count = 0;
                        total.Valorstr = AspNetUtils.ToStringDecimal(total.Valor, true, "es-AR", 2);
                        total.NombreValor = vta.Nombre.Trim().PadRight(21, ' ');
                        if (vta.Nombre.Trim().Length > 18)
                            total.NombreAbreviadoValor = vta.Nombre.Trim().Substring(0, 18) + "...";
                        else
                            total.NombreAbreviadoValor = total.NombreValor;

                        totales.Add(total);

                    }
                    SetParticipacion(totales);

                    var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == "Venta por cajero");
                    indicador.Totales = totales;
                }
            }
        }
        private void GetValorizadoStock(TableroModel tablero, string baseUrl)
        {
            var ventas = new List<IndicadorVentaResponse>();
            if (WithoutApi) { }
            else
            {
                if (!string.IsNullOrEmpty(baseUrl))
                {
                    var fechadesde = tablero.FechaDesde.Value;
                    var fechahasta = tablero.FechaHasta.Value;
                    tablero.FechaDesde = new DateTime(fechadesde.Year, fechadesde.Month, fechadesde.Day, 0, 0, 0);
                    tablero.FechaHasta = new DateTime(fechahasta.Year, fechahasta.Month, fechahasta.Day, 23, 59, 59);

                    //tablero.FechaDesde = new DateTime(tablero.FechaDesde.Value.Year, tablero.FechaDesde.Value.Month, 1, 0, 0, 0);
                    //tablero.FechaHasta = new DateTime(tablero.FechaHasta.Value.Year, tablero.FechaHasta.Value.Month, DateTime.DaysInMonth(tablero.FechaHasta.Value.Year, tablero.FechaHasta.Value.Month), 23, 59, 59);

                    string requestUrl = "GetValorizadoStock/?data=";
                    TableroModel request = GetRequestVentas(tablero);
                    var data = JsonConvert.SerializeObject(request);
                    ventas = UtilUI.GetCollections<IndicadorVentaResponse>(baseUrl, requestUrl, data);
                    ventas = ventas.Where(x =>
                        ((IEnumerable<NumericValueSelectListItem>)ViewBag.Sucursales).ToList()
                        .Exists(c => c.Value == x.Codigo)).ToList();

                    if (Session["_user"] != null)
                    {
                        var user = (UsuarioModel)Session["_user"];
                        if(user.IdEmpresa == 2)//HH
                        {
                            ventas = ventas.Where(x => x.Codigo != 5).ToList();
                        }
                    }
                        

                    ventas = ventas.OrderBy(x => x.Codigo).ToList();

                    tablero.FechaDesde = fechadesde;
                    tablero.FechaHasta = fechahasta;
                }
            }
            IEnumerable<IGrouping<int, IndicadorVentaResponse>> listxcodsuc;

            if (ventas != null && ventas.Count > 0)
            {

                listxcodsuc = ventas.GroupBy(x => x.Codigo);
                var value = ventas.Sum(x => x.Total);
                var valueStr = AspNetUtils.ToStringDecimal((decimal)value, true, "es-AR", 2);
                tablero.Indicadores.Add(new IndicadorModel
                {
                    Tipcom = "VALSTK",
                    Title = "Valorizado de stock",
                    Count = listxcodsuc.Select(x=> x.FirstOrDefault()).ToList().Count,
                    Value = (decimal)value,
                    ValueStr = valueStr,
                    HeaderSupport = true,
                    Order = 21
                    //SubTitle = totalArticulos.ToString() + " Articulos",
                    //ListData = GetListData(remitos),
                    //ListArt = GetListData(detalles)
                });
            }

            if (ventas.Count > 0)
            {
                if (tablero.Indicadores.Count > 0)
                {
                    List<TotalesModel> totales = new List<TotalesModel>();
                    listxcodsuc = ventas.GroupBy(x => x.Codigo);
                    foreach (var xsuc in listxcodsuc)
                    {
                        var vta = xsuc.FirstOrDefault();
                        var total = new TotalesModel();
                        total.IdValor = xsuc.Key;
                        total.Valor = (decimal)xsuc.ToList().Sum(x=> x.Total);
                        total.Count = 0;
                        total.Valorstr = AspNetUtils.ToStringDecimal(total.Valor, true, "es-AR", 2);
                        total.NombreValor = vta.Nombre.Trim().PadRight(22, ' ');
                        if (vta.Nombre.Trim().Length > 19)
                            total.NombreAbreviadoValor = vta.Nombre.Trim().Substring(0, 19) + "...";
                        else
                            total.NombreAbreviadoValor = total.NombreValor;

                        total.Child = GetValorizadoPorDeposito(xsuc.ToList());

                        totales.Add(total);

                    }

                    SetParticipacion(totales, false);

                    var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == "Valorizado de stock");
                    indicador.Totales = totales;
                    //indicador.CharData = GetCharData(totales, indicador.Count);
                }
            }
        }
        private List<TotalesModel> GetValorizadoPorDeposito(List<IndicadorVentaResponse> indicadores)
        {
            List<TotalesModel> totales = new List<TotalesModel>();
            if (indicadores.Count > 0)
            {
                var value = indicadores.Sum(x => x.Total);
                var valueStr = AspNetUtils.ToStringDecimal((decimal)value, true, "es-AR", 2);

                foreach (var vta in indicadores)
                {
                    var total = new TotalesModel();
                    total.IdValor = vta.Codigo2;
                    total.Valor = (decimal)vta.Total;
                    total.Count = 0;
                    total.Valorstr = AspNetUtils.ToStringDecimal(total.Valor, true, "es-AR", 2);
                    total.NombreValor = vta.Nombre2;
                    total.TotalGral = (decimal)value;
                    total.TotalGralStr = valueStr;
                    total.NombreTotalGral = vta.Nombre;
                    totales.Add(total);

                }
                SetParticipacion(totales, false, false);
            }

            return totales;
        }
        private void GetVentasPorMarca(TableroModel tablero, string baseUrl)
        {
            var ventas = new List<IndicadorVentaResponse>();
            if (WithoutApi) { }
            else
            {
                if (!string.IsNullOrEmpty(baseUrl))
                {
                    var fechadesde = tablero.FechaDesde.Value;
                    var fechahasta = tablero.FechaHasta.Value;
                    tablero.FechaDesde = new DateTime(fechadesde.Year, fechadesde.Month, fechadesde.Day, 0, 0, 0);
                    tablero.FechaHasta = new DateTime(fechahasta.Year, fechahasta.Month, fechahasta.Day, 23, 59, 59);

                    //tablero.FechaDesde = new DateTime(tablero.FechaDesde.Value.Year, tablero.FechaDesde.Value.Month, 1, 0, 0, 0);
                    //tablero.FechaHasta = new DateTime(tablero.FechaHasta.Value.Year, tablero.FechaHasta.Value.Month, DateTime.DaysInMonth(tablero.FechaHasta.Value.Year, tablero.FechaHasta.Value.Month), 23, 59, 59);

                    string requestUrl = "GetVentasPorMarca/?data=";
                    TableroModel request = GetRequestVentas(tablero);
                    var data = JsonConvert.SerializeObject(request);
                    ventas = UtilUI.GetCollections<IndicadorVentaResponse>(baseUrl, requestUrl, data);
                    ventas = ventas.OrderByDescending(x => x.Total).ToList();

                    tablero.FechaDesde = fechadesde;
                    tablero.FechaHasta = fechahasta;
                }
            }

            if (ventas != null && ventas.Count > 0)
            {

                var value = TotalVentas;// ventas.Sum(x => x.Total);



                var valueStr = AspNetUtils.ToStringDecimal((decimal)value, true, "es-AR", 2);
                tablero.Indicadores.Add(new IndicadorModel
                {
                    Tipcom = "VTAMAR",
                    Title = "Venta por marca",
                    Count = ventas.Count,
                    Value = (decimal)value,
                    ValueStr = valueStr,
                    Order = 8
                    //SubTitle = totalArticulos.ToString() + " Articulos",
                    //ListData = GetListData(remitos),
                    //ListArt = GetListData(detalles)
                });
            }

            if (ventas.Count > 0)
            {
                if (tablero.Indicadores.Count > 0)
                {
                    List<TotalesModel> totales = new List<TotalesModel>();
                    foreach (var vta in ventas)
                    {
                        var total = new TotalesModel();
                        total.IdValor = vta.Codigo;
                        total.Valor = (decimal)vta.Total;
                        total.Count = 0;
                        total.Valorstr = AspNetUtils.ToStringDecimal(total.Valor, true, "es-AR", 2);
                        total.NombreValor = vta.Nombre.Trim().PadRight(22, ' ');
                        if (vta.Nombre.Trim().Length > 19)
                            total.NombreAbreviadoValor = vta.Nombre.Trim().Substring(0, 19) + "...";
                        else
                            total.NombreAbreviadoValor = total.NombreValor;

                        totales.Add(total);

                    }
                    SetParticipacion(totales, false);

                    var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == "Venta por marca");
                    indicador.Totales = totales;
                    //indicador.CharData = GetCharData(totales, indicador.Count);
                }
            }
        }
        private void GetVentasPorProveedor(TableroModel tablero, string baseUrl)
        {
            var ventas = new List<IndicadorVentaResponse>();
            if (WithoutApi) { }
            else
            {
                if (!string.IsNullOrEmpty(baseUrl))
                {
                    var fechadesde = tablero.FechaDesde.Value;
                    var fechahasta = tablero.FechaHasta.Value;
                    tablero.FechaDesde = new DateTime(fechadesde.Year, fechadesde.Month, fechadesde.Day, 0, 0, 0);
                    tablero.FechaHasta = new DateTime(fechahasta.Year, fechahasta.Month, fechahasta.Day, 23, 59, 59);

                    //tablero.FechaDesde = new DateTime(tablero.FechaDesde.Value.Year, tablero.FechaDesde.Value.Month, 1, 0, 0, 0);
                    //tablero.FechaHasta = new DateTime(tablero.FechaHasta.Value.Year, tablero.FechaHasta.Value.Month, DateTime.DaysInMonth(tablero.FechaHasta.Value.Year, tablero.FechaHasta.Value.Month), 23, 59, 59);

                    string requestUrl = "GetVentasPorProveedor/?data=";
                    TableroModel request = GetRequestVentas(tablero);
                    var data = JsonConvert.SerializeObject(request);
                    ventas = UtilUI.GetCollections<IndicadorVentaResponse>(baseUrl, requestUrl, data);
                    ventas = ventas.OrderByDescending(x => x.Total).ToList();

                    tablero.FechaDesde = fechadesde;
                    tablero.FechaHasta = fechahasta;
                }
            }

            if (ventas != null && ventas.Count > 0)
            {

                var value = TotalVentas;// ventas.Sum(x => x.Total);



                var valueStr = AspNetUtils.ToStringDecimal((decimal)value, true, "es-AR", 2);
                tablero.Indicadores.Add(new IndicadorModel
                {
                    Tipcom = "VTAPRO",
                    Title = "Venta por Proveedor",
                    Count = ventas.Count,
                    Value = (decimal)value,
                    ValueStr = valueStr,
                    Order = 9
                    //SubTitle = totalArticulos.ToString() + " Articulos",
                    //ListData = GetListData(remitos),
                    //ListArt = GetListData(detalles)
                });
            }

            if (ventas.Count > 0)
            {
                if (tablero.Indicadores.Count > 0)
                {
                    List<TotalesModel> totales = new List<TotalesModel>();
                    foreach (var vta in ventas)
                    {
                        var total = new TotalesModel();
                        total.IdValor = vta.Codigo;
                        total.Valor = (decimal)vta.Total;
                        total.Count = 0;
                        total.Valorstr = AspNetUtils.ToStringDecimal(total.Valor, true, "es-AR", 2);
                        total.NombreValor = vta.Nombre.Trim().PadRight(22, ' ');
                        if (vta.Nombre.Trim().Length > 19)
                            total.NombreAbreviadoValor = vta.Nombre.Trim().Substring(0, 19) + "...";
                        else
                            total.NombreAbreviadoValor = total.NombreValor;

                        totales.Add(total);

                    }
                    SetParticipacion(totales, false);

                    var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == "Venta por Proveedor");
                    indicador.Totales = totales;
                    //indicador.CharData = GetCharData(totales, indicador.Count);
                }
            }
        }
        private void GetVentasPorSucursal(TableroModel tablero, string baseUrl)
        {
            var ventas = new List<IndicadorVentaResponse>();
            if (WithoutApi) { }
            else
            {
                if (!string.IsNullOrEmpty(baseUrl))
                {
                    var fechadesde = tablero.FechaDesde.Value;
                    var fechahasta = tablero.FechaHasta.Value;
                    //if (fechadesde == DateTime.MinValue)
                    //{
                    //    fechadesde = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    //}
                    //if (fechahasta == DateTime.MinValue)
                    //{
                    //    fechahasta = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month));
                    //}

                    tablero.FechaDesde = new DateTime(fechadesde.Year, fechadesde.Month, fechadesde.Day, 0, 0, 0);
                    tablero.FechaHasta = new DateTime(fechahasta.Year, fechahasta.Month, fechahasta.Day, 23, 59, 59);

                    //tablero.FechaDesde = new DateTime(tablero.FechaDesde.Value.Year, tablero.FechaDesde.Value.Month, 1, 0, 0, 0);
                    //tablero.FechaHasta = new DateTime(tablero.FechaHasta.Value.Year, tablero.FechaHasta.Value.Month, DateTime.DaysInMonth(tablero.FechaHasta.Value.Year, tablero.FechaHasta.Value.Month), 23, 59, 59);

                    string requestUrl = "GetVentasPorSucursal/?data=";
                    TableroModel request = GetRequestVentas(tablero);
                    var data = JsonConvert.SerializeObject(request);
                    ventas = UtilUI.GetCollections<IndicadorVentaResponse>(baseUrl, requestUrl, data);

                    //ventas = SetFilterSucursales(tablero, ventas);

                    ventas = ventas.OrderByDescending(x => x.Total).ToList();

                    tablero.FechaDesde = fechadesde;
                    tablero.FechaHasta = fechahasta;
                }
            }

            if (ventas != null && ventas.Count > 0)
            {

                var value = ventas.Sum(x => x.Total);
                TotalVentas = (decimal)value;

                VentasSucursal = ventas;
                var valueStr = AspNetUtils.ToStringDecimal((decimal)value, true, "es-AR", 2);
                tablero.Indicadores.Add(new IndicadorModel
                {
                    Tipcom = "VTASUC",
                    Title = "Venta por sucursal",
                    Count = ventas.Count,
                    Value = (decimal)value,
                    ValueStr = valueStr,
                    Order = 3,
                    HeaderSupport = true
                    //SubTitle = totalArticulos.ToString() + " Articulos",
                    //ListData = GetListData(remitos),
                    //ListArt = GetListData(detalles)
                });
            }

            if (ventas.Count > 0)
            {
                if (tablero.Indicadores.Count > 0)
                {
                    List<TotalesModel> totales = new List<TotalesModel>();
                    foreach (var vta in ventas)
                    {
                        var total = new TotalesModel();
                        total.IdValor = vta.Codigo;
                        total.Valor = (decimal)vta.Total;
                        total.Count = 0;
                        total.Valorstr = AspNetUtils.ToStringDecimal(total.Valor, true, "es-AR", 2);
                        total.NombreValor = vta.Nombre.Trim().PadRight(22, ' ');
                        if (vta.Nombre.Trim().Length > 19)
                            total.NombreAbreviadoValor = vta.Nombre.Trim().Substring(0, 19) + "...";
                        else
                            total.NombreAbreviadoValor = total.NombreValor;

                        totales.Add(total);

                    }
                    SetParticipacion(totales);

                    var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == "Venta por sucursal");
                    indicador.Totales = totales;
                    //indicador.CharData = GetCharData(totales, indicador.Count);
                }
            }
        }
        private void GetObjetivosPorSucursal(TableroModel tablero)
        {
            var ventas = new List<IndicadorVentaResponse>();
            List<ObjetivoxSucursalModel> objetivos = null;
            string baseUrl = AspNetUtils.GetSetting("URIWEBAPI");

            if (!string.IsNullOrEmpty(baseUrl))
            {
                var fechadesde = tablero.FechaDesde.Value;
                var fechahasta = tablero.FechaHasta.Value;
                tablero.FechaDesde = new DateTime(tablero.FechaDesde.Value.Year, tablero.FechaDesde.Value.Month, 1, 0, 0, 0);
                tablero.FechaHasta = new DateTime(tablero.FechaHasta.Value.Year, tablero.FechaHasta.Value.Month, DateTime.DaysInMonth(tablero.FechaHasta.Value.Year, tablero.FechaHasta.Value.Month), 23, 59, 59);

                TableroModel request = GetRequestVentas(tablero);
                baseUrl += "objetivos";
                baseUrl += "/" + (request.IdEmpresa > 0 ? request.IdEmpresa : 0);
                baseUrl += "/" + (request.IdSucursal > 0 ? request.IdSucursal : 0);
                baseUrl += "/" + request.FechaDesde.Value.Month;
                baseUrl += "/" + request.FechaDesde.Value.Year;

                objetivos = UtilUI.GetAsyncApi<ObjetivoxSucursalModel>(baseUrl);

                objetivos.ForEach(x=> 
                {
                    ventas.Add(new IndicadorVentaResponse 
                    {
                        Codigo = x.IdSucursal,
                        Nombre = x.NombreSucursal,
                        Total = (double)AspNetUtils.StringToDecimal(x.Valor.Replace("$ ",""))
                    });
                });

                ventas = ventas.OrderByDescending(x => x.Total).ToList();

                tablero.FechaDesde = fechadesde;
                tablero.FechaHasta = fechahasta;
            }

            if (ventas != null && ventas.Count > 0 && VentasSucursal != null)
            {

                var value = ventas.Sum(x => x.Total);
                var valueStr = AspNetUtils.ToStringDecimal((decimal)value, true, "es-AR", 2);
                tablero.Indicadores.Add(new IndicadorModel
                {
                    Tipcom = "OBJSUC",
                    Title = "Objetivos por sucursal",
                    Count = ventas.Count,
                    Value = (decimal)value,
                    ValueStr = valueStr,
                    Order = 22,
                    HeaderSupport = false
                });
            }

            if (ventas.Count > 0 && VentasSucursal != null)
            {
                if (tablero.Indicadores.Count > 0)
                {
                    List<TotalesModel> totales = new List<TotalesModel>();
                    foreach (var vta in ventas)
                    {
                        var total = new TotalesModel();
                        total.IdValor = vta.Codigo;
                        total.Valor = (decimal)vta.Total;
                        total.Count = 0;
                        total.Valorstr = AspNetUtils.ToStringDecimal(total.Valor, true, "es-AR", 2);
                        
                        if (VentasSucursal == null || !VentasSucursal.Exists(x => x.Nombre.Trim() == vta.Nombre.Trim()))
                            continue;

                        var totalAct = VentasSucursal.FirstOrDefault(x => x.Nombre.Trim() == vta.Nombre.Trim()).Total;
                        if (totalAct > 0)
                            total.Participacion = Math.Round(((Decimal)totalAct * 100 / (decimal)vta.Total), 2);
                        else
                            total.Participacion = 0;

                        total.Participacionstr = AspNetUtils.ToStringDecimal(total.Participacion, 2) + "%";

                        total.NombreValor = vta.Nombre.Trim().PadRight(22, ' ');
                        if (vta.Nombre.Trim().Length > 19)
                            total.NombreAbreviadoValor = vta.Nombre.Trim().Substring(0, 19) + "...";
                        else
                            total.NombreAbreviadoValor = total.NombreValor;

                        totales.Add(total);

                    }

                    var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == "Objetivos por sucursal");
                    indicador.Totales = totales;
                }
            }
        }
        private void GetVentasPorDepartamento(TableroModel tablero, string baseUrl)
        {
            var ventas = new List<IndicadorVentaResponse>();
            if (WithoutApi) { }
            else
            {
                if (!string.IsNullOrEmpty(baseUrl))
                {
                    var fechadesde = tablero.FechaDesde.Value;
                    var fechahasta = tablero.FechaHasta.Value;
                    //if (fechadesde == DateTime.MinValue)
                    //{
                    //    fechadesde = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    //}
                    //if (fechahasta == DateTime.MinValue)
                    //{
                    //    fechahasta = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month));
                    //}

                    tablero.FechaDesde = new DateTime(fechadesde.Year, fechadesde.Month, fechadesde.Day, 0, 0, 0);
                    tablero.FechaHasta = new DateTime(fechahasta.Year, fechahasta.Month, fechahasta.Day, 23, 59, 59);

                    //tablero.FechaDesde = new DateTime(tablero.FechaDesde.Value.Year, tablero.FechaDesde.Value.Month, 1, 0, 0, 0);
                    //tablero.FechaHasta = new DateTime(tablero.FechaHasta.Value.Year, tablero.FechaHasta.Value.Month, DateTime.DaysInMonth(tablero.FechaHasta.Value.Year, tablero.FechaHasta.Value.Month), 23, 59, 59);

                    string requestUrl = "GetVentasPorDepartamento/?data=";
                    TableroModel request = GetRequestVentas(tablero);
                    var data = JsonConvert.SerializeObject(request);
                    ventas = UtilUI.GetCollections<IndicadorVentaResponse>(baseUrl, requestUrl, data);
                    ventas = ventas.OrderByDescending(x => x.Total).ToList();

                    tablero.FechaDesde = fechadesde;
                    tablero.FechaHasta = fechahasta;
                }
            }

            if (ventas != null && ventas.Count > 0)
            {

                var value = TotalVentas;// ventas.Sum(x => x.Total);

       

                var valueStr = AspNetUtils.ToStringDecimal(value, true, "es-AR", 2);
                tablero.Indicadores.Add(new IndicadorModel
                {
                    Tipcom = "VTADPTO",
                    Title = "Venta por departamento",
                    Count = ventas.Count,
                    Value = value,
                    ValueStr = valueStr,
                    Order = 1,
                    //SubTitle = totalArticulos.ToString() + " Articulos",
                    //ListData = GetListData(remitos),
                    //ListArt = GetListData(detalles)
                });
            }

            if (ventas.Count > 0)
            {
                if (tablero.Indicadores.Count > 0)
                {
                    List<TotalesModel> totales = new List<TotalesModel>();
                    foreach(var vta in ventas)
                    {
                        var total = new TotalesModel();
                        total.IdValor = vta.Codigo;
                        total.Valor = (decimal)vta.Total;
                        total.Count = 0;
                        total.Valorstr = AspNetUtils.ToStringDecimal(total.Valor, true, "es-AR", 2);
                        total.NombreValor = vta.Nombre.Trim().PadRight(22, ' ');
                        if (vta.Nombre.Trim().Length > 19)
                            total.NombreAbreviadoValor = vta.Nombre.Trim().Substring(0, 19) + "...";
                        else
                            total.NombreAbreviadoValor = total.NombreValor;

                        totales.Add(total);

                    }
                    SetParticipacion(totales);

                    var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == "Venta por departamento");
                    indicador.Totales = totales;
                    //indicador.CharData = GetCharData(totales, indicador.Count);
                }
            }



        }
        private void GetVentasPorMedioPago(TableroModel tablero, string baseUrl)
        {
            var ventas = new List<IndicadorVentaResponse>();
            tablero.OptimizationProcess = true;

            if (WithoutApi) { }
            else
            {
                if (!string.IsNullOrEmpty(baseUrl))
                {
                    var fechadesde = tablero.FechaDesde.Value;
                    var fechahasta = tablero.FechaHasta.Value;
                    //if (fechadesde == DateTime.MinValue)
                    //{
                    //    fechadesde = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    //}
                    //if (fechahasta == DateTime.MinValue)
                    //{
                    //    fechahasta = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month));
                    //}

                    tablero.FechaDesde = new DateTime(fechadesde.Year, fechadesde.Month, fechadesde.Day, 0, 0, 0);
                    tablero.FechaHasta = new DateTime(fechahasta.Year, fechahasta.Month, fechahasta.Day, 23, 59, 59);


                    //tablero.FechaDesde = new DateTime(tablero.FechaDesde.Value.Year, tablero.FechaDesde.Value.Month, 1, 0, 0, 0);
                    //tablero.FechaHasta = new DateTime(tablero.FechaHasta.Value.Year, tablero.FechaHasta.Value.Month, DateTime.DaysInMonth(tablero.FechaHasta.Value.Year, tablero.FechaHasta.Value.Month), 23, 59, 59);

                    string requestUrl = "GetVentasPorMedioPago/?data=";
                    TableroModel request = GetRequestVentas(tablero);
                    request.OptimizationProcess = tablero.OptimizationProcess;
                    var data = JsonConvert.SerializeObject(request);
                    ventas = UtilUI.GetCollections<IndicadorVentaResponse>(baseUrl, requestUrl, data);
                    ventas = ventas.OrderByDescending(x => x.Total).ToList();

                    tablero.FechaDesde = fechadesde;
                    tablero.FechaHasta = fechahasta;
                }
            }
            if (tablero.OptimizationProcess && ventas?.Count > 0 
                && !string.IsNullOrEmpty(ventas[0].Nombre2))
            {
                //API Actualizada con la Consulta optimizada
                GetVentasPorMedioPago(ventas, tablero);
            }
            else
            {
                //La API aun no ha sido Actualizada con la Consulta optimizada
                GetVentasPorMedioPago(tablero, baseUrl, ventas);
            }

        }

        private void GetVentasPorMedioPago(TableroModel tablero, string baseUrl, List<IndicadorVentaResponse> ventas)
        {
            decimal diferencia = 0;

            if (ventas?.Count > 0)
            {
                foreach (var vta in ventas.Where(vta => vta.Codigo3 > 0 && vta.Codigo == vta.Codigo3))
                {
                    TotalTarjetas = (decimal)vta.Total;
                }

                decimal valor = ventas.Sum(x => (decimal)x.Total);
                diferencia = TotalVentas - valor;

                tablero.Indicadores.Add(new IndicadorModel
                {
                    Tipcom = "VTAMDP",
                    Title = "Venta por medio de pago",
                    Count = ventas.Count,
                    Value = TotalVentas,
                    ValueStr = AspNetUtils.ToStringDecimal(TotalVentas, true, "es-AR", 2),
                    Order = 2
                });

                if (tablero.Indicadores.Any())
                {
                    var totales = ventas.Select(vta => new TotalesModel
                    {
                        IdValor = vta.Codigo,
                        Valor = vta.Codigo == vta.Codigo2 ? (decimal)vta.Total + diferencia : (decimal)vta.Total,
                        Count = 0,
                        Valorstr = AspNetUtils.ToStringDecimal((decimal)vta.Total, true, "es-AR", 2),
                        NombreValor = vta.Nombre.Trim().PadRight(22, ' '),
                        NombreAbreviadoValor = vta.Nombre.Trim().Length > 19 ? vta.Nombre.Trim().Substring(0, 19) + "..." : vta.Nombre.Trim(),
                        Child = GetVentasPorMedioPagoSucursal(vta.Codigo, tablero, baseUrl)
                    }).ToList();

                    SetParticipacion(totales, false, false);

                    var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == "Venta por medio de pago");
                    if (indicador != null)
                    {
                        indicador.Totales = totales;
                    }
                }
            }
        }

        private void GetVentasPorMedioPago(List<IndicadorVentaResponse> ventas, TableroModel tablero)
        {
            decimal diferencia = 0;

            if (ventas?.Count > 0)
            {
                foreach (var vta in ventas.Where(vta => vta.Codigo3 > 0 && vta.Codigo == vta.Codigo3))
                {
                    TotalTarjetas += (decimal)vta.Total;
                }

                decimal valor = ventas.Sum(x => (decimal)x.Total);
                diferencia = TotalVentas - valor;

                tablero.Indicadores.Add(new IndicadorModel
                {
                    Tipcom = "VTAMDP",
                    Title = "Venta por medio de pago",
                    Count = ventas.Select(vta => vta.Codigo).Distinct().Count(),
                    Value = TotalVentas,
                    ValueStr = AspNetUtils.ToStringDecimal(TotalVentas, true, "es-AR", 2),
                    Order = 2
                });

                if (tablero.Indicadores.Any())
                {
                    //Valor = vta.Codigo == vta.Codigo2 ? (decimal)vta.Total + diferencia : (decimal)vta.Total,

                    //var totales = ventas
                    //    .GroupBy(vta => vta.Codigo) // Agrupar por CODPAG
                    //    .Select(g => new TotalesModel
                    //    {
                    //        IdValor = g.Key,
                    //        Valor = g.Sum(vta => (decimal)vta.Total) + (g.Any(vta => vta.Codigo2) ? diferencia : 0), // Sumar el total por CODPAG
                    //        Count = 0,
                    //        Valorstr = AspNetUtils.ToStringDecimal(g.Sum(vta => (decimal)vta.Total), true, "es-AR", 2),
                    //        NombreValor = g.First().Nombre.Trim().PadRight(22, ' '),
                    //        NombreAbreviadoValor = g.First().Nombre.Trim().Length > 19 ? g.First().Nombre.Trim().Substring(0, 19) + "..." : g.First().Nombre.Trim(),
                    //        Child = GetVentasCobranzasPorMedioPagoSucursal(g.ToList(), g.Key, tablero)
                    //    })
                    //    .ToList();

                    var totales = ventas
                        .GroupBy(vta => vta.Codigo)
                        .Select(g => new TotalesModel
                        {
                            IdValor = g.Key,
                            Valor = g.Sum(vta => (decimal)vta.Total) + (g.Any(vta => vta.Codigo == vta.Codigo2) ? diferencia : 0),
                            Count = g.Count(),
                            Valorstr = AspNetUtils.ToStringDecimal(
                                g.Sum(vta => (decimal)vta.Total) + (g.Any(vta => vta.Codigo == vta.Codigo2) ? diferencia : 0),
                                true,
                                "es-AR",
                                2
                            ),
                            NombreValor = g.First().Nombre.Trim().PadRight(22, ' '),
                            NombreAbreviadoValor = g.First().Nombre.Trim().Length > 19
                                ? g.First().Nombre.Trim().Substring(0, 19) + "..."
                                : g.First().Nombre.Trim(),
                            Child = GetVentasCobranzasPorMedioPagoSucursal(g.ToList(), g.Key, tablero)
                        })
                        .ToList();
                    SetParticipacion(totales, false, false);

                    var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == "Venta por medio de pago");
                    if (indicador != null)
                    {
                        indicador.Totales = totales;
                    }
                }
            }
        }
        private void GetCobranzasPorMedioPago(TableroModel tablero, string baseUrl)
        {
            var ventas = new List<IndicadorVentaResponse>();
            tablero.OptimizationProcess = true;
            if (WithoutApi) { }
            else
            {
                if (!string.IsNullOrEmpty(baseUrl))
                {
                    var fechadesde = tablero.FechaDesde.Value;
                    var fechahasta = tablero.FechaHasta.Value;
                    tablero.FechaDesde = new DateTime(fechadesde.Year, fechadesde.Month, fechadesde.Day, 0, 0, 0);
                    tablero.FechaHasta = new DateTime(fechahasta.Year, fechahasta.Month, fechahasta.Day, 23, 59, 59);


                    //tablero.FechaDesde = new DateTime(tablero.FechaDesde.Value.Year, tablero.FechaDesde.Value.Month, 1, 0, 0, 0);
                    //tablero.FechaHasta = new DateTime(tablero.FechaHasta.Value.Year, tablero.FechaHasta.Value.Month, DateTime.DaysInMonth(tablero.FechaHasta.Value.Year, tablero.FechaHasta.Value.Month), 23, 59, 59);

                    string requestUrl = "GetCobranzasPorMedioPago/?data=";
                    TableroModel request = GetRequestVentas(tablero);
                    request.OptimizationProcess = tablero.OptimizationProcess;
                    var data = JsonConvert.SerializeObject(request);
                    ventas = UtilUI.GetCollections<IndicadorVentaResponse>(baseUrl, requestUrl, data);
                    ventas = ventas.OrderByDescending(x => x.Total).ToList();

                    tablero.FechaDesde = fechadesde;
                    tablero.FechaHasta = fechahasta;
                }
            }
            if (tablero.OptimizationProcess && ventas?.Count > 0
                && !string.IsNullOrEmpty(ventas[0].Nombre2))
            {
                //API Actualizada con la Consulta optimizada
                GetCobranzasPorMedioPago(ventas, tablero);
            }
            else
            {
                //La API aun no ha sido Actualizada con la Consulta optimizada
                GetCobranzasPorMedioPago(tablero, baseUrl, ventas);
            }


        }
        private void GetCobranzasPorMedioPago(List<IndicadorVentaResponse> ventas, TableroModel tablero)
        {

            if (ventas?.Count > 0)
            {

                decimal value = ventas.Sum(x => (decimal)x.Total);
                var valueStr = AspNetUtils.ToStringDecimal((decimal)value, true, "es-AR", 2);

                tablero.Indicadores.Add(new IndicadorModel
                {
                    Tipcom = "CZAMDP",
                    Title = "Cobranza por medio de pago",
                    Value = (decimal)value,
                    ValueStr = valueStr,
                    Order = 4,
                    HeaderSupport = true
                });


                if (tablero.Indicadores.Any())
                {
                    var totales = ventas
                        .GroupBy(vta => vta.Codigo) // Agrupar por CODPAG
                        .Select(g => new TotalesModel
                        {
                            IdValor = g.Key,
                            Valor = g.Sum(vta => (decimal)vta.Total), // Sumar el total por CODPAG
                            Count = 0,
                            Valorstr = AspNetUtils.ToStringDecimal(g.Sum(vta => (decimal)vta.Total), true, "es-AR", 2),
                            NombreValor = g.First().Nombre.Trim().PadRight(22, ' '),
                            NombreAbreviadoValor = g.First().Nombre.Trim().Length > 19 ? g.First().Nombre.Trim().Substring(0, 19) + "..." : g.First().Nombre.Trim(),
                            Child = GetVentasCobranzasPorMedioPagoSucursal(g.ToList(), g.Key, tablero) 
                        })
                        .ToList();
                    SetParticipacion(totales, false, false);

                    var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == "Cobranza por medio de pago");
                    if (indicador != null)
                    {
                        indicador.Totales = totales;
                    }
                }
            }
        }

        private void GetCobranzasPorMedioPago(TableroModel tablero, string baseUrl, List<IndicadorVentaResponse> ventas)
        {
            if (ventas != null && ventas.Count > 0)
            {

                var value = ventas.Sum(x => x.Total);



                var valueStr = AspNetUtils.ToStringDecimal((decimal)value, true, "es-AR", 2);
                tablero.Indicadores.Add(new IndicadorModel
                {
                    Tipcom = "CZAMDP",
                    Title = "Cobranza por medio de pago",
                    Count = ventas.Count,
                    Value = (decimal)value,
                    ValueStr = valueStr,
                    Order = 4,
                    HeaderSupport = true
                    //SubTitle = totalArticulos.ToString() + " Articulos",
                    //ListData = GetListData(remitos),
                    //ListArt = GetListData(detalles)
                });
            }

            if (ventas.Count > 0)
            {
                if (tablero.Indicadores.Count > 0)
                {
                    List<TotalesModel> totales = new List<TotalesModel>();
                    foreach (var vta in ventas)
                    {
                        var total = new TotalesModel();
                        total.IdValor = vta.Codigo;
                        total.Valor = (decimal)vta.Total;
                        total.Count = 0;
                        total.Valorstr = AspNetUtils.ToStringDecimal(total.Valor, true, "es-AR", 2);
                        total.NombreValor = vta.Nombre.Trim().PadRight(22, ' ');
                        if (vta.Nombre.Trim().Length > 19)
                            total.NombreAbreviadoValor = vta.Nombre.Trim().Substring(0, 19) + "...";
                        else
                            total.NombreAbreviadoValor = total.NombreValor;

                        total.Child = GetCobranzasPorMedioPagoSucursal(vta.Codigo, tablero, baseUrl);
                        totales.Add(total);

                    }
                    SetParticipacion(totales, false);

                    var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == "Cobranza por medio de pago");
                    indicador.Totales = totales;
                    //indicador.CharData = GetCharData(totales, indicador.Count);
                }
            }
        }

        private void GetPagosPorMedioPago(TableroModel tablero, string baseUrl)
        {
            var ventas = new List<IndicadorVentaResponse>();
            if (WithoutApi) { }
            else
            {
                if (!string.IsNullOrEmpty(baseUrl))
                {
                    var fechadesde = tablero.FechaDesde.Value;
                    var fechahasta = tablero.FechaHasta.Value;
                    tablero.FechaDesde = new DateTime(fechadesde.Year, fechadesde.Month, fechadesde.Day, 0, 0, 0);
                    tablero.FechaHasta = new DateTime(fechahasta.Year, fechahasta.Month, fechahasta.Day, 23, 59, 59);

                    //tablero.FechaDesde = new DateTime(tablero.FechaDesde.Value.Year, tablero.FechaDesde.Value.Month, 1, 0, 0, 0);
                    //tablero.FechaHasta = new DateTime(tablero.FechaHasta.Value.Year, tablero.FechaHasta.Value.Month, DateTime.DaysInMonth(tablero.FechaHasta.Value.Year, tablero.FechaHasta.Value.Month), 23, 59, 59);

                    string requestUrl = "GetPagosPorMedioPago/?data=";
                    TableroModel request = GetRequestVentas(tablero);
                    var data = JsonConvert.SerializeObject(request);
                    ventas = UtilUI.GetCollections<IndicadorVentaResponse>(baseUrl, requestUrl, data);
                    ventas = ventas.OrderByDescending(x => x.Total).ToList();

                    tablero.FechaDesde = fechadesde;
                    tablero.FechaHasta = fechahasta;
                }
            }

            if (ventas != null && ventas.Count > 0)
            {

                var value = ventas.Sum(x => x.Total);



                var valueStr = AspNetUtils.ToStringDecimal((decimal)value, true, "es-AR", 2);
                tablero.Indicadores.Add(new IndicadorModel
                {
                    Tipcom = "PGOMDP",
                    Title = "Pagos por medio de pago",
                    Count = ventas.Count,
                    Value = (decimal)value,
                    ValueStr = valueStr,
                    Order = 6,
                    HeaderSupport = true
                    //SubTitle = totalArticulos.ToString() + " Articulos",
                    //ListData = GetListData(remitos),
                    //ListArt = GetListData(detalles)
                });
            }

            if (ventas.Count > 0)
            {
                if (tablero.Indicadores.Count > 0)
                {
                    List<TotalesModel> totales = new List<TotalesModel>();
                    foreach (var vta in ventas)
                    {
                        var total = new TotalesModel();
                        total.IdValor = vta.Codigo;
                        total.Valor = (decimal)vta.Total;
                        total.Count = 0;
                        total.Valorstr = AspNetUtils.ToStringDecimal(total.Valor, true, "es-AR", 2);

                        total.NombreValor = vta.Nombre.Trim().PadRight(22, ' ');
                        if (vta.Nombre.Trim().Length > 19)
                            total.NombreAbreviadoValor = vta.Nombre.Trim().Substring(0, 19) + "...";
                        else
                            total.NombreAbreviadoValor = total.NombreValor;

                        total.Child = GetPagosPorMedioPagoSucursal(vta.Codigo, tablero, baseUrl);
                        totales.Add(total);

                    }
                    SetParticipacion(totales, false);

                    var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == "Pagos por medio de pago");
                    indicador.Totales = totales;
                    //indicador.CharData = GetCharData(totales, indicador.Count);
                }
            }



        }
        private void GetCupones(TableroModel tablero, string baseUrl)
        {
            var ventas = new List<IndicadorVentaResponse>();
            if (WithoutApi) { }
            else
            {
                if (!string.IsNullOrEmpty(baseUrl))
                {
                    var fechadesde = tablero.FechaDesde.Value;
                    var fechahasta = tablero.FechaHasta.Value;
                    tablero.FechaDesde = new DateTime(fechadesde.Year, fechadesde.Month, fechadesde.Day, 0, 0, 0);
                    tablero.FechaHasta = new DateTime(fechahasta.Year, fechahasta.Month, fechahasta.Day, 23, 59, 59);

                    //tablero.FechaDesde = new DateTime(tablero.FechaDesde.Value.Year, tablero.FechaDesde.Value.Month, 1, 0, 0, 0);
                    //tablero.FechaHasta = new DateTime(tablero.FechaHasta.Value.Year, tablero.FechaHasta.Value.Month, DateTime.DaysInMonth(tablero.FechaHasta.Value.Year, tablero.FechaHasta.Value.Month), 23, 59, 59);

                    string requestUrl = "GetCupones/?data=";
                    TableroModel request = GetRequestVentas(tablero);
                    var data = JsonConvert.SerializeObject(request);
                    ventas = UtilUI.GetCollections<IndicadorVentaResponse>(baseUrl, requestUrl, data);
                    ventas = ventas.OrderByDescending(x => x.Total).ToList();

                    tablero.FechaDesde = fechadesde;
                    tablero.FechaHasta = fechahasta;
                }
            }

            if (ventas != null && ventas.Count > 0)
            {

                var value = ventas.Sum(x => x.Total);
                TotalCupones =(decimal)value;



                var valueStr = AspNetUtils.ToStringDecimal((decimal)value, true, "es-AR", 2);
                tablero.Indicadores.Add(new IndicadorModel
                {
                    Tipcom = "CUPTAR",
                    Title = "Cupones por tarjetas cred/deb",
                    Count = ventas.Count,
                    Value = (decimal)value,
                    ValueStr = valueStr,
                    Order = 5,
                    HeaderSupport = true
                    //SubTitle = totalArticulos.ToString() + " Articulos",
                    //ListData = GetListData(remitos),
                    //ListArt = GetListData(detalles)
                });
            }

            if (ventas.Count > 0)
            {
                if (tablero.Indicadores.Count > 0)
                {
                    List<TotalesModel> totales = new List<TotalesModel>();
                    foreach (var vta in ventas)
                    {
                        var total = new TotalesModel();
                        total.IdValor = vta.Codigo;
                        total.Valor = (decimal)vta.Total;
                        total.Count = (int)vta.Cantidad;
                        total.Valorstr = AspNetUtils.ToStringDecimal(total.Valor, true, "es-AR", 2);

                        total.NombreValor = vta.Nombre.Trim().PadRight(22, ' ');
                        if (vta.Nombre.Trim().Length > 19)
                            total.NombreAbreviadoValor = vta.Nombre.Trim().Substring(0, 19) + "...";
                        else
                            total.NombreAbreviadoValor = total.NombreValor;

                        total.ChildJson = GetCuponesPorSucursal(vta.Codigo, tablero, baseUrl);
                        totales.Add(total);

                    }
                    SetParticipacion(totales, false);

                    var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == "Cupones por tarjetas cred/deb");
                    indicador.Totales = totales;
                    //indicador.CharData = GetCharData(totales, indicador.Count);
                }
            }



        }
        private void VentasTarjetas(TableroModel tablero)
        {
            if (TotalTarjetas > 0)
            {
                var valueStr = AspNetUtils.ToStringDecimal((decimal)TotalTarjetas, true, "es-AR", 2);
                tablero.Indicadores.Add(new IndicadorModel
                {
                    Tipcom = "VTATAR",
                    Title = "VENTA TARJETAS",
                    Count = 1,
                    Value = TotalTarjetas,
                    ValueStr = valueStr,
                    HeaderSupport = true,
                    OnlyHeader = true,
                    Order = 24,
                });
            }
        }
        private void GetSaldoCliente(TableroModel tablero, string baseUrl)
        {
            var ventas = new List<IndicadorVentaResponse>();
            if (WithoutApi) { }
            else
            {
                if (!string.IsNullOrEmpty(baseUrl))
                {
                    var fechadesde = tablero.FechaDesde.Value;
                    var fechahasta = tablero.FechaHasta.Value;
                    tablero.FechaDesde = new DateTime(tablero.FechaDesde.Value.Year, tablero.FechaDesde.Value.Month, 1, 0, 0, 0);
                    tablero.FechaHasta = new DateTime(tablero.FechaHasta.Value.Year, tablero.FechaHasta.Value.Month, DateTime.DaysInMonth(tablero.FechaHasta.Value.Year, tablero.FechaHasta.Value.Month), 23, 59, 59);

                    string requestUrl = "GetSaldoCliente/?data=";
                    TableroModel request = GetRequestVentas(tablero);
                    var data = JsonConvert.SerializeObject(request);
                    ventas = UtilUI.GetCollections<IndicadorVentaResponse>(baseUrl, requestUrl, data);
                    ventas = ventas.OrderByDescending(x => x.Total).ToList();

                    tablero.FechaDesde = fechadesde;
                    tablero.FechaHasta = fechahasta;
                }
            }

            if (ventas != null && ventas.Count > 0)
            {

                var value = ventas.Sum(x => x.Total);



                var valueStr = AspNetUtils.ToStringDecimal((decimal)value, true, "es-AR", 2);
                tablero.Indicadores.Add(new IndicadorModel
                {
                    Tipcom = "SALCTE",
                    Title = "SALDO CLIENTES",
                    Count = ventas.Count,
                    Value = (decimal)value,
                    ValueStr = valueStr,
                    HeaderSupport = true,
                    OnlyHeader = true,
                    Order = 8,
                });
            }

            //if (ventas.Count > 0)
            //{
            //    if (tablero.Indicadores.Count > 0)
            //    {
            //        List<TotalesModel> totales = new List<TotalesModel>();
            //        foreach (var vta in ventas)
            //        {
            //            var total = new TotalesModel();
            //            total.IdValor = vta.Codigo;
            //            total.Valor = vta.Total;
            //            total.Count = 0;
            //            total.Valorstr = AspNetUtils.ToStringDecimal(total.Valor, true, "es-AR", 2);
            //            total.NombreValor = vta.Nombre;
            //            total.Child = GetPagosPorMedioPagoSucursal(vta.Codigo, tablero, baseUrl);
            //            totales.Add(total);

            //        }
            //        SetParticipacion(totales, false);

            //        var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == "Pagos por medio de pago");
            //        indicador.Totales = totales;
            //        //indicador.CharData = GetCharData(totales, indicador.Count);
            //    }
            //}



        }
        private void GetSaldoProveedores(TableroModel tablero, string baseUrl)
        {
            var ventas = new List<IndicadorVentaResponse>();
            if (WithoutApi) { }
            else
            {
                if (!string.IsNullOrEmpty(baseUrl))
                {
                    var fechadesde = tablero.FechaDesde.Value;
                    var fechahasta = tablero.FechaHasta.Value;
                    tablero.FechaDesde = new DateTime(tablero.FechaDesde.Value.Year, tablero.FechaDesde.Value.Month, 1, 0, 0, 0);
                    tablero.FechaHasta = new DateTime(tablero.FechaHasta.Value.Year, tablero.FechaHasta.Value.Month, DateTime.DaysInMonth(tablero.FechaHasta.Value.Year, tablero.FechaHasta.Value.Month), 23, 59, 59);

                    string requestUrl = "GetSaldoProveedores/?data=";
                    TableroModel request = GetRequestVentas(tablero);
                    var data = JsonConvert.SerializeObject(request);
                    ventas = UtilUI.GetCollections<IndicadorVentaResponse>(baseUrl, requestUrl, data);
                    ventas = ventas.OrderByDescending(x => x.Total).ToList();

                    tablero.FechaDesde = fechadesde;
                    tablero.FechaHasta = fechahasta;
                }
            }

            if (ventas != null && ventas.Count > 0)
            {

                var value = ventas.Sum(x => x.Total);



                var valueStr = AspNetUtils.ToStringDecimal((decimal)value, true, "es-AR", 2);
                tablero.Indicadores.Add(new IndicadorModel
                {
                    Tipcom = "SALPRO",
                    Title = "SALDO PROVEEDORES",
                    Count = ventas.Count,
                    Value = (decimal)value,
                    ValueStr = valueStr,
                    HeaderSupport = true,
                    OnlyHeader = true,
                    Order = 9,
                });
            }
        }
        private List<TotalesModel> GetCobranzasPorMedioPagoSucursal(int codpag, TableroModel tablero, string baseUrl)
        {
            var ventas = new List<IndicadorVentaResponse>();
            if (WithoutApi) { }
            else
            {
                if (!string.IsNullOrEmpty(baseUrl))
                {
                    var fechadesde = tablero.FechaDesde.Value;
                    var fechahasta = tablero.FechaHasta.Value;
                    tablero.FechaDesde = new DateTime(fechadesde.Year, fechadesde.Month, fechadesde.Day, 0, 0, 0);
                    tablero.FechaHasta = new DateTime(fechahasta.Year, fechahasta.Month, fechahasta.Day, 23, 59, 59);

                    //tablero.FechaDesde = new DateTime(tablero.FechaDesde.Value.Year, tablero.FechaDesde.Value.Month, 1, 0, 0, 0);
                    //tablero.FechaHasta = new DateTime(tablero.FechaHasta.Value.Year, tablero.FechaHasta.Value.Month, DateTime.DaysInMonth(tablero.FechaHasta.Value.Year, tablero.FechaHasta.Value.Month), 23, 59, 59);

                    string requestUrl = "GetCobranzasPorMedioPagoSucursal/?data=";
                    TableroModel request = GetRequestVentas(tablero, codpag);
                    var data = JsonConvert.SerializeObject(request);
                    ventas = UtilUI.GetCollections<IndicadorVentaResponse>(baseUrl, requestUrl, data);
                    ventas = ventas.OrderByDescending(x => x.Total).ToList();

                    tablero.FechaDesde = fechadesde;
                    tablero.FechaHasta = fechahasta;
                }
            }

            List<TotalesModel> totales = new List<TotalesModel>();
            if (ventas.Count > 0)
            {
                var value =  ventas.Sum(x => x.Total);
                var valueStr = AspNetUtils.ToStringDecimal((decimal)value, true, "es-AR", 2);

                foreach (var vta in ventas)
                {
                    var total = new TotalesModel();
                    total.IdValor = vta.Codigo;
                    total.Valor = (decimal)vta.Total;
                    total.Count = 0;
                    total.Valorstr = AspNetUtils.ToStringDecimal(total.Valor, true, "es-AR", 2);
                    total.NombreValor = vta.Nombre;
                    total.TotalGral = (decimal)value;
                    total.TotalGralStr = valueStr;
                    total.NombreTotalGral = vta.Nombre2;
                    totales.Add(total);

                }
                SetParticipacion(totales, false, false);
            }

            return totales;
        }
        private string GetCuponesPorSucursal(int codtar, TableroModel tablero, string baseUrl)
        {
            var cupones = new List<CuponesPorSucursalResponse>();
            var returnValue = "";
            if (WithoutApi) { }
            else
            {
                if (!string.IsNullOrEmpty(baseUrl))
                {
                    var fechadesde = tablero.FechaDesde.Value;
                    var fechahasta = tablero.FechaHasta.Value;
                    tablero.FechaDesde = new DateTime(fechadesde.Year, fechadesde.Month, fechadesde.Day, 0, 0, 0);
                    tablero.FechaHasta = new DateTime(fechahasta.Year, fechahasta.Month, fechahasta.Day, 23, 59, 59);

                    //tablero.FechaDesde = new DateTime(tablero.FechaDesde.Value.Year, tablero.FechaDesde.Value.Month, 1, 0, 0, 0);
                    //tablero.FechaHasta = new DateTime(tablero.FechaHasta.Value.Year, tablero.FechaHasta.Value.Month, DateTime.DaysInMonth(tablero.FechaHasta.Value.Year, tablero.FechaHasta.Value.Month), 23, 59, 59);

                    string requestUrl = "GetCuponesPorSucursal/?data=";
                    TableroModel request = GetRequestVentas(tablero, codtar);
                    var data = JsonConvert.SerializeObject(request);
                    cupones = UtilUI.GetCollections<CuponesPorSucursalResponse>(baseUrl, requestUrl, data);

                    returnValue = JsonConvert.SerializeObject(cupones);

                    tablero.FechaDesde = fechadesde;
                    tablero.FechaHasta = fechahasta;
                }
            }


            return returnValue;
        }
        private List<TotalesModel> GetPagosPorMedioPagoSucursal(int codpag, TableroModel tablero, string baseUrl)
        {
            var ventas = new List<IndicadorVentaResponse>();
            if (WithoutApi) { }
            else
            {
                if (!string.IsNullOrEmpty(baseUrl))
                {
                    var fechadesde = tablero.FechaDesde.Value;
                    var fechahasta = tablero.FechaHasta.Value;
                    tablero.FechaDesde = new DateTime(fechadesde.Year, fechadesde.Month, fechadesde.Day, 0, 0, 0);
                    tablero.FechaHasta = new DateTime(fechahasta.Year, fechahasta.Month, fechahasta.Day, 23, 59, 59);

                    //tablero.FechaDesde = new DateTime(tablero.FechaDesde.Value.Year, tablero.FechaDesde.Value.Month, 1, 0, 0, 0);
                    //tablero.FechaHasta = new DateTime(tablero.FechaHasta.Value.Year, tablero.FechaHasta.Value.Month, DateTime.DaysInMonth(tablero.FechaHasta.Value.Year, tablero.FechaHasta.Value.Month), 23, 59, 59);

                    string requestUrl = "GetPagosPorMedioPagoSucursal/?data=";
                    TableroModel request = GetRequestVentas(tablero, codpag);
                    var data = JsonConvert.SerializeObject(request);
                    ventas = UtilUI.GetCollections<IndicadorVentaResponse>(baseUrl, requestUrl, data);
                    ventas = ventas.OrderByDescending(x => x.Total).ToList();

                    tablero.FechaDesde = fechadesde;
                    tablero.FechaHasta = fechahasta;
                }
            }

            List<TotalesModel> totales = new List<TotalesModel>();
            if (ventas.Count > 0)
            {
                var value = ventas.Sum(x => x.Total);
                var valueStr = AspNetUtils.ToStringDecimal((decimal)value, true, "es-AR", 2);

                foreach (var vta in ventas)
                {
                    var total = new TotalesModel();
                    total.IdValor = vta.Codigo;
                    total.Valor = (decimal)vta.Total;
                    total.Count = 0;
                    total.Valorstr = AspNetUtils.ToStringDecimal(total.Valor, true, "es-AR", 2);
                    total.NombreValor = vta.Nombre;
                    total.TotalGral = (decimal)value;
                    total.TotalGralStr = valueStr;
                    total.NombreTotalGral = vta.Nombre2;
                    totales.Add(total);

                }
                SetParticipacion(totales, false, false);
            }

            return totales;
        }
        public List<TotalesModel> GetVentasCobranzasPorMedioPagoSucursal(List<IndicadorVentaResponse> ventasPorMedioPago, int codPag, TableroModel tablero)
        {
            if (!ventasPorMedioPago.Any())
                return new List<TotalesModel>();

            decimal totalVentas = ventasPorMedioPago.Sum(x => (decimal)x.Total);
            string totalVentasStr = AspNetUtils.ToStringDecimal(totalVentas, true, "es-AR", 2);

            var totales = ventasPorMedioPago.Select(vta =>
            {
                // Separar CODSUC y NOMSUC de Nombre2 usando '|'
                var datosSucursal = vta.Nombre2.Split('|');
                var codSuc = datosSucursal.Length > 0 ? datosSucursal[0] : string.Empty;
                var nomSuc = datosSucursal.Length > 1 ? datosSucursal[1] : string.Empty;

                decimal.TryParse(codSuc, out decimal idSucursal); 

                return new TotalesModel
                {
                    IdValor = idSucursal,
                    Valor = (decimal)vta.Total,
                    Count = 0,
                    Valorstr = AspNetUtils.ToStringDecimal((decimal)vta.Total, true, "es-AR", 2),
                    NombreValor = nomSuc,
                    TotalGral = totalVentas,
                    TotalGralStr = totalVentasStr,
                    NombreTotalGral = vta.Nombre
                };
            }).ToList();

            return totales;
        }
        private List<TotalesModel> GetVentasPorMedioPagoSucursal(int codpag, TableroModel tablero, string baseUrl)
        {
            var ventas = new List<IndicadorVentaResponse>();

            if (!WithoutApi && !string.IsNullOrEmpty(baseUrl))
            {
                var fechaDesde = tablero.FechaDesde.Value.Date;
                var fechaHasta = tablero.FechaHasta.Value.Date.AddHours(23).AddMinutes(59).AddSeconds(59);

                tablero.FechaDesde = fechaDesde;
                tablero.FechaHasta = fechaHasta;

                string requestUrl = "GetVentasPorMedioPagoSucursal/?data=";
                var data = JsonConvert.SerializeObject(GetRequestVentas(tablero, codpag));
                ventas = UtilUI.GetCollections<IndicadorVentaResponse>(baseUrl, requestUrl, data)
                               .OrderByDescending(x => x.Total)
                               .ToList();

                // Restauramos las fechas originales
                tablero.FechaDesde = fechaDesde;
                tablero.FechaHasta = fechaHasta;
            }

            if (!ventas.Any())
                return new List<TotalesModel>();

            decimal totalVentas = ventas.Sum(x => (decimal)x.Total);
            string totalVentasStr = AspNetUtils.ToStringDecimal(totalVentas, true, "es-AR", 2);

            var totales = ventas.Select(vta => new TotalesModel
            {
                IdValor = vta.Codigo,
                Valor = (decimal)vta.Total,
                Count = 0,
                Valorstr = AspNetUtils.ToStringDecimal((decimal)vta.Total, true, "es-AR", 2),
                NombreValor = vta.Nombre,
                TotalGral = totalVentas,
                TotalGralStr = totalVentasStr,
                NombreTotalGral = vta.Nombre2
            }).ToList();

            SetParticipacion(totales, false, false);

            return totales;
        }
        private static TableroModel GetRequestVentas(TableroModel tablero, int codpag=0)
        {

            return new TableroModel
            {
                FechaDesde = tablero.FechaDesde,
                FechaHasta = tablero.FechaHasta,
                IdDeposito = tablero.IdDeposito,
                IdEmpresa = tablero.IdEmpresa,
                IdSucursal = tablero.IdSucursal,
                IdDepositoDestino = tablero.IdDepositoDestino,
                IdSucursalDestino = tablero.IdSucursalDestino,
                Sucursales = tablero.Sucursales,
                SucursalesDestino = tablero.SucursalesDestino,
                IdMedioPago = codpag,
                ValorizeStockWith = tablero.ValorizeStockWith,
                FiltroComparativo = tablero.FiltroComparativo,
                FilterZFaltante = tablero.FilterZFaltante
            };
        }
        private void SetParticipacion(List<TotalesModel> totales, decimal totGral)
        {
            foreach (TotalesModel tot in totales)
            {
                if (tot.TotalGral > 0)
                    tot.Participacion = Math.Round(((Decimal)tot.Valor * 100 / tot.TotalGral), 2);
                else if (totGral > 0)
                    tot.Participacion = Math.Round(((Decimal)tot.Valor * 100 / totGral), 2);
                else
                    tot.Participacion = 0;
                tot.Participacionstr = AspNetUtils.ToStringDecimal(tot.Participacion, 2) + "%";

            }
        }
        private void SetParticipacion(List<TotalesModel> totales, bool aplicaCorreccion = true, bool ischild = false)
        {
            var totGral = totales.Sum(x => x.Valor);
            if (ischild)
            {
                totGral = TotalVentas;
            }

            foreach (TotalesModel tot in totales)
            {
                if (totGral > 0)
                    tot.Participacion = Math.Round(((Decimal)tot.Valor * 100 / totGral), 2);
                else
                    tot.Participacion = 0;
                tot.Participacionstr = AspNetUtils.ToStringDecimal(tot.Participacion, 2) + "%";

                if(totGral != TotalVentas && aplicaCorreccion)
                {
                    tot.Valor = tot.Participacion * TotalVentas / 100;
                    tot.Valorstr = AspNetUtils.ToStringDecimal(tot.Valor, true, "es-AR", 2);
                    if (tot.Child != null && tot.Child.Count > 0)
                    {

                        foreach (TotalesModel item in tot.Child)
                        {
                            item.TotalGral = tot.Valor;
                            item.TotalGralStr = tot.Valorstr;


                            item.Valor = item.Participacion * tot.Valor / 100;
                            item.Valorstr = AspNetUtils.ToStringDecimal(item.Valor, true, "es-AR", 2);
                        }
                    }
                }

            }
        }
        private void GetOrdenCompra(TableroModel tablero, string baseUrl, string tipcom, UsuarioModel user) 
        {
            var request = new RemitoInternoRequest();
            request.Id = 0;
            request.Numero = 0;
            request.Tipcom = tipcom;

            //if (tablero.IdSucursal > 0)
            //    request.Codsucori = ToSucursalSIGA(tablero.IdSucursal);
            //if (tablero.IdSucursalDestino > 0)
            //    request.Codsucdes = ToSucursalSIGA(tablero.IdSucursalDestino);

            if (tablero.IdSucursal > 0)
                request.Codsucori = tablero.IdSucursal;
            if (tablero.IdSucursalDestino > 0)
                request.Codsucdes = tablero.IdSucursalDestino;

            request.Coddeposori = tablero.IdDeposito;
            request.Coddeposdes = tablero.IdDepositoDestino;

            //if (coddepos == 0 && coddeposdes == 0)
            //    return;

            request.FechaDesde = tablero.FechaDesde;
            request.FechaHasta = tablero.FechaHasta;

            request.Sucursales = tablero.Sucursales;
            request.SucursalesDestino = tablero.SucursalesDestino;

            var remitos = new List<OrdenCompra>();

            if (WithoutApi)
            {
                baseUrl = AspNetUtils.GetSetting("URIWEBAPI") + "ordenes";
                //{tipcom}/{numero}/{codsucori}/{codsucdes}/{coddeposori}/{coddeposdes}/{fechadesde}/{codniv}/{codusu}/{codemp}
                baseUrl += "/" + request.Codsucdes;

                if (tablero.FechaDesde.HasValue)
                {
                    baseUrl += "/" + tablero.FechaDesde.Value.ToString("yyyyMMdd");
                }
                else
                {
                    baseUrl += "/-";
                }
                if (tablero.FechaHasta.HasValue)
                {
                    baseUrl += "/" + tablero.FechaHasta.Value.ToString("yyyyMMdd");
                }
                else
                {
                    baseUrl += "/-";
                }

                baseUrl += "/" + tablero.IdUsuario;
                baseUrl += "/" + tablero.IdEmpresa;

                remitos = UtilUI.GetAsyncApi<OrdenCompra>(baseUrl);

            }
            else
            {
                if (!string.IsNullOrEmpty(baseUrl))
                {
                    string requestUrl = "GetAllOrdenCompra/?data=";
                    var data = JsonConvert.SerializeObject(request);
                    remitos = UtilUI.GetCollections<OrdenCompra>(baseUrl, requestUrl, data);
                }
            }

            var recepcionadas = remitos.Where(x => x.Recepcionada).ToList();
            var pendientes = remitos.Where(x => !x.Recepcionada).ToList();

            if (Security.TienePermiso(Security.Permisos.OrdenesCompraRecepcionadas, user))
            {
                GetOrdenesRecepcionadas(tablero, tipcom + "R", request, recepcionadas);
            }

            if (Security.TienePermiso(Security.Permisos.OrdenesCompraEfectuadas, user))
            {
                GetOrdenesRecepcionadas(tablero, tipcom + "P", request, pendientes);
            }
        }
        private void GetOrdenesRecepcionadas(TableroModel tablero, string tipcom, RemitoInternoRequest request, List<OrdenCompra> ordenes)
        {
            if (ordenes != null && ordenes.Count > 0)
            {
                var value = ordenes.Sum(x => x.Total);

                var preList = ordenes.Select(x => x.Items).ToList();
                var detalles = new List<DetalleOrdenCompra>();
                preList.ForEach(x =>
                {
                    detalles.AddRange(x.ToArray());
                });
                IEnumerable<IGrouping<string, DetalleOrdenCompra>> listxcodart;
                listxcodart = detalles.GroupBy(x => x.CodigoArticulo);
                var distincArt = listxcodart.Select(x => x.FirstOrDefault()).ToList();
                var totalArticulos = distincArt.Count();


                var valueStr = AspNetUtils.ToStringDecimal(value, true, "es-AR", 2);
                tablero.Indicadores.Add(new IndicadorModel
                {
                    Tipcom = tipcom,
                    Title = tipcom == "OCR" ? "Ordenes de Compra Recepcionadas" : "Ordenes de Compra Efectuadas",
                    Count = ordenes.Count,
                    Value = ordenes.Sum(x => x.Total),
                    ValueStr = valueStr,
                    SubTitle = totalArticulos.ToString() + " Articulos",
                    ListData = GetListData(ordenes),
                    Order = tipcom == "OCR" ? 18 : 19,
                    HeaderSupport = true,
                    ListArt = GetListData(detalles)
                });
            }

            if (ordenes.Count > 0)
            {
                if (tablero.Indicadores.Count > 0)
                {
                    IEnumerable<IGrouping<int, OrdenCompra>> listxsuc;
                    listxsuc = ordenes.GroupBy(x => x.IdSucursal);


                    List<TotalesModel> totales = new List<TotalesModel>();
                    foreach (var suc in listxsuc)
                    {
                        var idsucursal = suc.Key;
                        var total = new TotalesModel();
                        total.IdValor = idsucursal;
                            total.Valor = suc.ToList().Sum(x => x.Total);
                            total.Count = suc.ToList().Count();
                        total.Valorstr = AspNetUtils.ToStringDecimal(total.Valor, true, "es-AR", 2);
                        try
                        {
                            total.NombreValor = ((IEnumerable<NumericValueSelectListItem>)ViewBag.Sucursales)
                        .ToList().FirstOrDefault(x => x.Value == idsucursal).Text;
                            totales.Add(total);
                        }
                        catch
                        {
                        }

                    }

                    var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == (tipcom == "OCR" ? "Ordenes de Compra Recepcionadas" : "Ordenes de Compra Efectuadas"));
                    indicador.CharData = GetCharData(totales, indicador.Count);
                }
            }
        }
        private void GetRemitoInterno(TableroModel tablero, string baseUrl, string tipcom, UsuarioModel user)
        {
            var request = new RemitoInternoRequest();
            request.Id = 0;
            request.Numero = 0;
            request.Tipcom = tipcom;

            //if (tablero.IdSucursal > 0)
            //    request.Codsucori = ToSucursalSIGA(tablero.IdSucursal);
            //if (tablero.IdSucursalDestino > 0)
            //    request.Codsucdes = ToSucursalSIGA(tablero.IdSucursalDestino);

            if (tablero.IdSucursal > 0)
                request.Codsucori = tablero.IdSucursal;
            if (tablero.IdSucursalDestino > 0)
                request.Codsucdes = tablero.IdSucursalDestino;

            request.Coddeposori = tablero.IdDeposito;
            request.Coddeposdes = tablero.IdDepositoDestino;

            //if (coddepos == 0 && coddeposdes == 0)
            //    return;

            request.FechaDesde = tablero.FechaDesde;
            request.FechaHasta = tablero.FechaHasta;

            request.Sucursales = tablero.Sucursales;
            request.SucursalesDestino = tablero.SucursalesDestino;

            var remitos = new List<RemitoInterno>();

            if (WithoutApi)
            {
                baseUrl = AspNetUtils.GetSetting("URIWEBAPI") + "remitos";
                //{tipcom}/{numero}/{codsucori}/{codsucdes}/{coddeposori}/{coddeposdes}/{fechadesde}/{codniv}/{codusu}/{codemp}
                baseUrl += "/" + tipcom + "/" + request.Numero + "/" + request.Codsucori
                    + "/" + request.Codsucdes + "/" + request.Coddeposori + "/" + request.Coddeposdes;

                if (tablero.FechaDesde.HasValue)
                {
                    baseUrl += "/" + tablero.FechaDesde.Value.ToString("yyyyMMdd");
                }
                else
                {
                    baseUrl += "/-";
                }
                if (tablero.FechaHasta.HasValue)
                {
                    baseUrl += "/" + tablero.FechaHasta.Value.ToString("yyyyMMdd");
                }
                else
                {
                    baseUrl += "/-";
                }

                baseUrl += "/" + tablero.IdUsuario;
                baseUrl += "/" + tablero.IdEmpresa;

                remitos = UtilUI.GetAsyncApi<RemitoInterno>(baseUrl);

            }
            else
            {
                if (!string.IsNullOrEmpty(baseUrl))
                {
                    string requestUrl = "GetAllRemitoInterno/?data=";
                    var data = JsonConvert.SerializeObject(request);

                    remitos = UtilUI.GetCollections<RemitoInterno>(baseUrl, requestUrl, data);
                }
            }

            if (remitos.Count > 0)
            {
                if (tipcom == "SI" || tipcom == "FI")
                {
                    GetRemitosRecibidos(tablero, tipcom, request, remitos, user);
                }
                else 
                { 
                    var recibidos = remitos.Where(x => x.Recibido).ToList();
                    var pendientes = remitos.Where(x => !x.Recibido).ToList();

                    if (tipcom == "RI" && Security.TienePermiso(Security.Permisos.RemitosInternosRecibidos, user))
                    {
                        GetRemitosRecibidos(tablero, tipcom + "R", request, recibidos, user);
                    }
                    if (tipcom == "RI" && Security.TienePermiso(Security.Permisos.RemitosInternosPendientes, user))
                    {
                        GetRemitosPendientes(tablero, tipcom + "P", request, pendientes, user);
                    }
                    if (tipcom == "RQ" && Security.TienePermiso(Security.Permisos.RequerimientosInternosRealizados, user))
                    {
                        GetRemitosRecibidos(tablero, tipcom + "R", request, recibidos, user);
                    }

                    if (tipcom == "RQ" && Security.TienePermiso(Security.Permisos.RequerimientosInternosPendientes, user))
                    {
                        GetRemitosPendientes(tablero, tipcom + "P", request, pendientes, user);
                    }
                }
            }            //Session["_RemitoInterno" + tipcom] = totales;

        }
        private void GetRemitosRecibidos(TableroModel tablero, string tipcom, RemitoInternoRequest request, List<RemitoInterno> remitos, UsuarioModel user)
        {
            if (!Security.TienePermiso(Security.Permisos.RemitosInternosRecibidos, user) && tipcom == "RIR")
                return;
            if (!Security.TienePermiso(Security.Permisos.RequerimientosInternosRealizados, user) && tipcom == "RQR")
                return;
            if (!Security.TienePermiso(Security.Permisos.PermiteVisualizarSobrantesInternos, user) && tipcom == "SI")
                return;
            if (!Security.TienePermiso(Security.Permisos.PermiteVisualizarFaltantesInternos, user) && tipcom == "FI")
                return;

            if (remitos != null && remitos.Count > 0)
            {
                remitos = remitos.Where(x =>
                    ((IEnumerable<NumericValueSelectListItem>)ViewBag.Sucursales).ToList()
                    .Exists(c => c.Value == Convert.ToInt32(x.DepositoOrigen / 100))).ToList();

                var value = remitos.Sum(x => x.Total);

                var preList = remitos.Select(x => x.Items).ToList();
                var detalles = new List<DetalleRemitoInterno>();
                preList.ForEach(x =>
                {
                    detalles.AddRange(x.ToArray());
                });
                IEnumerable<IGrouping<string, DetalleRemitoInterno>> listxcodart;
                listxcodart = detalles.GroupBy(x => x.CodigoArticulo);
                var distincArt = listxcodart.Select(x => x.FirstOrDefault()).ToList();
                var totalArticulos = distincArt.Count();


                var valueStr = AspNetUtils.ToStringDecimal(value, true, "es-AR", 2);
                tablero.Indicadores.Add(new IndicadorModel
                {
                    Tipcom = tipcom,
                    Title = tipcom == "SI" ? "Sobrante Remito Interno" :
                    tipcom == "FI" ? "Faltante Remito Interno" :
                    tipcom == "RIR" ? "Remitos Internos Recibidos" : "Requerimientos Internos Realizados",
                    Count = remitos.Count,
                    Value = remitos.Sum(x => x.Total),
                    ValueStr = valueStr,
                    SubTitle = totalArticulos.ToString() + " Articulos",
                    ListData = GetListData(remitos),
                    Order = tipcom == "SI" ? 24 : tipcom == "FI" ? 25 : tipcom == "RIR" ? 11 : 13,
                    HeaderSupport = true,
                    ListArt = GetListData(detalles)
                }); ;
            }

            if (remitos.Count > 0)
            {
                if (tablero.Indicadores.Count > 0)
                {
                    IEnumerable<IGrouping<int, RemitoInterno>> listxsuc;
                    listxsuc = remitos.GroupBy(x => Convert.ToInt32(x.DepositoOrigen / 100));
                    if (request.Coddeposori == 0)
                        listxsuc = remitos.GroupBy(x => x.DepositoOrigen);

                    List<TotalesModel> totales = new List<TotalesModel>();
                    foreach (var suc in listxsuc)
                    {
                        var idsucursal = Convert.ToInt32(suc.Key / 100);
                        var total = new TotalesModel();
                        total.IdValor = idsucursal;
                        total.Valor = suc.ToList().Sum(x => x.Total);
                        total.Count = suc.ToList().Count();
                        total.Valorstr = AspNetUtils.ToStringDecimal(total.Valor, true, "es-AR", 2);
                        try
                        {
                            total.NombreValor = ((IEnumerable<NumericValueSelectListItem>)ViewBag.Sucursales)
                        .ToList().FirstOrDefault(x => x.Value == idsucursal).Text;

                            if (request.Coddeposori == 0)
                            {
                                var arraydepos = suc.ToList()[0].NombreDepositoOrigen.Split("-".ToCharArray());
                                if (arraydepos.Length > 1)
                                    total.NombreValor = arraydepos[1];
                                else
                                    total.NombreValor = suc.ToList()[0].NombreDepositoOrigen;
                            }

                            totales.Add(total);
                        }
                        catch
                        {
                        }

                    }

                    var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == (tipcom == "SI" ? "Sobrante Remito Interno" :
                    tipcom == "FI" ? "Faltante Remito Interno" :
                    tipcom == "RIR" ? "Remitos Internos Recibidos" : "Requerimientos Internos Realizados"));
                    indicador.CharData = GetCharData(totales, indicador.Count);
                }
            }

        }
        private void GetRemitosPendientes(TableroModel tablero, string tipcom, RemitoInternoRequest request, List<RemitoInterno> remitos, UsuarioModel user)
        {
            if (!Security.TienePermiso(Security.Permisos.RemitosInternosPendientes, user) && tipcom == "RIP")
                return;
            if (!Security.TienePermiso(Security.Permisos.RequerimientosInternosPendientes, user) && tipcom == "RQP")
                return;

            if (remitos != null && remitos.Count > 0)
            {
                remitos = remitos.Where(x =>
                    ((IEnumerable<NumericValueSelectListItem>)ViewBag.Sucursales).ToList()
                    .Exists(c => c.Value == Convert.ToInt32(x.DepositoOrigen / 100))).ToList();

                var value = remitos.Sum(x => x.Total);

                var preList = remitos.Select(x => x.Items).ToList();
                var detalles = new List<DetalleRemitoInterno>();
                preList.ForEach(x =>
                {
                    detalles.AddRange(x.ToArray());
                });
                IEnumerable<IGrouping<string, DetalleRemitoInterno>> listxcodart;
                listxcodart = detalles.GroupBy(x => x.CodigoArticulo);
                var distincArt = listxcodart.Select(x => x.FirstOrDefault()).ToList();
                var totalArticulos = distincArt.Count();


                var valueStr = AspNetUtils.ToStringDecimal(value, true, "es-AR", 2);
                tablero.Indicadores.Add(new IndicadorModel
                {
                    Tipcom = tipcom,
                    Title = tipcom == "RIP" ? "Remitos Internos Pendientes" : "Requerimientos Internos Pendientes",
                    Count = remitos.Count,
                    Value = remitos.Sum(x => x.Total),
                    ValueStr = valueStr,
                    SubTitle = totalArticulos.ToString() + " Articulos",
                    ListData = GetListData(remitos),
                    Order = tipcom == "RIP" ? 12 : 14,
                    HeaderSupport = true,
                    ListArt = GetListData(detalles)
                });
            }

            if (remitos.Count > 0)
            {
                if (tablero.Indicadores.Count > 0)
                {
                    IEnumerable<IGrouping<int, RemitoInterno>> listxsuc;
                    listxsuc = remitos.GroupBy(x => Convert.ToInt32(x.DepositoOrigen / 100));
                    if (request.Coddeposori == 0)
                        listxsuc = remitos.GroupBy(x => x.DepositoOrigen);

                    List<TotalesModel> totales = new List<TotalesModel>();
                    foreach (var suc in listxsuc)
                    {
                        var idsucursal = Convert.ToInt32(suc.Key / 100);
                        var total = new TotalesModel();
                        total.IdValor = idsucursal;
                        total.Valor = suc.ToList().Sum(x => x.Total);
                        total.Count = suc.ToList().Count();
                        total.Valorstr = AspNetUtils.ToStringDecimal(total.Valor, true, "es-AR", 2);
                        try
                        {
                            total.NombreValor = ((IEnumerable<NumericValueSelectListItem>)ViewBag.Sucursales)
                        .ToList().FirstOrDefault(x => x.Value == idsucursal).Text;

                            if (request.Coddeposori == 0)
                            {
                                var arraydepos = suc.ToList()[0].NombreDepositoOrigen.Split("-".ToCharArray());
                                if (arraydepos.Length > 1)
                                    total.NombreValor = arraydepos[1];
                                else
                                    total.NombreValor = suc.ToList()[0].NombreDepositoOrigen;
                            }

                            totales.Add(total);
                        }
                        catch
                        {
                        }

                    }

                    var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == (tipcom == "RIP" ? "Remitos Internos Pendientes" : "Requerimientos Internos Pendientes"));
                    indicador.CharData = GetCharData(totales, indicador.Count);
                }
            }

        }
        private void GetEtiquetasGondola(TableroModel tablero, string baseUrl, string tipcom)
        {
            using (HttpClient client = new HttpClient())
            {
                var idSucursal = tablero.IdSucursal;
                if (tablero.IdSucursal > 0)
                    idSucursal = tablero.IdSucursal;



                string URL = baseUrl + "etiquetas/-/-/";
                if (tablero.FechaDesde.HasValue)
                {
                    URL += tablero.FechaDesde.Value.ToString("yyyyMMdd") + "/";
                }
                else
                {
                    URL += "-/";
                }
                if (tablero.FechaHasta.HasValue)
                {
                    URL += tablero.FechaHasta.Value.ToString("yyyyMMdd") + "/";
                }
                else
                {
                    URL += "-/";
                }

                URL += tablero.IdDeposito + "/";
                URL += idSucursal + "/";
                URL += tablero.IdUsuario + "/";
                URL += tablero.IdEmpresa + "/0";

                var responseTask = client.GetAsync(URL);
                responseTask.Wait();
                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<List<EtiquetaModel>>();
                    readTask.Wait();
                    var responseJson = result.Content.ReadAsStringAsync();
                    var etiquetas = readTask.Result;
                    if (tablero.Sucursales != null && tablero.Sucursales.Length > 0)
                    {
                        etiquetas = etiquetas.Where(x => tablero.Sucursales.Contains(Convert.ToInt32(x.IdDeposito / 100))).ToList();

                    }
                    if (etiquetas != null && etiquetas.Count > 0)
                    {
                        etiquetas = etiquetas.Where(x =>
                            ((IEnumerable<NumericValueSelectListItem>)ViewBag.Sucursales).ToList()
                            .Exists(c => c.Value == Convert.ToInt32(x.IdDeposito / 100))).ToList();


                        var value = etiquetas.Sum(x => x.Total);
                        var totalArticulos = etiquetas.Count();
                        var valueStr = AspNetUtils.ToStringDecimal(value, true, "es-AR", 2);
                        tablero.Indicadores.Add(new IndicadorModel
                        {
                            Tipcom = tipcom,
                            Title = "Etiquetas de Góndola",
                            Count = etiquetas.Count,
                            Value = value,
                            ValueStr = valueStr,
                            ListData = GetListData(etiquetas),
                            Order = 20,
                            HeaderSupport = true,
                            SubTitle = totalArticulos.ToString() + " Articulos"
                        }); ;
                    }

                    if (etiquetas.Count > 0)
                    {
                        if (tablero.Indicadores.Count > 0)
                        {
                            IEnumerable<IGrouping<int, EtiquetaModel>> listxsuc;
                            listxsuc = etiquetas.GroupBy(x => Convert.ToInt32(x.IdDeposito / 100));
                            if (tablero.IdDeposito == 0)
                                listxsuc = etiquetas.GroupBy(x => x.IdDeposito);
                            if (tablero.IdUsuario == 0)
                                listxsuc = etiquetas.GroupBy(x => x.IdUsuario);

                            List<TotalesModel> totales = new List<TotalesModel>();
                            foreach (var suc in listxsuc)
                            {
                                var idsucursal = Convert.ToInt32(suc.ElementAt(0).IdDeposito / 100);
                                var total = new TotalesModel();
                                total.IdValor = idsucursal;
                                total.Valor = suc.ToList().Sum(x => x.Total);
                                total.Count = suc.ToList().Count();
                                total.Valorstr =  AspNetUtils.ToStringDecimal(total.Valor, true, "es-AR", 2);
                                total.Count = suc.Count();
                                try
                                {
                                    total.NombreValor = ((IEnumerable<NumericValueSelectListItem>)ViewBag.Sucursales)
                                .ToList().FirstOrDefault(x => x.Value == idsucursal).Text;

                                    if (tablero.IdDeposito == 0)
                                        total.NombreValor = suc.ToList()[0].NombreDeposito;

                                    if(tablero.IdUsuario == 0)
                                    {
                                        if (suc.ElementAt(0).IdUsuario == -99)
                                            total.NombreValor = "SoftHouse";
                                        else
                                        {
                                            var user = _userBC.GetPorId(suc.ElementAt(0).IdUsuario);
                                            total.NombreValor = user.Nombre;
                                        }
                                    }
                                    totales.Add(total);
                                }
                                catch
                                {
                                }

                            }

                            var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == "Etiquetas de Góndola");
                            indicador.CharData = GetCharData(totales, indicador.Count);
                        }
                    }

                }
            }
        }
        private void GetDevolucionMercaderia(TableroModel tablero, string baseUrl, string tipcom)
        {
            var request = new RecepcionMercaderiaRequest();
            request.Id = 0;
            request.NumeroRecepcion = 0;
            request.Tipo = tipcom;

            if (tablero.IdSucursal > 0)
                request.IdSucursal = tablero.IdSucursal;

            request.CodigoDeposito = tablero.IdDeposito;

            request.FechaDesde = tablero.FechaDesde;
            request.FechaHasta = tablero.FechaHasta;

            request.Sucursales = tablero.Sucursales;
            request.SucursalesDestino = tablero.SucursalesDestino;

            var devoluciones = new List<DevolucionMercaderia>();
            if (WithoutApi)
            {
                baseUrl = AspNetUtils.GetSetting("URIWEBAPI") + "devoluciones";
                //{tipcom}/{nrodev}/{coddepos}/{codsuc}/{fechadesde}/{fechahasta}/{codusu}/{codemp}
                baseUrl += "/-/" + request.NumeroRecepcion + "/" + request.CodigoDeposito
                    + "/" + request.IdSucursal;

                if (tablero.FechaDesde.HasValue)
                {
                    baseUrl += "/" + tablero.FechaDesde.Value.ToString("yyyyMMdd");
                }
                else
                {
                    baseUrl += "/-";
                }
                if (tablero.FechaHasta.HasValue)
                {
                    baseUrl += "/" + tablero.FechaHasta.Value.ToString("yyyyMMdd");
                }
                else
                {
                    baseUrl += "/-";
                }

                baseUrl += "/" + tablero.IdUsuario;
                baseUrl += "/" + tablero.IdEmpresa;

                devoluciones = UtilUI.GetAsyncApi<DevolucionMercaderia>(baseUrl);

            }
            else
            {
                var data = JsonConvert.SerializeObject(request);
                string requestUrl = "GetAllDevolucionMercaderia/?data=";
                if (!string.IsNullOrEmpty(baseUrl))
                {
                    devoluciones = UtilUI.GetCollections<DevolucionMercaderia>(baseUrl, requestUrl, data);
                }
            }

            if (devoluciones != null && devoluciones.Count > 0)
            {
                devoluciones = devoluciones.Where(x =>
                    ((IEnumerable<NumericValueSelectListItem>)ViewBag.Sucursales).ToList()
                    .Exists(c => c.Value == x.IdSucursal)).ToList();



                var preList = devoluciones.Select(x => x.Items).ToList();
                var detalles = new List<DetalleDevolucionMercaderia>();
                preList.ForEach(x =>
                {
                    detalles.AddRange(x.ToArray());
                });
                IEnumerable<IGrouping<string, DetalleDevolucionMercaderia>> listxcodart;
                listxcodart = detalles.GroupBy(x => x.CodigoArticulo);
                var distincArt = listxcodart.Select(x => x.FirstOrDefault()).ToList();
                var totalArticulos = distincArt.Count();

                var value = devoluciones.Sum(x => x.Total);
                var valueStr = AspNetUtils.ToStringDecimal(value, true, "es-AR", 2);

                tablero.Indicadores.Add(new IndicadorModel
                {
                    Tipcom = tipcom,
                    Title = "Devoluciones de Mercaderías",
                    Count = devoluciones.Count,
                    Value = value,
                    ValueStr = valueStr,
                    ListData = GetListData(devoluciones),
                    ListArt = GetListData(detalles),
                    Order = 16,
                    HeaderSupport = true,
                    SubTitle = totalArticulos.ToString() + " Articulos"
                });
            }

            if (devoluciones != null && devoluciones.Count > 0)
            {
                if (tablero.Indicadores.Count > 0)
                {
                    IEnumerable<IGrouping<int, DevolucionMercaderia>> listxsuc;
                    listxsuc = devoluciones.GroupBy(x => Convert.ToInt32(x.CodigoDeposito / 100));
                    if (request.CodigoDeposito == 0)
                        listxsuc = devoluciones.GroupBy(x => x.CodigoDeposito);

                    List<TotalesModel> totales = new List<TotalesModel>();
                    foreach (var suc in listxsuc)
                    {
                        var idsucursal = Convert.ToInt32(suc.Key / 100);
                        var total = new TotalesModel();
                        total.IdValor = idsucursal;
                        total.Valor = suc.ToList().Sum(x => x.Total);
                        total.Count = suc.ToList().Count();
                        total.Valorstr = AspNetUtils.ToStringDecimal(total.Valor, true, "es-AR", 2);
                        try
                        {
                            total.NombreValor = ((IEnumerable<NumericValueSelectListItem>)ViewBag.Sucursales)
                        .ToList().FirstOrDefault(x => x.Value == idsucursal).Text;

                            if (request.CodigoDeposito == 0)
                                total.NombreValor = suc.ToList()[0].NombreDeposito;

                            totales.Add(total);
                        }
                        catch
                        {
                        }

                    }

                    var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == "Devoluciones de Mercaderías");
                    indicador.CharData = GetCharData(totales, indicador.Count);
                }
            }
        }
        private void GetRecepcionMercaderia(TableroModel tablero, string baseUrl, string tipcom)
        {
            var request = new RecepcionMercaderiaRequest();
            request.Id = 0;
            request.NumeroRecepcion = 0;
            request.Tipo = tipcom;

            if (tablero.IdSucursal > 0)
                request.IdSucursal = tablero.IdSucursal;

            request.CodigoDeposito = tablero.IdDeposito;

            request.FechaDesde = tablero.FechaDesde;
            request.FechaHasta = tablero.FechaHasta;

            request.Sucursales = tablero.Sucursales;
            request.SucursalesDestino = tablero.SucursalesDestino;

            var recepciones = new List<RecepcionMercaderia>();

            if (WithoutApi)
            {
                baseUrl = AspNetUtils.GetSetting("URIWEBAPI") + "recepciones";
                //{tipcom}/{nrorec}/{coddepos}/{codsuc}/{fechadesde}/{fechahasta}/{codusu}/{codemp}
                baseUrl += "/-/" + request.NumeroRecepcion + "/" + request.CodigoDeposito
                    + "/" + request.IdSucursal;

                if (tablero.FechaDesde.HasValue)
                {
                    baseUrl += "/" + tablero.FechaDesde.Value.ToString("yyyyMMdd");
                }
                else
                {
                    baseUrl += "/-";
                }
                if (tablero.FechaHasta.HasValue)
                {
                    baseUrl += "/" + tablero.FechaHasta.Value.ToString("yyyyMMdd");
                }
                else
                {
                    baseUrl += "/-";
                }

                baseUrl += "/" + tablero.IdUsuario;
                baseUrl += "/" + tablero.IdEmpresa;

                recepciones = UtilUI.GetAsyncApi<RecepcionMercaderia>(baseUrl);

            }
            else
            {
                string requestUrl = "GetAllRecepcionMercaderia/?data=";
                var data = JsonConvert.SerializeObject(request);
                if (!string.IsNullOrEmpty(baseUrl))
                {
                    recepciones = UtilUI.GetCollections<RecepcionMercaderia>(baseUrl, requestUrl, data);
                }
            }
            if (recepciones != null && recepciones.Count > 0)
            {
                recepciones = recepciones.Where(x =>
                    ((IEnumerable<NumericValueSelectListItem>)ViewBag.Sucursales).ToList()
                    .Exists(c => c.Value == x.IdSucursal)).ToList();


                var preList = recepciones.Select(x => x.Items).ToList();
                var detalles = new List<DetalleRecepcionMercaderia>();
                preList.ForEach(x =>
                {
                    detalles.AddRange(x.ToArray());
                });
                IEnumerable<IGrouping<string, DetalleRecepcionMercaderia>> listxcodart;
                listxcodart = detalles.GroupBy(x => x.CodigoArticulo);
                var distincArt = listxcodart.Select(x => x.FirstOrDefault()).ToList();
                var totalArticulos = distincArt.Count();


                var value = recepciones.Sum(x => x.Total);
                var valueStr = AspNetUtils.ToStringDecimal(value, true, "es-AR", 2);
                tablero.Indicadores.Add(new IndicadorModel
                {
                    Tipcom = tipcom,
                    Title = "Recepciones de Mercaderías",
                    Count = recepciones.Count,
                    Value = recepciones.Sum(x => x.Total),
                    ValueStr = valueStr,
                    ListData = GetListData(recepciones),
                    ListArt = GetListData(detalles),
                    Order = 15,
                    HeaderSupport = true,
                    SubTitle = totalArticulos.ToString() + " Articulos"
                });
            }

            if (recepciones != null && recepciones.Count > 0)
            {
                if (tablero.Indicadores.Count > 0)
                {
                    IEnumerable<IGrouping<int, RecepcionMercaderia>> listxsuc;
                    listxsuc = recepciones.GroupBy(x => Convert.ToInt32(x.CodigoDeposito / 100));
                    if (request.CodigoDeposito == 0)
                        listxsuc = recepciones.GroupBy(x => x.CodigoDeposito);

                    List<TotalesModel> totales = new List<TotalesModel>();
                    foreach (var suc in listxsuc)
                    {
                        var idsucursal = Convert.ToInt32(suc.Key / 100);
                        var total = new TotalesModel();
                        total.IdValor = idsucursal;
                        total.Valor = suc.ToList().Sum(x => x.Total);
                        total.Count = suc.ToList().Count();
                        total.Valorstr = AspNetUtils.ToStringDecimal(total.Valor, true, "es-AR", 2);
                        try
                        {
                            total.NombreValor = ((IEnumerable<NumericValueSelectListItem>)ViewBag.Sucursales)
                        .ToList().FirstOrDefault(x => x.Value == idsucursal).Text;

                            if (request.CodigoDeposito == 0)
                                total.NombreValor = suc.ToList()[0].NombreDeposito;

                            totales.Add(total);
                        }
                        catch
                        {
                        }

                    }

                    var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == "Recepciones de Mercaderías");
                    indicador.CharData = GetCharData(totales, indicador.Count);
                }
            }
        }
        private void GetInventario(TableroModel tablero, string baseUrl, string tipcom)
        {
            var request = new RecepcionMercaderiaRequest();
            request.Id = 0;
            request.NumeroRecepcion = 0;
            request.Tipo = tipcom;

            if (tablero.IdSucursal > 0)
                request.IdSucursal = tablero.IdSucursal;

            request.CodigoDeposito = tablero.IdDeposito;

            request.FechaDesde = tablero.FechaDesde;
            request.FechaHasta = tablero.FechaHasta;

            request.Sucursales = tablero.Sucursales;
            request.SucursalesDestino = tablero.SucursalesDestino;

            var inventarios = new List<Inventario>();

            if (WithoutApi)
            {
                baseUrl = AspNetUtils.GetSetting("URIWEBAPI") + "inventarios";
                //{coddepos}/{numero}/{fechadesde}/{fechahasta}/{codusu}/{codemp}
                baseUrl += "/" + request.CodigoDeposito + "/" + request.NumeroRecepcion;

                if (tablero.FechaDesde.HasValue)
                {
                    baseUrl += "/" + tablero.FechaDesde.Value.ToString("yyyyMMdd");
                }
                else
                {
                    baseUrl += "/-";
                }
                if (tablero.FechaHasta.HasValue)
                {
                    baseUrl += "/" + tablero.FechaHasta.Value.ToString("yyyyMMdd");
                }
                else
                {
                    baseUrl += "/-";
                }

                baseUrl += "/" + tablero.IdUsuario;
                baseUrl += "/" + tablero.IdEmpresa;

                inventarios = UtilUI.GetAsyncApi<Inventario>(baseUrl);

            }
            else
            {
                string requestUrl = "GetAllInventario/?data=";
                var data = JsonConvert.SerializeObject(request);
                if (!string.IsNullOrEmpty(baseUrl))
                {
                    inventarios = UtilUI.GetCollections<Inventario>(baseUrl, requestUrl, data);
                }
            }
            if (inventarios != null && inventarios.Count > 0)
            {
                inventarios = inventarios.Where(x =>
                    ((IEnumerable<NumericValueSelectListItem>)ViewBag.Sucursales).ToList()
                    .Exists(c => c.Value == Convert.ToInt32(x.CodigoDeposito / 100))).ToList();


                IEnumerable<IGrouping<string, Inventario>> listxcodart;
                listxcodart = inventarios.GroupBy(x => x.CodigoArticulo);
                var distincArt = listxcodart.Select(x => x.FirstOrDefault()).ToList();
                var totalArticulos = listxcodart.Count();


                var value = inventarios.Sum(x => x.VentaFinal * x.StockActual);
                var valueStr = AspNetUtils.ToStringDecimal(value, true, "es-AR", 2);
                tablero.Indicadores.Add(new IndicadorModel
                {
                    Tipcom = tipcom,
                    Title = "Inventarios de Stock",
                    Count = inventarios.Count,
                    Value = inventarios.Sum(x => x.VentaFinal * x.StockActual),
                    ValueStr = valueStr,
                    ListData = GetListData(inventarios),
                    ListArt = GetListArtData(inventarios),
                    Order = 17,
                    HeaderSupport = true,
                    SubTitle = totalArticulos.ToString() + " Articulos"
                });
            }

            if (inventarios.Count > 0)
            {
                if (tablero.Indicadores.Count > 0)
                {
                    IEnumerable<IGrouping<int, Inventario>> listxsuc;
                    listxsuc = inventarios.GroupBy(x => Convert.ToInt32(x.CodigoDeposito / 100));
                    if (request.CodigoDeposito == 0)
                        listxsuc = inventarios.GroupBy(x => x.CodigoDeposito);

                    List<TotalesModel> totales = new List<TotalesModel>();
                    foreach (var suc in listxsuc)
                    {
                        var idsucursal = Convert.ToInt32(suc.Key / 100);
                        var total = new TotalesModel();
                        total.IdValor = idsucursal;
                        total.Valor = suc.ToList().Sum(x => x.VentaFinal * x.StockActual);
                        total.Count = suc.ToList().Count();
                        total.Valorstr = AspNetUtils.ToStringDecimal(total.Valor, true, "es-AR", 2);
                        try
                        {
                            total.NombreValor = ((IEnumerable<NumericValueSelectListItem>)ViewBag.Sucursales)
                        .ToList().FirstOrDefault(x => x.Value == idsucursal).Text;

                            //if (request.CodigoDeposito == 0)
                            //    total.NombreValor = suc.ToList()[0].NombreDeposito;

                            totales.Add(total);
                        }
                        catch
                        {
                        }

                    }

                    var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == "Inventarios de Stock");
                    indicador.CharData = GetCharData(totales, indicador.Count);
                }
            }
        }
        private void GetAjusteDeStock(TableroModel tablero, string baseUrl, string tipcom)
        {
            var request = new RecepcionMercaderiaRequest();
            request.Id = 0;
            request.NumeroRecepcion = 0;
            request.Tipo = tipcom;

            if (tablero.IdSucursal > 0)
                request.IdSucursal = tablero.IdSucursal;

            request.CodigoDeposito = tablero.IdDeposito;

            request.FechaDesde = tablero.FechaDesde;
            request.FechaHasta = tablero.FechaHasta;

            request.Sucursales = tablero.Sucursales;
            request.SucursalesDestino = tablero.SucursalesDestino;

            var ajustes = new List<Ajuste>();

            if (WithoutApi)
            {
                baseUrl = AspNetUtils.GetSetting("URIWEBAPI") + "ajustes";
                //{coddepos}/{numero}/{fechadesde}/{fechahasta}/{codusu}/{codemp}
                baseUrl += "/" + request.CodigoDeposito + "/" + request.NumeroRecepcion;

                if (tablero.FechaDesde.HasValue)
                {
                    baseUrl += "/" + tablero.FechaDesde.Value.ToString("yyyyMMdd");
                }
                else
                {
                    baseUrl += "/-";
                }
                if (tablero.FechaHasta.HasValue)
                {
                    baseUrl += "/" + tablero.FechaHasta.Value.ToString("yyyyMMdd");
                }
                else
                {
                    baseUrl += "/-";
                }

                baseUrl += "/" + tablero.IdUsuario;
                baseUrl += "/" + tablero.IdEmpresa;

                ajustes = UtilUI.GetAsyncApi<Ajuste>(baseUrl);

            }
            else
            {
                string requestUrl = "GetAllAjustes/?data=";
                var data = JsonConvert.SerializeObject(request);
                if (!string.IsNullOrEmpty(baseUrl))
                {
                    ajustes = UtilUI.GetCollections<Ajuste>(baseUrl, requestUrl, data);
                }
            }
            if (ajustes != null && ajustes.Count > 0)
            {
                ajustes = ajustes.Where(x =>
                    ((IEnumerable<NumericValueSelectListItem>)ViewBag.Sucursales).ToList()
                    .Exists(c => c.Value == Convert.ToInt32(x.CodigoDeposito / 100))).ToList();


                IEnumerable<IGrouping<string, Ajuste>> listxcodart;
                listxcodart = ajustes.GroupBy(x => x.CodigoArticulo);
                var distincArt = listxcodart.Select(x => x.FirstOrDefault()).ToList();
                var totalArticulos = listxcodart.Count();


                var value = ajustes.Sum(x => x.Valor);
                var valueStr = AspNetUtils.ToStringDecimal(value, true, "es-AR", 2);
                tablero.Indicadores.Add(new IndicadorModel
                {
                    Tipcom = tipcom,
                    Title = "Ajustes de Stock",
                    Count = ajustes.Count,
                    Value = ajustes.Sum(x => x.Valor),
                    ValueStr = valueStr,
                    ListData = GetListData(ajustes),
                    ListArt = GetListArtData(ajustes),
                    Order = 17,
                    HeaderSupport = true,
                    SubTitle = totalArticulos.ToString() + " Articulos"
                });
            }

            if (ajustes.Count > 0)
            {
                if (tablero.Indicadores.Count > 0)
                {
                    IEnumerable<IGrouping<int, Ajuste>> listxsuc;
                    listxsuc = ajustes.GroupBy(x => Convert.ToInt32(x.CodigoDeposito / 100));
                    if (request.CodigoDeposito == 0)
                        listxsuc = ajustes.GroupBy(x => x.CodigoDeposito);

                    List<TotalesModel> totales = new List<TotalesModel>();
                    foreach (var suc in listxsuc)
                    {
                        var idsucursal = Convert.ToInt32(suc.Key / 100);
                        var total = new TotalesModel();
                        total.IdValor = idsucursal;
                        total.Valor = suc.ToList().Sum(x => x.Valor);
                        total.Count = suc.ToList().Count();
                        total.Valorstr = AspNetUtils.ToStringDecimal(total.Valor, true, "es-AR", 2);
                        try
                        {
                            total.NombreValor = ((IEnumerable<NumericValueSelectListItem>)ViewBag.Sucursales)
                        .ToList().FirstOrDefault(x => x.Value == idsucursal).Text;

                            //if (request.CodigoDeposito == 0)
                            //    total.NombreValor = suc.ToList()[0].NombreDeposito;

                            totales.Add(total);
                        }
                        catch
                        {
                        }

                    }

                    var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == "Ajustes de Stock");
                    indicador.CharData = GetCharData(totales, indicador.Count);
                }
            }
        }
        private int FromSucursalSIGA(int idSucursal)
        {
            if (Session["_user"] != null)
            {
                var user = (UsuarioModel)Session["_user"];

                using (var client = new HttpClient())
                {
                    //La uri debe venir del config
                    client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));

                    var responseTask = client.GetAsync("sucursal/siga/" + user.IdEmpresa + "/" + idSucursal);
                    responseTask.Wait();

                    var result = responseTask.Result;
                    if (result.IsSuccessStatusCode)
                    {
                        var readTask = result.Content.ReadAsAsync<SucursalModel>();
                        readTask.Wait();
                        return readTask.Result.Id;
                    }
                    else
                    {
                        return 0;
                    }
                }
            }
            return 0;
        }
        private int ToSucursalSIGA(int idSucursal)
        {
            using (var client = new HttpClient())
            {
                //La uri debe venir del config
                client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));

                var responseTask = client.GetAsync("sucursal/" + idSucursal);
                responseTask.Wait();

                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<SucursalModel>();
                    readTask.Wait();
                    return readTask.Result.CodigoInterno;
                }
                else
                {
                    return 0;
                }
            }

        }
        [HttpGet]
        public ActionResult SetDeposito(int idSucursal)
        {

            if (Session["_user"] != null)
            {
                var user = (UsuarioModel)Session["_user"];
                ViewBag.Sucursales = (IEnumerable<NumericValueSelectListItem>)GetSucursalesCombo(user.IdEmpresa, user.IsBackdoor || user.IsSuperUser);
                if (idSucursal > 0)
                {
                    ViewBag.Depositos = (IEnumerable<NumericValueSelectListItem>)GetDepositosCombo(idSucursal, user.UrlApi);
                    Session["Depos"] = ViewBag.Depositos;

                }
                else
                {
                    ViewBag.Depositos = new List<NumericValueSelectListItem>{
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Deposito",
                        Value = 0
                    }};
                    Session["Depos"] = ViewBag.Depositos;
                }
            }

            var data = (List<NumericValueSelectListItem>)ViewBag.Depositos;
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult SetDepositoDestino(int idSucursal)
        {

            if (Session["_user"] != null)
            {
                var user = (UsuarioModel)Session["_user"];
                ViewBag.SucursalesDestino = (IEnumerable<NumericValueSelectListItem>)GetSucursalesCombo(user.IdEmpresa, user.IsBackdoor || user.IsSuperUser);
                if (idSucursal > 0)
                {
                    ViewBag.DepositosDestino = (IEnumerable<NumericValueSelectListItem>)GetDepositosCombo(idSucursal, user.UrlApi);
                    Session["DeposDestino"] = ViewBag.DepositosDestino;
                }
                else
                {
                    ViewBag.DepositosDestino = new List<NumericValueSelectListItem>{
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Deposito",
                        Value = 0
                    }};
                    Session["DeposDestino"] = ViewBag.DepositosDestino;
                }
            }

            var data = (List<NumericValueSelectListItem>)ViewBag.DepositosDestino;
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult GetDetalle(string title)
        {
            var listData = new List<DetalleIndicadorModel>();
            listData.Add(new DetalleIndicadorModel
            {
                Items = new List<string> { "Numero", "Fecha", "Origen", "Destino", "Total" }
            });
            if (Session["Tablero"] != null)
            {
                TableroModel tablero = (TableroModel)(Session["Tablero"]);
                var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == title);
                if (indicador != null)
                {
                    if (indicador.ListData != null)
                    {
                        listData = indicador.ListData;
                    }
                }
                listData[0].Tipo = indicador.Tipcom;
            }

            return PartialView("Detalle", listData);
            //Session["DetalleIndicador"] = listData;
            //return Json(listData, JsonRequestBehavior.AllowGet);

        }
        [HttpGet]
        public ActionResult GetDetalleCupones(string title, int codtar, int codsuc)
        {
            var listData = new List<DetalleIndicadorModel>();
            Session["codsuc"] = codsuc;
            Session["codtar"] = codtar;
            Session["title"] = title;
            var total = (decimal)0.00;
            var count = 0;
            listData.Add(new DetalleIndicadorModel
            {
                //"Tarjeta", 
                Items = codsuc > 0 ? new List<string> { "Cliente","Nº Cupon", "Nº Tarjeta", "Comprobante"
                    , "Fecha", "Plan", "Cuotas", "Interes (%)", "Interes ($)", "Importe"}
                : new List<string> { "Brand", "Cliente", "Nº Cupon", "Nº Tarjeta", "Comprobante"
                    , "Fecha", "Plan", "Cuotas", "Interes (%)", "Interes ($)", "Importe"}
            });

            if (Session["Tablero"] != null)
            {
                TableroModel tablero = (TableroModel)Session["Tablero"];
                var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == title);
                if (indicador != null)
                {
                    if (indicador.Totales != null)
                    {
                        var json = indicador.Totales.FirstOrDefault(x => x.IdValor == codtar).ChildJson;
                        var cupones = JsonConvert.DeserializeObject<List<CuponesPorSucursalResponse>>(json);
                        foreach (var cupon in cupones)
                        {
                            listData.Add(new DetalleIndicadorModel
                            {
                                //cupon.Tarjeta, 
                                Items = codsuc > 0 ? new List<string> {cupon.Cliente, cupon.Cupon.ToString(), cupon.NroTarjeta
                                , cupon.Comprobante, cupon.Fecha.Value.ToString("dd/MM/yyy"), cupon.Plan, cupon.Cuotas.ToString()
                                , cupon.PorcentajeInteresStr, cupon.ImporteInteresStr, cupon.ImporteStr}
                                : new List<string> {cupon.Sucursal, cupon.Cliente, cupon.Cupon.ToString(), cupon.NroTarjeta
                                , cupon.Comprobante, cupon.Fecha.Value.ToString("dd/MM/yyy"), cupon.Plan, cupon.Cuotas.ToString()
                                , cupon.PorcentajeInteresStr, cupon.ImporteInteresStr, cupon.ImporteStr}
                            });
                            count++;
                            total += (decimal)cupon.Importe;

                        }
                        listData.Add(new DetalleIndicadorModel
                        {
                            //"left", 
                            Items = codsuc > 0 ? new List<string>  { "left", "right", "right", "left", "right", "left", "right", "right", "right", "right" }
                            : new List<string> { "left", "left", "right", "right", "left", "right", "left", "right", "right", "right", "right" }
                        });

                    }
                    listData[0].Tipo = indicador.Tipcom;
                }
            }
            listData[0].Cantidad = count.ToString();
            listData[0].Total = AspNetUtils.ToStringDecimal(total, true, "es-AR", 2);

            return PartialView("Detalle", listData);
        }
        [HttpGet]
        public ActionResult GetFilterDetalleCupones(string title, string filter, int codtar, int codsuc)
        {
            var listData = new List<DetalleIndicadorModel>();
            Session["codsuc"] = codsuc;
            Session["codtar"] = codtar;
            Session["title"] = title;
            var total = (double)0.00;
            var count = 0;
            listData.Add(new DetalleIndicadorModel
            {
                //"Tarjeta", 
                Items = codsuc > 0 ? new List<string> { "Cliente","Nº Cupon", "Nº Tarjeta", "Comprobante"
                    , "Fecha", "Plan", "Cuotas", "Interes (%)", "Interes ($)", "Importe"}
                : new List<string> { "Brand", "Cliente", "Nº Cupon", "Nº Tarjeta", "Comprobante"
                    , "Fecha", "Plan", "Cuotas", "Interes (%)", "Interes ($)", "Importe"}
            });

            if (Session["Tablero"] != null)
            {
                TableroModel tablero = (TableroModel)Session["Tablero"];
                var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == title);
                if (indicador != null)
                {
                    if (indicador.Totales != null)
                    {
                        var json = indicador.Totales.FirstOrDefault(x => x.IdValor == codtar).ChildJson;
                        var cupones = JsonConvert.DeserializeObject<List<CuponesPorSucursalResponse>>(json);

                        if (codsuc > 0)
                        {
                            cupones = cupones.Where(x => x.IdSucursal == codsuc).ToList();
                        }
                        if (!string.IsNullOrEmpty(filter))
                        {
                            cupones = cupones.Where(x => 
                            x.Cliente.Trim().ToUpper().Contains(filter.Trim().ToUpper())
                            || x.Comprobante.Trim().ToUpper().Contains(filter.Trim().ToUpper())
                            || x.NroTarjeta.Trim().ToUpper().Contains(filter.Trim().ToUpper())
                            || x.Plan.Trim().ToUpper().Contains(filter.Trim().ToUpper())).ToList();
                        }
                         foreach (var cupon in cupones)
                        {
                            listData.Add(new DetalleIndicadorModel
                            {
                                //cupon.Tarjeta, 
                                Items = codsuc > 0 ? new List<string> {cupon.Cliente, cupon.Cupon.ToString(), cupon.NroTarjeta
                                , cupon.Comprobante, cupon.Fecha.Value.ToString("dd/MM/yyy"), cupon.Plan, cupon.Cuotas.ToString()
                                , cupon.PorcentajeInteresStr, cupon.ImporteInteresStr, cupon.ImporteStr}
                                : new List<string> {cupon.Sucursal, cupon.Cliente, cupon.Cupon.ToString(), cupon.NroTarjeta
                                , cupon.Comprobante, cupon.Fecha.Value.ToString("dd/MM/yyy"), cupon.Plan, cupon.Cuotas.ToString()
                                , cupon.PorcentajeInteresStr, cupon.ImporteInteresStr, cupon.ImporteStr}
                            });
                            count++;
                            total += cupon.Importe;
                        }
                        listData.Add(new DetalleIndicadorModel
                        {
                            //"left", 
                            Items = codsuc > 0 ? new List<string> { "left", "right", "right", "left", "right", "left", "right", "right", "right", "right" }
                            : new List<string> { "left", "left", "right", "right", "left", "right", "left", "right", "right", "right", "right" }
                        });

                    }
                    listData[0].Tipo = indicador.Tipcom;
                }
            }

            listData[0].Cantidad = count.ToString();
            listData[0].Total = AspNetUtils.ToStringDecimal((decimal)total, true, "es-AR", 2);
            return PartialView("Detalle", listData);
            //return Json(data);
        }
        [HttpGet]
        public ActionResult GetDetalleTareasPorUsuario(string title, int codusu)
        {
            Session["codusu"] = codusu;
            Session["title"] = title;
            var listData = new List<DetalleIndicadorModel>();
            listData.Add(new DetalleIndicadorModel
            {
                Items = new List<string> { "Tarea", "Estado", "Comentario", "Sucursal" }
            });
            if (Session["Tablero"] != null)
            {
                TableroModel tablero = (TableroModel)Session["Tablero"];
                var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == title);
                if (indicador != null)
                {
                    if (indicador.Totales != null)
                    {
                        var tareas = indicador.Totales.FirstOrDefault(x => x.IdValor == codusu).Child;
                        foreach (var tarea in tareas)
                        {
                            listData.Add(new DetalleIndicadorModel
                            {
                                Items = new List<string> { tarea.NombreValor, tarea.Valorstr, tarea.NombreAbreviadoValor, tarea.ChildJson }
                            });

                        }
                        listData.Add(new DetalleIndicadorModel
                        {
                            Items = new List<string> { "left", "left", "left", "center" }
                        });
                        listData[0].Tipo = indicador.Tipcom;

                    }
                }
            }

            return PartialView("Detalle", listData);
        }
        [HttpGet]
        public ActionResult GetDetalleImagen(string title, string id) 
        {
            var listData = new List<PhotoModel>();
            if (Session["Tablero"] != null) 
            {
                TableroModel tablero = (TableroModel)Session["Tablero"];
                var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == title);
                int.TryParse(id.Split("|".ToCharArray())[0], out int _id);
                int.TryParse(id.Split("|".ToCharArray())[1], out int _idtarea);
                int.TryParse(id.Split("|".ToCharArray())[2], out int codusu);
                
                var tareas = indicador.Totales.FirstOrDefault(x => x.IdValor == codusu).Child;
                foreach (var tarea in tareas)
                {
                    if (!string.IsNullOrEmpty(tarea.ChildJson)) {
                        var task = JsonConvert.DeserializeObject<TareaxUsuarioModel>(tarea.ChildJson); 
                        if(task.Id == _id && task.IdTarea == _idtarea)
                        {
                            string path = AspNetUtils.GetSetting("UrlImage") + "Task/" + tablero.IdEmpresa + "/" + _idtarea.ToString();

                            if (task.Recurrente)
                            {
                                path += "/Recurrence/" + _id.ToString();
                            }
                            task.Photos.ForEach(x=> {
                                listData.Add(new PhotoModel {
                                    Id = _id,
                                    IdTarea = _idtarea,
                                    ImagePath = path + Path.DirectorySeparatorChar + x.ImagePath
                                });
                            });
                            break;
                        }
                    }
 
                }

            }
            return PartialView("DetalleImagen", listData);

        }
        [HttpGet]
        public ActionResult GetDetalleMedioPago(string title, int codpag)
        {
            var listData = new List<TotalesModel>();
            if (Session["Tablero"] != null)
            {
                TableroModel tablero = (TableroModel)Session["Tablero"];
                var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == title);
                if (indicador != null)
                {
                    if (indicador.Totales != null)
                    {
                        listData = indicador.Totales.FirstOrDefault(x => x.IdValor == codpag).Child;
                    }
                }
            }

            listData[0].ColumnSucName = "Sucursal";

            if (title == "Valorizado de stock" && listData != null && listData.Count > 0)
                listData[0].ColumnSucName = "Depósito";

            return PartialView("DetallePorSucursal", listData);
            //Session["DetalleIndicador"] = listData;
            //return Json(listData, JsonRequestBehavior.AllowGet);

        }
        [HttpGet]
        public ActionResult GetDetalleDonut(string title, int idvalor)
        {

            var listData = new List<DetalleIndicadorModel>();
            //listData.Add(new DetalleIndicadorModel
            //{
            //    Items = new List<string> { "Numero", "Fecha", "Origen", "Destino", "Total" }
            //});
            if (Session["Tablero"] != null)
            {
                TableroModel tablero = (TableroModel)(Session["Tablero"]);
                var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == title);
                if (indicador != null)
                {
                    if (indicador.ListData != null)
                    {
                        int pkColumn = indicador.ListData[0].Items.FindIndex(x => x == "Sucursal");
                        int lastColumn = indicador.ListData.Count()-1;
                        for (var x = 0; x < indicador.ListData.Count(); x++)
                        {
                            var lstData = indicador.ListData[x];
                            if (x > 0 && x<lastColumn)
                            {
                                if (pkColumn >=0 && lstData.Items[pkColumn] != idvalor.ToString())
                                    continue;

                                listData.Add(new DetalleIndicadorModel
                                {
                                    Items = lstData.Items
                                });;
                            }
                            else
                            { listData.Add(lstData); }
                        }
                     }
                    listData[0].Tipo = indicador.Tipcom;

                }
            }

            return PartialView("Detalle", listData);
            //Session["DetalleIndicador"] = listData;
            //return Json(listData, JsonRequestBehavior.AllowGet);

        }
        [HttpGet]
        public ActionResult GetDetalleArticulos(string title)
        {
            var listData = new List<DetalleIndicadorModel>();
            listData.Add(new DetalleIndicadorModel
            {
                Items = new List<string> { "Sin Detalle" }
            });
            if (Session["Tablero"] != null)
            {
                TableroModel tablero = (TableroModel)(Session["Tablero"]);
                var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == title);
                if (indicador != null)
                {
                    if (indicador.ListArt != null)
                    {
                        listData = indicador.ListArt;
                    }
                    listData[0].Tipo = indicador.Tipcom;
                }
            }

            return PartialView("Detalle", listData);
            //Session["DetalleIndicador"] = listData;
            //return Json(listData, JsonRequestBehavior.AllowGet);

        }
        private List<DetalleIndicadorModel> GetListData(List<OrdenCompra> ordenes)
        {
            var listData = new List<DetalleIndicadorModel>();
            listData.Add(new DetalleIndicadorModel
            {
                Items = new List<string> { "Proveedor", "Numero", "Fecha", "Brand", "Total", "Sucursal" }
            });
            foreach (var orden in ordenes)
            {

                string fecha = "";

                if (orden.Fecha.HasValue && orden.Fecha.Value != DateTime.MinValue)
                    fecha = orden.Fecha.Value.ToString("dd/MM/yyyy") ;

                var total = AspNetUtils.ToStringDecimal(orden.Total, true, "es-AR", 2);

                listData.Add(new DetalleIndicadorModel
                {
                    Items = new List<string> { orden.NombreProveedor, orden.NumeroOrden.ToString()
                    , fecha, orden.NombreSucursal, total, orden.IdSucursal.ToString() }
                });

            }
            listData.Add(new DetalleIndicadorModel
            {
                Items = new List<string> { "left", "right", "right", "left", "right", "right" }
            });

            return listData;
        }
        private List<DetalleIndicadorModel> GetListData(List<DetalleOrdenCompra> articulos)
        {
            var listData = new List<DetalleIndicadorModel>();
            if (articulos != null && articulos.Count > 0)
            {
                listData.Add(new DetalleIndicadorModel
                {
                    Items = new List<string> { "Código", "Descripción", "Pedida", "Recibida" }
                });

                var artiOrder = articulos.OrderBy(x => x.NombreArticulo).ToList();
                foreach (var art in artiOrder)
                {
                    if (!listData.Exists(l => l.Items.Exists(i => i == art.CodigoArticulo)))
                    {
                        decimal cantidad = articulos.Where(x => x.CodigoArticulo == art.CodigoArticulo)
                            .Sum(c => c.Cantidad);
                        decimal cantidadrec = articulos.Where(x => x.CodigoArticulo == art.CodigoArticulo)
                                      .Sum(c => c.CantidadRecibida);


                        listData.Add(new DetalleIndicadorModel
                        {
                            Items = new List<string> { art.CodigoArticulo,  art.NombreArticulo
                            , cantidad.ToString(), cantidadrec.ToString()}
                        });
                    }
                }

                listData.Add(new DetalleIndicadorModel
                {
                    Items = new List<string> { "right", "left", "right", "right" }
                });

            }
            return listData;
        }
        private List<DetalleIndicadorModel> GetListData(List<DevolucionMercaderia> devoluciones)
        {
            var listData = new List<DetalleIndicadorModel>();
            listData.Add(new DetalleIndicadorModel
            {
                Items = new List<string> { "Proveedor", "Numero", "Recepción", "Deposito", "Total", "Sucursal" }
            });
            foreach (var devolucion in devoluciones)
            {
                var numero = devolucion.Tipo + " " + devolucion.Precom.ToString("0000") + "-" + devolucion.Numero.ToString("00000000");

                string fecha;

                if (devolucion.FechaDevolucion.HasValue && devolucion.FechaDevolucion.Value != DateTime.MinValue)
                    fecha = devolucion.FechaDevolucion.Value.ToString("dd/MM/yyyy");
                else
                    fecha = devolucion.Fecha.ToString("dd/MM/yyyy");

                var total = AspNetUtils.ToStringDecimal(devolucion.Total, true, "es-AR", 2);

                listData.Add(new DetalleIndicadorModel
                {
                    Items = new List<string> { devolucion.NombreProveedor, numero, fecha, devolucion.NombreDeposito, total, Convert.ToInt32(devolucion.CodigoDeposito / 100).ToString() }
                });

            }
            listData.Add(new DetalleIndicadorModel
            {
                Items = new List<string> { "left", "right", "right", "left", "right", "right" }
            });

            return listData;
        }
        private List<DetalleIndicadorModel> GetListData(List<RecepcionMercaderia> recepciones)
        {
            var listData = new List<DetalleIndicadorModel>();
            listData.Add(new DetalleIndicadorModel
            {
                Items = new List<string> { "Proveedor","Numero", "Recepción", "Deposito", "Origen", "Total", "Sucursal" }
            });
            foreach (var recepcion in recepciones)
            {
                var numero = recepcion.Tipo + " " + recepcion.Precom.ToString("0000") + "-" + recepcion.Numero.ToString("00000000");
                
                string fecha;

                if (recepcion.FechaRecepcion.HasValue && recepcion.FechaRecepcion.Value != DateTime.MinValue)
                    fecha = recepcion.FechaRecepcion.Value.ToString("dd/MM/yyyy") + " " + recepcion.HoraEntrega;
                else
                    fecha = recepcion.Fecha.ToString("dd/MM/yyyy") + " " + recepcion.HoraEntrega;

                var total = AspNetUtils.ToStringDecimal(recepcion.Total, true, "es-AR", 2);

                listData.Add(new DetalleIndicadorModel
                {
                    Items = new List<string> { recepcion.NombreProveedor, numero ,fecha, recepcion.NombreDeposito
                    , recepcion.OrigenRecepcion, total, Convert.ToInt32(recepcion.CodigoDeposito/100).ToString()}
                });

            }
            listData.Add(new DetalleIndicadorModel
            {
                Items = new List<string> { "left", "right", "right", "left", "left", "right", "right" }
            });

            return listData;
        }
        private List<DetalleIndicadorModel> GetListData(List<RemitoInterno> remitos)
        {
            var listData = new List<DetalleIndicadorModel>();
            listData.Add(new DetalleIndicadorModel
            {
                Items = new List<string> { "Numero", "Fecha", "Origen", "Destino", "Total", "Sucursal" }
            });

            foreach (var remito in remitos)
            {
                var numero = remito.Tipo + " " + remito.Precom.ToString("0000") + "-" + remito.Numero.ToString("00000000");
                var fecha = remito.Fecha.ToString("dd/MM/yyyy");
                var total = AspNetUtils.ToStringDecimal(remito.Total, true, "es-AR", 2);

                listData.Add(new DetalleIndicadorModel
                {
                    Items = new List<string> { numero,fecha, remito.NombreDepositoOrigen
                    ,remito.NombreDepositoDestino, total, Convert.ToInt32(remito.DepositoOrigen/100).ToString()}
                });

            }
            listData.Add(new DetalleIndicadorModel
            {
                Items = new List<string> { "right", "right", "left", "left", "right", "right" }
            });

            return listData;
        }
        private List<DetalleIndicadorModel> GetListData(List<DetalleRemitoInterno> articulos)
        {
            var listData = new List<DetalleIndicadorModel>();
            if (articulos != null && articulos.Count>0)
            {
                listData.Add(new DetalleIndicadorModel
                {
                    Items = new List<string> { "Código", "Descripción", "Cantidad" }
                });

                var artiOrder = articulos.OrderBy(x => x.NombreArticulo).ToList();
                foreach (var art in artiOrder)
                {
                    if (!listData.Exists(l => l.Items.Exists(i => i == art.CodigoArticulo)))
                    {
                        decimal cantidad = articulos.Where(x => x.CodigoArticulo == art.CodigoArticulo)
                            .Sum(c => c.Cantidad);

                        if(cantidad == 0)
                        {
                            cantidad = articulos.Where(x => x.CodigoArticulo == art.CodigoArticulo)
                                .Sum(c => c.Unidades);
                        }

                        listData.Add(new DetalleIndicadorModel
                        {
                            Items = new List<string> { art.CodigoArticulo, art.NombreArticulo
                            , cantidad.ToString()}
                        });
                    }
                }

                listData.Add(new DetalleIndicadorModel
                {
                    Items = new List<string> { "right", "left", "right" }
                });

            }
            return listData;
        }
        private List<DetalleIndicadorModel> GetListData(List<DetalleRecepcionMercaderia> articulos)
        {
            var listData = new List<DetalleIndicadorModel>();
            if (articulos != null && articulos.Count > 0)
            {
                listData.Add(new DetalleIndicadorModel
                {
                    Items = new List<string> { "Código", "Barra", "Descripción", "Cantidad" }
                });

                var artiOrder = articulos.OrderBy(x => x.NombreArticulo).ToList();
                foreach (var art in artiOrder)
                {
                    if (!listData.Exists(l => l.Items.Exists(i => i == art.CodigoArticulo)))
                    {
                        decimal cantidad = articulos.Where(x => x.CodigoArticulo == art.CodigoArticulo)
                            .Sum(c => c.Cantidad);

                        if (cantidad == 0)
                        {
                            cantidad = articulos.Where(x => x.CodigoArticulo == art.CodigoArticulo)
                                .Sum(c => c.Unidades);
                        }

                        listData.Add(new DetalleIndicadorModel
                        {
                            Items = new List<string> { art.CodigoArticulo, art.CodigoBarra, art.NombreArticulo
                            , cantidad.ToString()}
                        });
                    }
                }

                listData.Add(new DetalleIndicadorModel
                {
                    Items = new List<string> { "right", "right", "left", "right" }
                });

            }
            return listData;
        }
        private List<DetalleIndicadorModel> GetListData(List<DetalleDevolucionMercaderia> articulos)
        {
            var listData = new List<DetalleIndicadorModel>();
            if (articulos != null && articulos.Count > 0)
            {
                listData.Add(new DetalleIndicadorModel
                {
                    Items = new List<string> { "Código", "Barra", "Descripción", "Cantidad" }
                });

                var artiOrder = articulos.OrderBy(x => x.NombreArticulo).ToList();
                foreach (var art in artiOrder)
                {
                    if (!listData.Exists(l => l.Items.Exists(i => i == art.CodigoArticulo)))
                    {
                        decimal cantidad = articulos.Where(x => x.CodigoArticulo == art.CodigoArticulo)
                            .Sum(c => c.Cantidad);

                        if (cantidad == 0)
                        {
                            cantidad = articulos.Where(x => x.CodigoArticulo == art.CodigoArticulo)
                                .Sum(c => c.Unidades);
                        }

                        listData.Add(new DetalleIndicadorModel
                        {
                            Items = new List<string> { art.CodigoArticulo, art.CodigoBarra, art.NombreArticulo
                            , cantidad.ToString()}
                        });
                    }
                }

                listData.Add(new DetalleIndicadorModel
                {
                    Items = new List<string> { "right", "right", "left", "right" }
                });

            }
            return listData;
        }
        private List<DetalleIndicadorModel> GetListData(List<EtiquetaModel> etiquetas)
        {
            var listData = new List<DetalleIndicadorModel>();
            listData.Add(new DetalleIndicadorModel
            {
                Items = new List<string> { "Fecha", "Código", "Barra", "Descripción", "Usuario" }
            });

            var artiOrder = etiquetas.OrderBy(x => x.DescripcionArticulo).ToList();
            foreach (var etiqueta in artiOrder)
            {
                var usuario = _userBC.GetPorId(etiqueta.IdUsuario).Nombre;
                var fecha = etiqueta.Fecha.ToString("dd/MM/yyyy");

                listData.Add(new DetalleIndicadorModel
                {
                    Items = new List<string> { fecha, etiqueta.CodigoArticulo.Trim()
                    ,etiqueta.CodigoBarra.Trim(),!String.IsNullOrEmpty(etiqueta.DescripcionArticulo)?etiqueta.DescripcionArticulo.Trim():"", usuario}
                });

            }
            listData.Add(new DetalleIndicadorModel
            {
                Items = new List<string> { "right", "right", "right", "left", "left" }
            });
            listData[0].Tipo = "EG";
            return listData;
        }
        private List<DetalleIndicadorModel> GetListData(List<Inventario> inventarios)
        {
            var listData = new List<DetalleIndicadorModel>();
            listData.Add(new DetalleIndicadorModel
            {
                Items = new List<string> { "Depósito", "Fecha", "Código", "Descripción", "Stock" }
            });

            var artiOrder = inventarios.OrderBy(x => x.NombreArticulo).ToList();
            foreach (var inventario in artiOrder)
            {
                var fecha = inventario.Fecha.ToString("dd/MM/yyyy");


                listData.Add(new DetalleIndicadorModel
                {
                    Items = new List<string> { inventario.NombreDeposito, fecha, inventario.CodigoArticulo.Trim()
                    ,!String.IsNullOrEmpty(inventario.NombreArticulo)?inventario.NombreArticulo.Trim():"", inventario.StockActual.ToString("0.00")}
                });

            }
            listData.Add(new DetalleIndicadorModel
            {
                Items = new List<string> { "left", "right", "left", "left", "right" }
            });

            return listData;
        }
        private List<DetalleIndicadorModel> GetListData(List<Ajuste> ajustes)
        {
            var listData = new List<DetalleIndicadorModel>();
            listData.Add(new DetalleIndicadorModel
            {
                Items = new List<string> { "Depósito", "Fecha", "Código", "Descripción", "Tipo", "Cant.Ajustada", "Valor" }
            });

            var artiOrder = ajustes.OrderByDescending(x => x.Fecha).ToList();
            foreach (var ajuste in artiOrder)
            {
                var fecha = ajuste.Fecha.ToString("dd/MM/yyyy");


                listData.Add(new DetalleIndicadorModel
                {
                    Items = new List<string> { ajuste.NombreDeposito, fecha, ajuste.CodigoArticulo.Trim()
                    ,!String.IsNullOrEmpty(ajuste.NombreArticulo)?ajuste.NombreArticulo.Trim():"", ajuste.NombreTipo, ajuste.StockActual.ToString("0.00"), ajuste.Valor.ToString("0.00")}
                });

            }
            listData.Add(new DetalleIndicadorModel
            {
                Items = new List<string> { "left", "right", "left", "left", "left", "right", "right" }
            });

            return listData;
        }
        private List<DetalleIndicadorModel> GetListArtData(List<Inventario> inventarios)
        {
            var listData = new List<DetalleIndicadorModel>();
            listData.Add(new DetalleIndicadorModel
            {
                Items = new List<string> { "Código", "Descripción", "Stock" }
            });

            var artiOrder = inventarios.OrderBy(x => x.NombreArticulo).ToList();
            foreach (var inventario in artiOrder)
            {
                var fecha = inventario.Fecha.ToString("dd/MM/yyyy");


                listData.Add(new DetalleIndicadorModel
                {
                    Items = new List<string> { inventario.CodigoArticulo.Trim()
                    ,!String.IsNullOrEmpty(inventario.NombreArticulo)?inventario.NombreArticulo.Trim():"", inventario.StockActual.ToString("0.00")}
                });

            }
            listData.Add(new DetalleIndicadorModel
            {
                Items = new List<string> { "left", "left", "right" }
            });

            return listData;
        }
        private List<DetalleIndicadorModel> GetListArtData(List<Ajuste> ajustes)
        {
            var listData = new List<DetalleIndicadorModel>();
            listData.Add(new DetalleIndicadorModel
            {
                Items = new List<string> { "Código", "Descripción", "Stock" }
            });

            var artiOrder = ajustes.OrderBy(x => x.NombreArticulo).ToList();
            foreach (var ajuste in artiOrder)
            {
                var fecha = ajuste.Fecha.ToString("dd/MM/yyyy");


                listData.Add(new DetalleIndicadorModel
                {
                    Items = new List<string> { ajuste.CodigoArticulo.Trim()
                    ,!String.IsNullOrEmpty(ajuste.NombreArticulo)?ajuste.NombreArticulo.Trim():"", ajuste.StockActual.ToString("0.00")}
                });

            }
            listData.Add(new DetalleIndicadorModel
            {
                Items = new List<string> { "left", "left", "right" }
            });

            return listData;
        }
        private object[] GetCharAreaData(List<TotalesModel> totales, ComparativoModel filtroComparativo, int count)
        {
            var periodo1 = "PERIODO " + filtroComparativo.Fecha1Desde.Value.ToString("dd/MM/yyyy")
                + " al " + filtroComparativo.Fecha1Hasta.Value.ToString("dd/MM/yyyy");
            var periodo2 = "PERIODO " + filtroComparativo.Fecha2Desde.Value.ToString("dd/MM/yyyy")
                + " al " + filtroComparativo.Fecha2Hasta.Value.ToString("dd/MM/yyyy");

            var chartData = new object[totales.Count + 1];
            chartData[0] = new object[] { "DIA", periodo1, periodo2, "FECHA 1", "FECHA 2" };
            int j = 0;
            foreach (var i in totales)
            {
                j++;
                chartData[j] = new object[] { i.ColumnSucName.ToString().Trim(), i.Valor, i.TotalGral , i.NombreAbreviadoValor, i.Participacionstr };
            }
            if (totales.Count == 0)
            {
                chartData[0] = new object[] { "NO EXISTEN RESULTADOS", 0.00, 0.00 , "", "" };
            }

            return chartData;
        }
        private static object[] GetCharData(List<TotalesModel> totales, int count = 0)
        {
            var chartData = new object[totales.Count + 1];
            chartData[0] = new object[] { "Sucursal", "Valor", "Desglose", "Cantidad", "PrimaryKey" };
            int j = 0;
            foreach (var i in totales)
            {
                j++;
                var desglose = "";
                //desglose = i.NombreValor.Trim() + ": $ " + i.Valorstr;
                //if (i.Count > 0)
                //    desglose = Environment.NewLine + "Cant. " + i.Count.ToString() + " $ " + i.Valorstr;
                //else
                    desglose = Environment.NewLine + " $ " + i.Valorstr;

                chartData[j] = new object[] { i.NombreValor.ToString().Trim(), i.Valor, desglose, i.Count > 0 ? i.Count : count, i.IdValor };
            }
            if (totales.Count == 0)
            {
                chartData[0] = new object[] { "NO EXISTEN RESULTADOS", 0.00, "", 0, "0" };
            }

            return chartData;
        }
        private IEnumerable<NumericValueSelectListItem> GetSucursalesCombo(int idEmpresa, bool isBackdoor)
        {
            List<NumericValueSelectListItem> sucursales;
            using (var client = new HttpClient())
            {
                //La uri debe venir del config
                client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));

                var responseTask = client.GetAsync("sucursales/" + idEmpresa + "/siga/" + (isBackdoor?0: (int)Enums.EstadoEntidad.Aceptado));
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
        private IEnumerable<NumericValueSelectListItem> GetDepositosCombo(int codsuc, string urlApi)
        {
            List<NumericValueSelectListItem> depositos = new List<NumericValueSelectListItem>();
            using (var client = new HttpClient())
            {
                //La uri debe venir del config
                //client.BaseAddress = new Uri(urlApi);
                var URL = urlApi + "GetAllDepositos/-/-/" + codsuc;
                var responseTask = client.GetAsync(URL);
                responseTask.Wait();

                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsStringAsync();
                    readTask.Wait();
                    var responseJson = readTask.Result;
                    var lstDepositos = UtilUI.Deserialize<List<DepositoModel>>(responseJson, true);

                    //var readTask = result.Content.ReadAsAsync<List<DepositoModel>>();
                    //readTask.Wait();
                    //var lstDepositos = readTask.Result;

                    depositos = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Deposito",
                        Value = 0
                    }
                    };

                    lstDepositos.ForEach(x =>
                    {
                        depositos.Add(new NumericValueSelectListItem
                        {
                            Text = x.NombreDeposito,
                            Value = Convert.ToInt32(x.CodigoDeposito)
                        }); ;
                    });
                }
                else //web api sent error response 
                {
                    //Podría darse mayor detalle del error..

                    depositos = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Deposito",
                        Value = 0
                    }
                };

                    ModelState.AddModelError(string.Empty, "Error obteniendo Departamentos. Contáctese con el administrador.");
                }
            }

            return depositos;
        }
        private IEnumerable<NumericValueSelectListItem> GetVendedoresCombo(UsuarioModel user)
        {
            List<NumericValueSelectListItem> vendedores = new List<NumericValueSelectListItem>();
            vendedores = (List<NumericValueSelectListItem>)Session["Vendedores"];

            if (vendedores == null)
            {
                var URL = user.UrlApi + "GetAllVendedores";
                if (WithoutApi)
                {
                    URL = AspNetUtils.GetSetting("URIWEBAPI") + "vendedores/-/" + user.IdEmpresa;
                }
                try
                {
                    var lstVendedores = UtilUI.GetCollections<VendedorModel>(URL, "", "");
                    vendedores = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Vendedor",
                        Value = 0
                    }
                };

                    lstVendedores.ForEach(x =>
                    {
                        vendedores.Add(new NumericValueSelectListItem
                        {
                            Text = x.NombreVendedor,
                            Value = Convert.ToInt32(x.CodigoVendedor)
                        }); ;
                    });

                    if (lstVendedores.Count == 0)
                    {
                        ModelState.AddModelError(string.Empty, "Error obteniendo Vendedores. Contáctese con el administrador.");
                    }

                }
                catch (SocketException se)
                {
                    vendedores = ExceptionHelper(se.Message, "Vendedores", "Seleccione Vendedor");
                }
                catch (WebException ex)
                {
                    vendedores = ExceptionHelper(ex.Message, "Vendedores", "Seleccione Vendedor");
                }
                catch (Exception ge)
                {
                    vendedores = ExceptionHelper(ge.Message, "Vendedores", "Seleccione Vendedor");
                }
            }
            return vendedores;
        }
        private IEnumerable<NumericValueSelectListItem> GetDepartamentosCombo(UsuarioModel user)
        {
            List<NumericValueSelectListItem> departamentos = new List<NumericValueSelectListItem>();
            departamentos = (List<NumericValueSelectListItem>)Session["Departamentos"];
            if (departamentos == null)
            {
                var URL = user.UrlApi + "GetAllDepartamentos";
                if (WithoutApi)
                {
                    URL = AspNetUtils.GetSetting("URIWEBAPI") + "departamentos/-/" + user.IdEmpresa;
                }
                try
                {
                    var lstDepartamento = UtilUI.GetCollections<DepartamentoModel>(URL, "", "");
                    departamentos = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Departamento",
                        Value = 0
                    }
                };

                    lstDepartamento.ForEach(x =>
                    {
                        departamentos.Add(new NumericValueSelectListItem
                        {
                            Text = x.NombreDepartamento,
                            Value = Convert.ToInt32(x.CodigoDepartamento)
                        }); ;
                    });

                    if (lstDepartamento.Count == 0)
                    {
                        ModelState.AddModelError(string.Empty, "Error obteniendo Departamentos. Contáctese con el administrador.");
                    }

                }
                catch (SocketException se)
                {
                    departamentos = ExceptionHelper(se.Message, "Departamentos", "Seleccione Departamento");
                }
                catch (WebException ex)
                {
                    departamentos = ExceptionHelper(ex.Message, "Departamentos", "Seleccione Departamento");
                }
                catch (Exception ge)
                {
                    departamentos = ExceptionHelper(ge.Message, "Departamentos", "Seleccione Departamento");
                } 
            }
            return departamentos;
        }
        private IEnumerable<NumericValueSelectListItem> GetZonasCombo(string urlApi)
        {
            List<NumericValueSelectListItem> zonas = new List<NumericValueSelectListItem>();
            try
            {

                zonas = (List<NumericValueSelectListItem>)Session["Zonas"];

                if (zonas == null)
                {
                    var URL = urlApi + "GetAllZonas";
                    if (WithoutApi)
                    {
                        URL = urlApi + "zonas/-/0/" + IdEmpresa;
                    }

                    var lstZonas = UtilUI.GetCollections<Zona>(URL, "", "");
                    zonas = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Zona",
                        Value = 0
                    }
                    };

                    lstZonas.ForEach(x =>
                    {
                        zonas.Add(new NumericValueSelectListItem
                        {
                            Text = x.NombreZona,
                            Value = Convert.ToInt32(x.CodigoZona)
                        }); ;
                    });

                    if (lstZonas.Count == 0)
                    {
                        ModelState.AddModelError(string.Empty, "Error obteniendo Zonas. Contáctese con el administrador.");
                    }
                }
            }
            catch (SocketException se)
            {
                zonas = ExceptionHelper(se.Message, "Zonas","Seleccione Zona");
            }
            catch (WebException ex)
            {
                zonas = ExceptionHelper(ex.Message, "Zonas", "Seleccione Zona");
            }
            catch (Exception ge)
            {
                zonas = ExceptionHelper(ge.Message, "Zonas", "Seleccione Zona");
            }
            
            return zonas;
        }
        private List<NumericValueSelectListItem> ExceptionHelper(string message, string entityName, string emptyText = "")
        {
            List<NumericValueSelectListItem> lst = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = (!string.IsNullOrEmpty(emptyText) ? emptyText : "Seleccione "+entityName),
                        Value = 0
                     }
                    };
            ModelState.AddModelError(string.Empty, "Error obteniendo " + entityName + "." + Environment.NewLine + message + Environment.NewLine + " Contáctese con el administrador.");
            return lst;
        }
    }
}