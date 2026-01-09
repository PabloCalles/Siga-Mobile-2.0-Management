using Newtonsoft.Json;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using PagedList;
using Softhouse.SigaMobile.BusinessComponent;
using Softhouse.SigaMobile.Entities;
using Softhouse.SigaMobile.Management.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Security.Policy;
using System.Text;
using System.Web;
using System.Web.Mvc;
//using System.Windows.Shapes;
using Utils;
using static QRCoder.PayloadGenerator;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Asn1.X509;
using Softhouse.SigaMobile.DataAccessComponents;
using System.Windows.Media;

namespace Softhouse.SigaMobile.Management.Controllers
{
    [SessionTimeout]
    public class DashboardDirectSaleController : Controller
    {
        UsuarioBC _userBC = new UsuarioBC();
        InputBC _inputBC = new InputBC();
        OutputBC outputBC = new OutputBC();
        public decimal TotalVentas { get; set; }
        public List<IndicadorVentaResponse> VentasSucursal { get; set; }
        public bool WithoutApi { get; set; }
        public int IdEmpresa { get; set; }
        public decimal CantidaVendida { get; set; }
        public List<IndicadorVentaResponse> CantidadesVendidas { get; set; }
        public List<IndicadorVentaResponse> CantidadesVendidasAnioAnterior { get; set; }
        public List<IndicadorVentaResponse> CantidadesVendidasMesAnterior { get; set; }

        // GET: Usuarios
        public ActionResult Index(TableroModel tablero)
        {
            var indicadores = new List<IndicadorModel>();
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(Environment.NewLine + "FECHA :" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + Environment.NewLine);
            sb.AppendLine("INICIO; " + DateTime.Now.ToString("HH:mm:ss"));
            var user = new UsuarioModel();
            var empresa = (EmpresaModel)Session["_Empresa_"];
            if (Session["_user"] != null)
            {
                user = (UsuarioModel)Session["_user"];
                string baseUrl = user.UrlApi;
                WithoutApi = user.WithoutApi;
                if (WithoutApi) { baseUrl = AspNetUtils.GetSetting("URIWEBAPI"); }

               
                IdEmpresa = empresa.Id;
                ViewBag.Sucursales = (IEnumerable<NumericValueSelectListItem>)Session["sucur"];
                if (ViewBag.Sucursales == null)
                {
                    ViewBag.Sucursales = GetSucursalesCombo(user.IdEmpresa, user.IsBackdoor || user.IsSuperUser);
                    Session["sucur"] = ViewBag.Sucursales;
                    sb.AppendLine("GetSucursalesCombo; " + DateTime.Now.ToString("HH:mm:ss"));
                }

                ViewBag.Clientes = (IEnumerable<NumericValueSelectListItem>)Session["Clientes"];
                if (ViewBag.Clientes == null)
                {
                    ViewBag.Clientes = GetClientesCombo(baseUrl);
                    Session["Clientes"] = ViewBag.Clientes;
                    sb.AppendLine("GetClientesCombo; " + DateTime.Now.ToString("HH:mm:ss"));
                }

                ViewBag.VendedoresDS = GetVendedoresCombo(baseUrl);
                Session["Vendedores"] = ViewBag.VendedoresDS;
                sb.AppendLine("GetVendedoresCombo; " + DateTime.Now.ToString("HH:mm:ss"));

                ViewBag.ZonasDS = GetZonasCombo(baseUrl);
                Session["Zonas"] = ViewBag.ZonasDS;
                sb.AppendLine("GetZonasCombo; " + DateTime.Now.ToString("HH:mm:ss"));

                ViewBag.Departamentos = GetDepartamentosCombo(user);
                Session["Departamentos"] = ViewBag.Departamentos;
                sb.AppendLine("GetDepartamentosCombo; " + DateTime.Now.ToString("HH:mm:ss"));


                if (tablero.FiltroPreventa == null)
                {

                    tablero.FiltroPreventa = new FilterPreventModel();
                }

                 if (!tablero.FiltroPreventa.FechaDesde.HasValue || tablero.FiltroPreventa.FechaDesde == DateTime.MinValue)
                    tablero.FiltroPreventa.FechaDesde = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);

                if (!tablero.FiltroPreventa.FechaHasta.HasValue || tablero.FiltroPreventa.FechaHasta == DateTime.MinValue)
                    tablero.FiltroPreventa.FechaHasta = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 23, 59, 59);


                tablero.Indicadores = new List<IndicadorModel>();
                if (ViewBag.Sucursales != null && ((IEnumerable<NumericValueSelectListItem>)ViewBag.Sucursales).ToList().Count > 0)
                {
                    baseUrl = AspNetUtils.GetSetting("URIWEBAPI");
                    var tipcom = "";
                    tablero.IdEmpresa = user.IdEmpresa;
                    try
                    {
                        GetVentasComparativo(tablero, baseUrl);
                        sb.AppendLine("GetVentasComprativo; " + DateTime.Now.ToString("HH:mm:ss"));
                        if (Security.TienePermiso(Security.Permisos.PedidosPorVendedor, user))
                        {
                            GetPedidosPorVendedor(tablero, baseUrl);
                            sb.AppendLine("GetPedidosPorVendedor; " + DateTime.Now.ToString("HH:mm:ss"));
                        }
                        if (Security.TienePermiso(Security.Permisos.RecibosPorVendedor, user))
                        {
                            GetRecibosPorVendedor(tablero, baseUrl);
                            sb.AppendLine("GetRecibosPorVendedor; " + DateTime.Now.ToString("HH:mm:ss"));
                        }
                        if (Security.TienePermiso(Security.Permisos.ValorizadoPedidosPorVendedor, user))
                        {
                            GetValorizadoPedidosPorVendedor(tablero, baseUrl);
                            sb.AppendLine("GetValorizadoPedidosPorVendedor; " + DateTime.Now.ToString("HH:mm:ss"));
                        }
                        if (Security.TienePermiso(Security.Permisos.ValorizadoRecibosPorVendedor, user))
                        {
                            GetValorizadoRecibosPorVendedor(tablero, baseUrl);
                            sb.AppendLine("GetValorizadoRecibosPorVendedor; " + DateTime.Now.ToString("HH:mm:ss"));
                        }
                        if (Security.TienePermiso(Security.Permisos.RecibosPorMedioPago, user))
                        {
                            GetRecibosPorMedioPago(tablero, baseUrl);
                            sb.AppendLine("GetRecibosPorMedioPago; " + DateTime.Now.ToString("HH:mm:ss"));
                        }

                        GetMasVendidosDirectSale(tablero, baseUrl);
                        sb.AppendLine("GetMasVendidosPreventa; " + DateTime.Now.ToString("HH:mm:ss"));

                        GetObjetivos(tablero, baseUrl);
                        sb.AppendLine("GetObjetivos por cantidad;" + DateTime.Now.ToString("HH:mm:ss"));

                        GetObjetivos(tablero, baseUrl, "1");
                        sb.AppendLine("GetObjetivos por importe;" + DateTime.Now.ToString("HH:mm:ss"));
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
            }
            else
            {
                return RedirectToAction("Index", "Logueo");

                //ModelState.AddModelError(string.Empty, "Error obteniendo Remitos Internos. Contáctese con el administrador.");

            }

            var sortedIndicadores = tablero.Indicadores;
            sortedIndicadores = sortedIndicadores.OrderBy(x => x.Order).ToList();
            tablero.Indicadores = sortedIndicadores;

            Session["Tablero"] = tablero;
            sb.AppendLine("FINAL; " + DateTime.Now.ToString("HH:mm:ss"));
            WriteLog(sb, empresa.Nombre);
            return View(tablero);


        }

        private void GetVentasComparativo(TableroModel tablero, string baseUrl)
        {
            var requestTipo = "COMXCAN";
            var ventas = new List<IndicadorVentaResponse>();
            string requestUrl = "ventasComparativo";

            if (!string.IsNullOrEmpty(baseUrl))
            {
                if (CheckFilterComparativo(tablero))
                {
                    TableroModel request = GetRequestVentas(tablero);
                    requestUrl += "/" + (request.IdEmpresa > 0 ? request.IdEmpresa : 0);
                    requestUrl += "/" + (request.IdSucursal > 0 ? request.IdSucursal : 0);
                    requestUrl += "/" + (request.IdDeposito > 0 ? request.IdDeposito : 0);

                    requestUrl += "/" + request.FiltroComparativo.Fecha1Desde.Value.ToString("yyyyMMdd");
                    requestUrl += "/" + request.FiltroComparativo.Fecha1Hasta.Value.ToString("yyyyMMdd");
                    requestUrl += "/" + request.FiltroComparativo.Fecha2Desde.Value.ToString("yyyyMMdd");
                    requestUrl += "/" + request.FiltroComparativo.Fecha2Hasta.Value.ToString("yyyyMMdd");
                    requestUrl += "/" + (!string.IsNullOrEmpty(request.FiltroComparativo.CodigoArticulo) ? request.FiltroComparativo.CodigoArticulo : "-");
                    requestUrl += "/" + (request.FiltroComparativo.IdVendedor > 0 ? request.FiltroComparativo.IdVendedor : 0);
                    requestUrl += "/" + (request.FiltroComparativo.IdDepartamento > 0 ? request.FiltroComparativo.IdDepartamento : 0);

                    ventas = UtilUI.GetAsyncApi<IndicadorVentaResponse>(baseUrl + requestUrl);
                }

            }
            if (ventas?.Count > 0)
            {
                tablero.Indicadores.Add(new IndicadorModel
                {
                    Tipcom = requestTipo,
                    Title = "Comparativo de Ventas x Cantidad",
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

                    //        totales = new List<TotalesModel> {
                    //    new TotalesModel
                    //    {
                    //        IdValor = 01,
                    //        ColumnSucName = "DIA 1",
                    //        Valor = 400,
                    //        Valorstr = AspNetUtils.ToStringDecimal(400, true, "es-AR", 2),
                    //        NombreValor = "VENTA 1",
                    //        NombreAbreviadoValor = "20/04/2022",
                    //        Participacionstr = "27/04/2022",
                    //        TotalGral = 1000,
                    //        TotalGralStr = AspNetUtils.ToStringDecimal(1000, true, "es-AR", 2),
                    //        NombreTotalGral = "VENTA 2"
                    //    },
                    //   new TotalesModel {
                    //    IdValor = 02,
                    //        ColumnSucName = "DIA 2",
                    //        Valor = 1460,
                    //        Valorstr = AspNetUtils.ToStringDecimal(1460, true, "es-AR", 2),
                    //        NombreValor = "VENTA 1",
                    //        TotalGral = 6170,
                    //        TotalGralStr = AspNetUtils.ToStringDecimal(6170, true, "es-AR", 2),
                    //        NombreTotalGral = "VENTA 2",
                    //        NombreAbreviadoValor = "21/04/2022",
                    //        Participacionstr = "28/04/2022"
                    //    },
                    //   new TotalesModel {
                    //    IdValor = 03,
                    //        ColumnSucName = "DIA 3",
                    //        Valor = 8020,
                    //        Valorstr = AspNetUtils.ToStringDecimal(8020, true, "es-AR", 2),
                    //        NombreValor = "VENTA 1",
                    //        TotalGral = 1660,
                    //        TotalGralStr = AspNetUtils.ToStringDecimal(1660, true, "es-AR", 2),
                    //        NombreTotalGral = "VENTA 2",
                    //        NombreAbreviadoValor = "22/04/2022",
                    //        Participacionstr = "29/04/2022"
                    //    },
                    //   new TotalesModel {
                    //    IdValor = 04,
                    //        ColumnSucName = "DIA 4",
                    //        Valor = 5400,
                    //        Valorstr = AspNetUtils.ToStringDecimal(5400, true, "es-AR", 2),
                    //        NombreValor = "VENTA 1",
                    //        TotalGral = 10300,
                    //        TotalGralStr = AspNetUtils.ToStringDecimal(10300, true, "es-AR", 2),
                    //        NombreTotalGral = "VENTA 2",
                    //        NombreAbreviadoValor = "23/04/2022",
                    //        Participacionstr = "30/04/2022"
                    //    },
                    //   new TotalesModel {
                    //    IdValor = 05,
                    //        ColumnSucName = "DIA 5",
                    //        Valor = 7340,
                    //        Valorstr = AspNetUtils.ToStringDecimal(7340, true, "es-AR", 2),
                    //        NombreValor = "VENTA 1",
                    //        TotalGral = 20350,
                    //        TotalGralStr = AspNetUtils.ToStringDecimal(20350, true, "es-AR", 2),
                    //        NombreTotalGral = "VENTA 2",
                    //        NombreAbreviadoValor = "24/04/2022",
                    //        Participacionstr = "01/05/2022"
                    //    },
                    //   new TotalesModel {
                    //    IdValor = 06,
                    //        ColumnSucName = "DIA 6",
                    //        Valor = 9090,
                    //        Valorstr = AspNetUtils.ToStringDecimal(9090, true, "es-AR", 2),
                    //        NombreValor = "VENTA 1",
                    //        TotalGral = 34780,
                    //        TotalGralStr = AspNetUtils.ToStringDecimal(34780, true, "es-AR", 2),
                    //        NombreTotalGral = "VENTA 2",
                    //        NombreAbreviadoValor = "25/04/2022",
                    //        Participacionstr = "02/05/2022"
                    //    },
                    //   new TotalesModel {
                    //    IdValor = 07,
                    //        ColumnSucName = "DIA 7",
                    //        Valor = 6060,
                    //        Valorstr = AspNetUtils.ToStringDecimal(6060, true, "es-AR", 2),
                    //        NombreValor = "VENTA 1",
                    //        TotalGral = 14780,
                    //        TotalGralStr = AspNetUtils.ToStringDecimal(14780, true, "es-AR", 2),
                    //        NombreTotalGral = "VENTA 2",
                    //        NombreAbreviadoValor = "26/04/2022",
                    //        Participacionstr = "03/05/2022"
                    //    }
                    //};

                    IndicadorModel indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == "Comparativo de Ventas x Cantidad");
                    if (indicador != null)
                    {
                        indicador.CharData = GetCharAreaData(totales, tablero.FiltroComparativo, indicador.Count);
                        indicador.Totales = totales;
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

        private void GetObjetivos(TableroModel tablero, string baseUrl, string tipo ="2")
        {
            var ventas = new List<IndicadorVentaResponse>();
            List<ObjetivoxSucursalModel> objetivos = null;
            var URL = baseUrl;
            if (!string.IsNullOrEmpty(baseUrl))
            {
                baseUrl += "objetivos/search/-/-";
                baseUrl += "/" + (tablero.IdEmpresa > 0 ? tablero.IdEmpresa : 0);
                baseUrl += "/" + (tablero.IdSucursal > 0 ? tablero.IdSucursal : 0);
                baseUrl += "/" + (tablero.FiltroPreventa.IdZona > 0 ? tablero.FiltroPreventa.IdZona : 0);
                baseUrl += "/" + (tablero.FiltroPreventa.IdVendedor > 0 ? tablero.FiltroPreventa.IdVendedor : 0);
                baseUrl += "/" + (tablero.FiltroPreventa.IdDepartamento > 0 ? tablero.FiltroPreventa.IdDepartamento : 0);
                baseUrl += "/" + tipo;// tipo x cantidad

                if (tablero.FiltroPreventa.FechaDesde.HasValue)
                {
                    baseUrl += "/" + tablero.FiltroPreventa.FechaDesde.Value.Month;
                    baseUrl += "/" + tablero.FiltroPreventa.FechaDesde.Value.Year;
                }
                else
                {
                    baseUrl += "/-/-";
                }


                objetivos = UtilUI.GetAsyncApi<ObjetivoxSucursalModel>(baseUrl).Where(x=> x.IdZona>0).ToList();
                var vendedores = GetVendedoresCombo(baseUrl);
                var zonas = GetZonasCombo(baseUrl);
                //var departamentos = GetDepartamentosCombo(baseUrl);
                objetivos.ForEach(x => {
                    if (x.IdVendedor > 0) { x.NombreVendedor = vendedores.FirstOrDefault(z => z.Value == x.IdVendedor).Text; }
                    if (x.IdZona > 0) { x.NombreZona = zonas.FirstOrDefault(z => z.Value == x.IdZona).Text; }
                    //if (x.IdDepartamento > 0) { x.NombreDepartamento = departamentos.FirstOrDefault(z => z.Value == x.IdDepartamento).Text; }
                });



                IEnumerable<IGrouping<int, ObjetivoxSucursalModel>> listxzon;
                listxzon = objetivos.GroupBy(x => x.Id);


                listxzon.ToList().ForEach(x =>
                {
                    ventas.Add(new IndicadorVentaResponse
                    {
                        Codigo = x.Key,
                        Nombre = x.ElementAt(0).NombreZona,
                        Codigo2 = x.ElementAt(0).IdZona,
                        Total = (double)x.Sum(s=> AspNetUtils.StringToDecimal(s.Valor)),
                    });
                });

                ventas = ventas.OrderByDescending(x => x.Total).ToList();

            }

            CantidadesVendidas = GetCantidadesVendidas(tablero, URL, tipo);
            CantidadesVendidasMesAnterior = GetCantidadesVendidas(tablero, URL, tipo, true, false) ;
            CantidadesVendidasAnioAnterior = GetCantidadesVendidas(tablero, URL, tipo, false, true);


            if (ventas != null && ventas.Count > 0 && CantidadesVendidas != null)
            {

                var value = ventas.Sum(x => x.Total);
                var valueStr = AspNetUtils.ToStringDecimal((decimal)value, true, "es-AR", 2);
                tablero.Indicadores.Add(new IndicadorModel
                {
                    Tipcom = (tipo=="2"?"OPZ":"OXZ"),
                    Title = "Objetivos por zona" + (tipo == "2" ? " - Cantidades" : " - Importes"),
                    Count = ventas.Count,
                    Value = (decimal)value,
                    ValueStr = valueStr,
                    Order = 9,
                    HeaderSupport = false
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
                        if(tipo=="2")
                        {
                            total.Valorstr = ((int)total.Valor).ToString("#,##0");// AspNetUtils.ToStringDecimal((int)total.Valor, true, "es-AR", 0);
                        }
                        else
                        {
                            total.Valorstr = AspNetUtils.ToStringDecimal(total.Valor, true, "es-AR", 2);
                        }

                        //if (CantidadesVendidas == null || !CantidadesVendidas.Exists(x => x.Codigo == vta.Codigo))
                        //    continue;

                        var totalAct = CantidadesVendidas.Where(x => x.Codigo == vta.Codigo2).Sum(z => z.Cantidad);

                        if (tipo == "2")
                        {
                            total.Count = (int)totalAct;
                        }else{
                            total.TotalGral = (decimal)totalAct;
                            total.TotalGralStr = AspNetUtils.ToStringDecimal(total.TotalGral, true, "es-AR", 2);
                        }

                        if (totalAct > 0)
                        {
                            total.Participacion = Math.Round(((Decimal)totalAct * 100 / (decimal)vta.Total), 2);
                        }
                        else
                        {
                            total.Participacion = 0;
                        }

                        total.Participacionstr = AspNetUtils.ToStringDecimal(total.Participacion, 2) + "%";

                        total.NombreValor = vta.Nombre.Trim().PadRight(17, ' ');
                        if (vta.Nombre.Trim().Length > 14)
                        {
                            total.NombreAbreviadoValor = vta.Nombre.Trim().Substring(0, 14) + "...";
                        }
                        else
                        {
                            total.NombreAbreviadoValor = total.NombreValor;
                        }
                        total.ChildJson = GetListData(ventas, vta.Codigo, vta.Codigo2, (tipo == "2" ? "OPZ" : "OXZ"), tablero.FiltroPreventa.FechaDesde.Value);

                        totales.Add(total);

                    }

                    var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == "Objetivos por zona" + (tipo == "2" ? " - Cantidades" : " - Importes"));
                    indicador.Totales = totales.OrderBy(x=> x.NombreValor).ToList();
                }
            }
        }


        private List<IndicadorVentaResponse> GetCantidadesVendidas(TableroModel tablero, string baseUrl, string tipo = "2", bool isMesnterior = false, bool isAnioAnterior = false)
        {
            baseUrl += "cantidadesVendidas";
            if (tablero.FiltroPreventa.FechaDesde.HasValue)
            {
                baseUrl += "/" + (tablero.FiltroPreventa.FechaDesde.Value.Month - (isMesnterior ? 1 : 0));
                baseUrl += "/" + (tablero.FiltroPreventa.FechaDesde.Value.Year - (isAnioAnterior ? 1 : 0));
            }
            else
            {
                baseUrl += "/-/-";
            }
            baseUrl += "/" + (tablero.IdEmpresa > 0 ? tablero.IdEmpresa : 0);
            baseUrl += "/" + (tablero.IdSucursal > 0 ? tablero.IdSucursal : 0);
            baseUrl += "/" + (tablero.FiltroPreventa.IdZona > 0 ? tablero.FiltroPreventa.IdZona : 0);
            baseUrl += "/" + (tablero.FiltroPreventa.IdVendedor > 0 ? tablero.FiltroPreventa.IdVendedor : 0);
            baseUrl += "/" + (tablero.FiltroPreventa.IdDepartamento > 0 ? tablero.FiltroPreventa.IdDepartamento : 0);
            baseUrl += "/" + tipo;
            baseUrl += "/1/0";//Por ahora /{isDirectSale}/{idWorkDay}

            var returValue = UtilUI.GetAsyncApi<IndicadorVentaResponse>(baseUrl);
            return returValue;


        }

        private void GetRecibosPorMedioPago(TableroModel tablero, string baseUrl, bool isValorizado = false)
        {
            using (HttpClient client = new HttpClient())
            {
                string URL = baseUrl + "recibospormedio/-/";
                if (tablero.FiltroPreventa.FechaDesde.HasValue)
                {
                    URL += tablero.FiltroPreventa.FechaDesde.Value.ToString("yyyyMMdd") + "/";
                }
                else
                {
                    URL += "-/";
                }
                if (tablero.FiltroPreventa.FechaHasta.HasValue)
                {
                    URL += tablero.FiltroPreventa.FechaHasta.Value.ToString("yyyyMMdd") + "/";
                }
                else
                {
                    URL += "-/";
                }
                URL += (!string.IsNullOrEmpty(tablero.FiltroPreventa.IdCliente.ToString()) ? tablero.FiltroPreventa.IdCliente.ToString() : "0") + "/";
                URL += (!string.IsNullOrEmpty(tablero.FiltroPreventa.IdVendedor.ToString()) ? tablero.FiltroPreventa.IdVendedor.ToString() : "0") + "/-/";
                URL += tablero.IdUsuario + "/";
                URL += tablero.IdEmpresa + "/0/0/0";

                URL += "/1/0";//Por ahora /{isDirectSale}/{idWorkDay}

                var responseTask = client.GetAsync(URL);
                responseTask.Wait();
                var result = responseTask.Result;

                /*
                 *  SELECT det.CodigoPago AS Codigo,CASE
                    WHEN det.CodigoPago = 1 THEN "CONTADO EFECTIVO"
                    WHEN det.CodigoPago = 2 THEN "CUENTA CORRIENTE"
                    ELSE "CHEQUE DE TERCERO"
                END AS Nombre, Sum(det.TotalPago) AS Total
                FROM recibos rec
                INNER JOIN detallepagosrecibos det ON det.IdRecibo = rec.Id
                GROUP BY det.CodigoPago



                SELECT det.CodigoPago AS Codigo, rec.IdSucursal AS Codigo2, rec.Id as Codigo3, CASE
                   WHEN det.CodigoPago = 1 THEN "CONTADO EFECTIVO"
                    WHEN det.CodigoPago = 2 THEN "CUENTA CORRIENTE"
                    ELSE "CHEQUE DE TERCERO"
                END AS Nombre, rec.NombreCliente As Nombre2
                FROM recibos rec
                INNER JOIN detallepagosrecibos det ON det.IdRecibo = rec.Id
                */
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<List<IndicadorVentaResponse>>();
                    readTask.Wait();
                    var responseJson = result.Content.ReadAsStringAsync();
                    var recibos = readTask.Result;

                    if (tablero.Sucursales != null)
                    {
                        recibos = recibos.Where(x => tablero.Sucursales.Contains(x.Codigo2)).ToList();
                    }

                    if (recibos != null && recibos.Count > 0)
                    {
                        var value = recibos.Count();
                        var valueStr = AspNetUtils.ToStringDecimal(value, true, "es-AR", 2);
                        tablero.Indicadores.Add(new IndicadorModel
                        {
                            Tipcom = "RPM",
                            Title = "Recibo Por Medio de Pago",
                            Count = recibos.Count,
                            Value = value,
                            ValueStr = valueStr,
                            Order = 7,
                        }); ;
                    }

                    if (recibos.Count > 0)
                    {
                        if (tablero.Indicadores.Count > 0)
                        {
                            IEnumerable<IGrouping<int, IndicadorVentaResponse>> listxsuc;
                            listxsuc = recibos.GroupBy(x => x.Codigo);

                            List<TotalesModel> totales = new List<TotalesModel>();
                            foreach (var suc in listxsuc)
                            {
                                var total = new TotalesModel();
                                total.IdValor = suc.Key;
                                total.Valor = recibos.Count(x => x.Codigo == suc.Key);
                                total.Count = recibos.Count(x => x.Codigo == suc.Key);

                                if (total.Count == 0)
                                    continue;
                                total.Valorstr = AspNetUtils.ToStringDecimal(total.Valor, true, "es-AR", 2);
                                try
                                {
                                    var nombreValor = suc.ElementAt(0).Nombre;
                                    total.NombreValor = nombreValor.Trim().PadRight(21, ' ');
                                    if (nombreValor.Trim().Length > 18)
                                        total.NombreAbreviadoValor = nombreValor.Trim().Substring(0, 18) + "...";
                                    else
                                        total.NombreAbreviadoValor = nombreValor;


                                    total.Child = GetReciboPorMedio(suc.OrderBy(x => x.Codigo).OrderBy(x => x.Nombre).ToList(), tablero);
                                    totales.Add(total);
                                }
                                catch
                                {
                                }

                            }

                            SetParticipacion(totales, recibos.Count);

                            var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == "Recibo Por Medio de Pago");
                            indicador.Totales = totales;
                        }
                    }

                }
            }

        }
        private void GetMasVendidosDirectSale(TableroModel tablero, string baseUrl, bool isValorizado = false)
        {
            var limit = 10;//Por Ahora
            using (HttpClient client = new HttpClient())
            {
                string URL = baseUrl + "getmasvendidospreventa/";
                if (tablero.FiltroPreventa.FechaDesde.HasValue)
                {
                    URL += tablero.FiltroPreventa.FechaDesde.Value.ToString("yyyyMMdd") + "/";
                }
                else
                {
                    URL += "-/";
                }
                if (tablero.FiltroPreventa.FechaHasta.HasValue)
                {
                    URL += tablero.FiltroPreventa.FechaHasta.Value.ToString("yyyyMMdd") + "/";
                }
                else
                {
                    URL += "-/";
                }
                URL += (!string.IsNullOrEmpty(tablero.FiltroPreventa.IdCliente.ToString()) ? tablero.FiltroPreventa.IdCliente.ToString() : "0") + "/";
                URL += (!string.IsNullOrEmpty(tablero.FiltroPreventa.IdVendedor.ToString()) ? tablero.FiltroPreventa.IdVendedor.ToString() : "0") + "/0/";
                URL += tablero.IdUsuario + "/";
                URL += tablero.IdEmpresa + "/0";

                URL += "/1/0";//Por ahora /{isDirectSale}/{idWorkDay}
                URL += "/10";//Por ahora /{limit}

                var responseTask = client.GetAsync(URL);
                responseTask.Wait();
                var result = responseTask.Result;


                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<List<IndicadorVentaResponse>>();
                    readTask.Wait();
                    var responseJson = result.Content.ReadAsStringAsync();
                    var productos = readTask.Result;

                    if (tablero.Sucursales != null)
                    {
                        productos = productos.Where(x => tablero.Sucursales.Contains(x.Codigo2)).ToList();
                    }

                    if (productos != null && productos.Count > 0)
                    {
                        var value = productos.Count();
                        var valueStr = AspNetUtils.ToStringDecimal(value, true, "es-AR", 2);
                        tablero.Indicadores.Add(new IndicadorModel
                        {
                            Tipcom = "PMV",
                            Title = limit + " Productos mas vendidos",
                            Count = productos.Count,
                            Value = value,
                            ValueStr = valueStr,
                            Order = 8,
                        }); ;
                    }

                    if (productos.Count > 0)
                    {
                        if (tablero.Indicadores.Count > 0)
                        {
                            //IEnumerable<IGrouping<int, IndicadorVentaResponse>> listxsuc;
                            //listxsuc = recibos.GroupBy(x => x.Codigo2);

                            List<TotalesModel> totales = new List<TotalesModel>();
                            foreach (var producto in productos)
                            {
                                var total = new TotalesModel();
                                total.IdValor = producto.Codigo4;
                                total.Valor = (decimal)producto.Cantidad;
                                total.Count = Convert.ToInt32(producto.Cantidad);

                                if (total.Count == 0)
                                    continue;
                                total.Valorstr = AspNetUtils.ToStringDecimal(total.Valor, true, "es-AR", 2);
                                try
                                {
                                    var nombreValor = producto.Nombre;
                                    total.NombreValor = nombreValor.Trim().PadRight(21, ' ');
                                    if (nombreValor.Trim().Length > 18)
                                        total.NombreAbreviadoValor = nombreValor.Trim().Substring(0, 18) + "...";
                                    else
                                        total.NombreAbreviadoValor = nombreValor;


                                    //total.Child = GetReciboPorMedio(suc.OrderBy(x => x.Codigo).OrderBy(x => x.Nombre).ToList(), tablero);
                                    totales.Add(total);
                                }
                                catch
                                {
                                }

                            }

                            SetParticipacion(totales, (decimal)productos.Sum(x=> x.Cantidad));

                            var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == limit + " Productos mas vendidos");
                            //indicador.Totales = totales;
                            indicador.CharData = GetCharData(totales, indicador.Count, "Artículo", "PMV");
                        }
                    }

                }
            }

        }
        private List<TotalesModel> GetReciboPorMedio(List<IndicadorVentaResponse> reciboModels, TableroModel tablero)
        {
            List<TotalesModel> totales = new List<TotalesModel>();
            foreach (var vta in reciboModels)
            {
                var total = new TotalesModel();
                total.IdValor = vta.Codigo;
                total.NombreValor = vta.Nombre;
                total.TotalGralStr = vta.Codigo3.ToString();
                totales.Add(total);

            }

            return totales;
        }
        private void GetValorizadoRecibosPorVendedor(TableroModel tablero, string baseUrl)
        {
            GetRecibosPorVendedor(tablero, baseUrl, true);
        }
        private void GetValorizadoPedidosPorVendedor(TableroModel tablero, string baseUrl)
        {
            GetPedidosPorVendedor(tablero, baseUrl, true);
        }
        private void GetRecibosPorVendedor(TableroModel tablero, string baseUrl, bool isValorizado=false)
        {
            using (HttpClient client = new HttpClient())
            {
                string URL = baseUrl + "recibos/-/";
                if (tablero.FiltroPreventa.FechaDesde.HasValue)
                {
                    URL += tablero.FiltroPreventa.FechaDesde.Value.ToString("yyyyMMdd") + "/";
                }
                else
                {
                    URL += "-/";
                }
                if (tablero.FiltroPreventa.FechaHasta.HasValue)
                {
                    URL += tablero.FiltroPreventa.FechaHasta.Value.ToString("yyyyMMdd") + "/";
                }
                else
                {
                    URL += "-/";
                }
                URL += (!string.IsNullOrEmpty(tablero.FiltroPreventa.IdCliente.ToString()) ? tablero.FiltroPreventa.IdCliente.ToString() : "0") + "/";
                URL += (!string.IsNullOrEmpty(tablero.FiltroPreventa.IdVendedor.ToString()) ? tablero.FiltroPreventa.IdVendedor.ToString() : "0") + "/-/";
                URL += tablero.IdUsuario + "/";
                URL += tablero.IdEmpresa + "/0/0/0";

                URL += "/1/0";//Por ahora /{isDirectSale}/{idWorkDay}


                var responseTask = client.GetAsync(URL);
                responseTask.Wait();
                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<List<CobranzaModel>>();
                    readTask.Wait();
                    var responseJson = result.Content.ReadAsStringAsync();
                    var recibos = readTask.Result;

                    if (tablero.Sucursales != null)
                    {
                        recibos = recibos.Where(x => tablero.Sucursales.Contains(x.IdSucursal)).ToList();
                    }
                    if (recibos != null && recibos.Count > 0)
                    {

                        var value = recibos.Sum(x => x.TotalRecibo);
                        if (!isValorizado)
                        {
                            value = recibos.Count();
                        }
                        else
                        {
                            TotalVentas = value;
                        }

                        var valueStr = AspNetUtils.ToStringDecimal(value, true, "es-AR", 2);
                        var totalArticulos = 0;

                        var preList = recibos.Select(x => x.Details).ToList();
                        var detalles = new List<CurrentAccountsModel>();
                        preList.ForEach(x =>
                        {
                            detalles.AddRange(x.ToArray());
                        });
                        IEnumerable<IGrouping<string, CurrentAccountsModel>> listxcodart;
                        listxcodart = detalles.GroupBy(x => x.Comprobante);
                        var distincArt = listxcodart.Select(x => x.FirstOrDefault()).ToList();
                        totalArticulos = distincArt.Count();


                        tablero.Indicadores.Add(new IndicadorModel
                        {
                            Tipcom = (!isValorizado ? "RPV" : "VRV"),
                            Title = (isValorizado ? "Valorizado de " : "") + "Recibos Por Vendedor",
                            Count = recibos.Count,
                            Value = value,
                            ValueStr = valueStr,
                            Order = (!isValorizado ? 1 : 4),
                            HeaderSupport = isValorizado,
                            ListData = GetListData(recibos, (!isValorizado ? "RPV" : "VRV"), isValorizado),
                            SubTitle = totalArticulos.ToString() + " Comprobantes pagados",
                            ListArt = GetListData(detalles)

                        }); ;
                    }

                    if (recibos.Count > 0)
                    {
                        if (tablero.Indicadores.Count > 0)
                        {
                            IEnumerable<IGrouping<string, CobranzaModel>> listxsuc;
                            listxsuc = recibos.GroupBy(x => x.NroVendedor);

                            List<TotalesModel> totales = new List<TotalesModel>();
                            var vendedores = (IEnumerable<NumericValueSelectListItem>)Session["Vendedores"];

                            foreach (var suc in listxsuc)
                            {
                                var total = new TotalesModel();
                                total.IdValor = Convert.ToInt32(suc.Key);
                                if (isValorizado)
                                {
                                    total.Valor = suc.ToList().Sum(x => x.TotalRecibo);
                                }
                                else
                                {
                                    total.Valor = suc.ToList().Count();
                                }
                                total.Count = suc.ToList().Count();

                                if (total.Count == 0)
                                    continue;
                                total.Valorstr = AspNetUtils.ToStringDecimal(total.Valor, true, "es-AR", 2);
                                try
                                {
                                    var nombreValor = vendedores.FirstOrDefault(x => x.Value == total.IdValor).Text;
                                    total.NombreValor = nombreValor.Trim().PadRight(21, ' ');
                                    if (nombreValor.Trim().Length > 18)
                                        total.NombreAbreviadoValor = nombreValor.Trim().Substring(0, 18) + "...";
                                    else
                                        total.NombreAbreviadoValor = nombreValor;



                                    //total.Child = GetPedidoPorVendedor(suc.OrderBy(x => x.Id).OrderBy(x => x.NombreUsuario).ToList(), tablero, isValorizado);
                                    totales.Add(total);
                                }
                                catch
                                {
                                }

                            }

                            SetParticipacion(totales, recibos.Count);

                            var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == (isValorizado ? "Valorizado de " : "") + "Recibos Por Vendedor");
                            indicador.CharData = GetCharData(totales, indicador.Count);
                        }
                    }

                }



            }
        }
        private string GetListData(List<IndicadorVentaResponse> ventas, int codigo, int codigo2, string tipo, DateTime periodo)
        {
            var listData = new List<DetalleIndicadorModel>();
            if (ventas != null && ventas.Count > 0)
            {
                var nombrePeriodo = "Venta Neta";
                var nombreMesAnterior = "Mes Anterior";
                var nombreAnioAnterior = "Año Anterior";
                if (periodo != DateTime.MinValue)
                {
                    nombrePeriodo = periodo.ToString("MMM").Replace(".","") + "-" + periodo.ToString("yyyy");
                    nombreMesAnterior = periodo.AddMonths(-1).ToString("MMM").Replace(".", "") + "-" + periodo.ToString("yyyy");
                    nombreAnioAnterior = periodo.ToString("MMM").Replace(".", "") + "-" + periodo.AddYears(-1).ToString("yyyy");
                }
                listData.Add(new DetalleIndicadorModel
                {
                    Items = new List<string> { "Zona", "Objetivo", nombrePeriodo, nombreMesAnterior, nombreAnioAnterior
                    , (tipo == "OPZ" ? "Cajas" : "Importe"), "Porcentaje"
                    , (tipo == "OPZ" ? "Cajas" : "Importe"), "Porcentaje"
                    , (tipo == "OPZ" ? "Cajas" : "Importe"), "Porcentaje" }
                });

                var artiOrder = ventas.Where(x => x.Codigo== codigo).ToList();
                var totalAct = CantidadesVendidas.Where(x => x.Codigo == codigo2).Sum(z => z.Cantidad);
                var vtaNeta = (tipo == "OPZ" ? ((int)totalAct).ToString("#,##0") : "$ " + AspNetUtils.ToStringDecimal((decimal)totalAct, true, "es-AR", 2));
                var totalAnioAnt = CantidadesVendidasAnioAnterior.Where(x => x.Codigo == codigo2).Sum(z => z.Cantidad);
                var anioAnterior = (tipo == "OPZ" ? ((int)totalAnioAnt).ToString("#,##0") : "$ " + AspNetUtils.ToStringDecimal((decimal)totalAnioAnt, true, "es-AR", 2));
                var totalMesAnt = CantidadesVendidasMesAnterior.Where(x => x.Codigo == codigo2).Sum(z => z.Cantidad);
                var mesAnterior = (tipo == "OPZ" ? ((int)totalMesAnt).ToString("#,##0") : "$ " + AspNetUtils.ToStringDecimal((decimal)totalMesAnt, true, "es-AR", 2));

                foreach (var art in artiOrder)
                {
                    var objetivo = (tipo == "OPZ" ? ((int)art.Total).ToString("#,##0") : "$ " + AspNetUtils.ToStringDecimal((decimal)art.Total, true, "es-AR", 2));
                    var diferencia = (tipo == "OPZ" ? ((int)(art.Total - totalAct)).ToString("#,##0") : "$ " + AspNetUtils.ToStringDecimal((decimal)(art.Total - totalAct), true, "es-AR", 2));
                    var porcentaje = AspNetUtils.ToStringDecimal(100 - Math.Round(((Decimal)totalAct * 100 / (decimal)art.Total), 2), 2) + " %";
                    var diferenciaAnioAnt = (tipo == "OPZ" ? "0" : "$ 0,00");
                    var porcentajeAnioAnt = "0 %";
                    var diferenciaMesAnt = (tipo == "OPZ" ? "0" : "$ 0,00");
                    var porcentajeMesAnt = "0 %";

                    if ((totalAnioAnt - totalAct) != 0)
                    {
                        diferenciaAnioAnt = tipo == "OPZ" ? ((int)(totalAnioAnt - totalAct)).ToString("#,##0") : "$ " + AspNetUtils.ToStringDecimal((decimal)(totalAnioAnt - totalAct), true, "es-AR", 2);
                    }
                    if (totalAct != 0)
                    {
                        porcentajeAnioAnt = AspNetUtils.ToStringDecimal(100 - Math.Round((decimal)totalAnioAnt * 100 / (decimal)totalAct, 2), 2) + " %";
                    }
                    if ((totalMesAnt - totalAct) != 0)
                    {
                        diferenciaMesAnt = tipo == "OPZ" ? ((int)(totalMesAnt - totalAct)).ToString("#,##0") : "$ " + AspNetUtils.ToStringDecimal((decimal)(totalMesAnt - totalAct), true, "es-AR", 2);
                    }
                    if (totalAct != 0)
                    {
                        porcentajeMesAnt = AspNetUtils.ToStringDecimal(100 - Math.Round((decimal)totalMesAnt * 100 / (decimal)totalAct, 2), 2) + " %";
                    }

                    listData.Add(new DetalleIndicadorModel
                    {
                        Items = new List<string> { art.Nombre, objetivo,vtaNeta
                            , mesAnterior, anioAnterior,diferenciaMesAnt, porcentajeMesAnt,diferenciaAnioAnt, porcentajeAnioAnt,diferencia, porcentaje}
                    });
                }

                listData.Add(new DetalleIndicadorModel
                {
                    Items = new List<string> { "left", "right", "right", "right", "right", "right", "right", "right", "right", "right", "right" }
                });
                listData[0].Tipo = tipo;
                listData[0].IdValor = codigo;
                listData[0].Title = "Objetivos por zona" + (tipo == "OPZ" ? " - Cantidades" : " - Importes");

            }
            return JsonConvert.SerializeObject(listData);
        }
        public ActionResult GetDetalleObjetivo(string title, int codzon)
        {
            var listData = new List<DetalleIndicadorModel>();
            if (Session["Tablero"] != null)
            {
                TableroModel tablero = (TableroModel)Session["Tablero"];
                var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == title);
                if (indicador.Totales != null)
                {
                    var json = indicador.Totales.FirstOrDefault(x => x.IdValor == codzon).ChildJson;
                    listData = JsonConvert.DeserializeObject<List<DetalleIndicadorModel>>(json);

                }

            }
            return PartialView("Detalle", listData);

        }
        public void PrintAll(string title, string tipo, int codzon)
        {

            if (new[] { "OXZ", "OPZ" }.Contains(tipo))
            {
                var listData = new List<DetalleIndicadorModel>();
                var nombrePeriodo = "Venta Neta";
                var nombreMesAnterior = "Mes Anterior";
                var nombreAnioAnterior = "Año Anterior";
                if (Session["Tablero"] != null)
                {
                    TableroModel tablero = (TableroModel)Session["Tablero"];
                    var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == title);
                    if (indicador.Totales != null)
                    {
                        DateTime periodo = tablero.FiltroPreventa.FechaDesde.Value;

                        if (periodo != DateTime.MinValue)
                        {
                            nombrePeriodo = periodo.ToString("MMM").Replace(".", "") + "-" + periodo.ToString("yyyy");
                            nombreMesAnterior = periodo.AddMonths(-1).ToString("MMM").Replace(".", "") + "-" + periodo.ToString("yyyy");
                            nombreAnioAnterior = periodo.ToString("MMM").Replace(".", "") + "-" + periodo.AddYears(-1).ToString("yyyy");
                        }
                        foreach (var total in indicador.Totales)
                        {
                            if (codzon > 0 && total.IdValor != codzon)
                                continue;

                            if (!string.IsNullOrEmpty(total.ChildJson))
                            {
                                var auxlist = JsonConvert.DeserializeObject<List<DetalleIndicadorModel>>(total.ChildJson);
                                if (auxlist[0].Tipo != tipo)
                                    continue;

                                listData.AddRange(auxlist.GetRange(1, auxlist.Count - 2));
                            }
                        }
                    }
                }
                if (listData.Count > 0)
                {
                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                    FileInfo newFile = new FileInfo(Path.GetTempPath() + tipo + @"_ToExcel_" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".xlsx");
                    if (newFile.Exists)
                    {
                        try
                        {
                            newFile.Delete();
                        }
                        catch
                        {
                        }
                        newFile = new FileInfo(Path.GetTempPath() + tipo + @"_ToExcel_" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".xlsx");
                    }

                    ExcelPackage Ep = new ExcelPackage(newFile);
                    ExcelWorksheet Sheet = Ep.Workbook.Worksheets.Add("Objetivos");


                    Sheet.Cells["B1:R1"].Value = title;
                    Sheet.Cells["B1:R1"].Merge = true;
                    Sheet.Cells["B1:R1"].Style.Font.Bold = true;
                    Sheet.Cells["B1:R1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    Sheet.Cells["C2:F2"].Value = "Venta Neta";
                    Sheet.Cells["G2:H2"].Value = "Dif / Mes Anterior";
                    Sheet.Cells["I2:K2"].Value = "Dif / Año Anterior Mismo Mes";
                    Sheet.Cells["L2:N2"].Value = "Dif / 1º Objetivo + 5%";
                    Sheet.Cells["O2:Q2"].Value = "Dif / 2º Objetivo + 12%";

                    Sheet.Cells["C2:F2"].Merge = true;
                    Sheet.Cells["G2:H2"].Merge = true;
                    Sheet.Cells["I2:K2"].Merge = true;
                    Sheet.Cells["L2:N2"].Merge = true;
                    Sheet.Cells["O2:Q2"].Merge = true;

                    Sheet.Cells["C2:F2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    Sheet.Cells["G2:H2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    Sheet.Cells["I2:K2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    Sheet.Cells["L2:N2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    Sheet.Cells["O2:Q2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;



                    Sheet.Cells["C2:Q2"].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    Sheet.Cells["C2:Q2"].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    Sheet.Cells["C2:Q2"].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    Sheet.Cells["C2:Q2"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    Sheet.Cells["C2:Q2"].Style.Font.Bold = true;

                    System.Drawing.Color colFromHex = ColorTranslator.FromHtml("#00b388");
                    Sheet.Cells["C2:Q2"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    Sheet.Cells["C2:Q2"].Style.Fill.BackgroundColor.SetColor(colFromHex);
                    Sheet.Cells["C2:Q2"].Style.Font.Color.SetColor(System.Drawing.Color.White);
                    //Sheet.Cells["C2:L2"].Style.Border.Top.Color.SetColor(ColorTranslator.FromHtml("#ddd"));
                    //Sheet.Cells["C2:L2"].Style.Border.Bottom.Color.SetColor(ColorTranslator.FromHtml("#ddd"));
                    //Sheet.Cells["C2:L2"].Style.Border.Left.Color.SetColor(ColorTranslator.FromHtml("#ddd"));
                    //Sheet.Cells["C2:L2"].Style.Border.Right.Color.SetColor(ColorTranslator.FromHtml("#ddd"));
                    Sheet.Cells["C2:Q2"].Style.Border.Top.Color.SetColor(System.Drawing.Color.White);
                    Sheet.Cells["C2:Q2"].Style.Border.Bottom.Color.SetColor(System.Drawing.Color.White);
                    Sheet.Cells["C2:Q2"].Style.Border.Left.Color.SetColor(System.Drawing.Color.White);
                    Sheet.Cells["C2:Q2"].Style.Border.Right.Color.SetColor(System.Drawing.Color.White);


                    Sheet.Cells["A3"].Value = "Zona";
                    Sheet.Cells["B3"].Value = nombrePeriodo;
                    Sheet.Cells["C3"].Value = nombreMesAnterior;
                    Sheet.Cells["D3"].Value = nombreAnioAnterior;
                    Sheet.Cells["E3"].Value = "1º Objetivo + 5%";
                    Sheet.Cells["F3"].Value = "2º Objetivo + 12%";

                    //Dif / Mes Anterior
                    Sheet.Cells["G3"].Value = (tipo == "OPZ" ? "Cajas" : "Importe");
                    Sheet.Cells["H3"].Value = "Porcentaje";
                    //Dif / Año Anterior Mismo Mes
                    Sheet.Cells["I3"].Value = (tipo == "OPZ" ? "Cajas" : "Importe");
                    Sheet.Cells["J3"].Value = "Promedio";
                    Sheet.Cells["K3"].Value = "Porcentaje";
                    //Dif / 1º Objetivo + 5%
                    Sheet.Cells["L3"].Value = (tipo == "OPZ" ? "Cajas" : "Importe");
                    Sheet.Cells["M3"].Value = "Promedio";
                    Sheet.Cells["N3"].Value = "Porcentaje";
                    //Dif / 2º Objetivo + 12%
                    Sheet.Cells["O3"].Value = (tipo == "OPZ" ? "Cajas" : "Importe");
                    Sheet.Cells["P3"].Value = "Promedio";
                    Sheet.Cells["Q3"].Value = "Porcentaje";


                    Sheet.Cells["A3:Q3"].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    Sheet.Cells["A3:Q3"].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    Sheet.Cells["A3:Q3"].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    Sheet.Cells["A3:Q3"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    Sheet.Cells["A3:Q3"].Style.Font.Bold = true;
                    Sheet.Cells["A3:Q3"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    Sheet.Cells["A3:Q3"].Style.Fill.BackgroundColor.SetColor(colFromHex);
                    Sheet.Cells["A3:Q3"].Style.Font.Color.SetColor(System.Drawing.Color.White);


                    Sheet.Cells["A3:Q3"].Style.Border.Top.Color.SetColor(System.Drawing.Color.White);
                    Sheet.Cells["A3:Q3"].Style.Border.Bottom.Color.SetColor(System.Drawing.Color.White);
                    Sheet.Cells["A3:Q3"].Style.Border.Left.Color.SetColor(System.Drawing.Color.White);
                    Sheet.Cells["A3:Q3"].Style.Border.Right.Color.SetColor(System.Drawing.Color.White);



                    int row = 4;
                    var numberFormat = (tipo == "OPZ" ? "#,##0" : "$#,##0.00");
                    var percentFormat = "0.00%";// "#.#00,00%";
                    foreach (var data in listData)
                    {
                        decimal.TryParse(data.Items[1], out decimal valueref);
                        decimal.TryParse(data.Items[2], out decimal vtaact);
                        decimal.TryParse(data.Items[3], out decimal valueC);
                        decimal.TryParse(data.Items[4], out decimal valueE);
                        decimal.TryParse(data.Items[5], out decimal valueG);
                        decimal.TryParse(data.Items[6].Replace(" %", ""), out decimal valueH);

                        //decimal.TryParse(data.Items[7], out decimal valueH);
                        //decimal.TryParse(data.Items[8].Replace(" %", ""), out decimal valueI);
                        decimal.TryParse(data.Items[9], out decimal diferenciaact);
                        decimal.TryParse(data.Items[10].Replace(" %", ""), out decimal porcentajeact);

                        Sheet.Cells[string.Format("A{0}", row)].Value = data.Items[0];
                        Sheet.Cells[string.Format("B{0}", row)].Value = vtaact;
                        Sheet.Cells[string.Format("C{0}", row)].Value = valueC;
                        Sheet.Cells[string.Format("D{0}", row)].Value = valueref;

                        var obj1 = valueref * (decimal)1.05;
                        var obj2 = valueref * (decimal)1.12;
                        Sheet.Cells[string.Format("E{0}", row)].Value = obj1;
                        Sheet.Cells[string.Format("F{0}", row)].Value = obj2;

                        Sheet.Cells[string.Format("G{0}", row)].Value = valueG;
                        Sheet.Cells[string.Format("H{0}", row)].Value = valueH / 100;


                        //decimal.TryParse(data.Items[1].ToString(), out decimal objetivo);

                        int pMonth = DateTime.Now.Month;
                        int pYear = DateTime.Now.Year;
                        if (pMonth == 12) { pMonth = 1; pYear++; } else { pMonth++; }
                        int diasfaltantes = new DateTime(pYear, pMonth, 1).AddDays(-1.0).Day - DateTime.Now.Day;
                        //int diasfaltantes= AspNetUtils.UltimoDiaMes(DateTime.Now).Day - DateTime.Now.Day;
                        decimal promedio = diferenciaact;
                        if (diasfaltantes > 0) { promedio = diferenciaact / diasfaltantes; }
                        promedio = Math.Round(promedio, 0);

                        Sheet.Cells[string.Format("I{0}", row)].Value = diferenciaact;
                        Sheet.Cells[string.Format("J{0}", row)].Value = promedio;
                        Sheet.Cells[string.Format("K{0}", row)].Value = porcentajeact / 100;


                        var difobj1 = obj1 - vtaact;
                        promedio = difobj1;
                        if (diasfaltantes > 0) { promedio = difobj1 / diasfaltantes; }
                        promedio = Math.Round(promedio, 0);
                        var porcentajeobj1 = 100 - Math.Round((decimal)vtaact * 100 / (decimal)obj1, 2);


                        Sheet.Cells[string.Format("L{0}", row)].Value = difobj1;
                        Sheet.Cells[string.Format("M{0}", row)].Value = promedio;
                        Sheet.Cells[string.Format("N{0}", row)].Value = porcentajeobj1 / 100;

                        var difobj2 = obj2 - vtaact;
                        promedio = difobj2;
                        if (diasfaltantes > 0) { promedio = difobj2 / diasfaltantes; }
                        promedio = Math.Round(promedio, 0);
                        var porcentajeobj2 = 100 - Math.Round((decimal)vtaact * 100 / (decimal)obj2, 2);


                        Sheet.Cells[string.Format("O{0}", row)].Value = difobj2;
                        Sheet.Cells[string.Format("P{0}", row)].Value = promedio;
                        Sheet.Cells[string.Format("Q{0}", row)].Value = porcentajeobj2 / 100;

                        Sheet.Cells[string.Format("B{0}:G{0}", row)].Style.Numberformat.Format = numberFormat;
                        Sheet.Cells[string.Format("H{0}", row)].Style.Numberformat.Format = percentFormat;

                        Sheet.Cells[string.Format("I{0}", row)].Style.Numberformat.Format = numberFormat;
                        Sheet.Cells[string.Format("J{0}", row)].Style.Numberformat.Format = numberFormat;
                        Sheet.Cells[string.Format("K{0}", row)].Style.Numberformat.Format = percentFormat;

                        Sheet.Cells[string.Format("L{0}", row)].Style.Numberformat.Format = numberFormat;
                        Sheet.Cells[string.Format("M{0}", row)].Style.Numberformat.Format = numberFormat;
                        Sheet.Cells[string.Format("N{0}", row)].Style.Numberformat.Format = percentFormat;

                        Sheet.Cells[string.Format("O{0}", row)].Style.Numberformat.Format = numberFormat;
                        Sheet.Cells[string.Format("P{0}", row)].Style.Numberformat.Format = numberFormat;
                        Sheet.Cells[string.Format("Q{0}", row)].Style.Numberformat.Format = percentFormat;


                        row++;
                    }


                    Sheet.Cells["A:AZ"].AutoFitColumns();


                    string fileRootPath = "https://soft-house.com.ar/";
                    var displayText = "© " + DateTime.Now.ToString("yyyy") + " - S.I.G.A. Mobile 2.0 - Powered By SoftHouse";
                    Sheet.Cells[string.Format("G{0}:L{0}", row + 8)].Formula = "HYPERLINK(\"" + fileRootPath + "\",\"" + displayText + "\")";
                    Sheet.Cells[string.Format("G{0}:L{0}", row + 8)].Merge = true;
                    Sheet.Cells[string.Format("G{0}:L{0}", row + 8)].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    Response.Clear();
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", @"attachment;filename=" + tipo + "_ToExcel_" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".xlsx");

                    Response.BinaryWrite(Ep.GetAsByteArray());
                    Response.Flush();
                    Response.End();
                }


            }
            else { GetDetalle(title); }        
        }

        private List<DetalleIndicadorModel> GetListData(List<CurrentAccountsModel> detalles)
        {
            var listData = new List<DetalleIndicadorModel>();
            if (detalles != null && detalles.Count > 0)
            {
                listData.Add(new DetalleIndicadorModel
                {
                    Items = new List<string> { "Fecha", "Comprobante","Cliente", "Pagado" }
                });

                var artiOrder = detalles.OrderBy(x => x.Comprobante).ToList();
                foreach (var art in artiOrder)
                {
                    listData.Add(new DetalleIndicadorModel
                    {
                        Items = new List<string> { art.FechaVencimiento, art.Comprobante
                            , art.NombreCliente
                            , AspNetUtils.ToStringDecimal(art.ImportePagado, true, "es-AR", 2)}
                    });
                }

                listData.Add(new DetalleIndicadorModel
                {
                    Items = new List<string> { "right", "left", "left", "right" }
                });

            }
            return listData;
        }
        private List<DetalleIndicadorModel> GetListData(List<CobranzaModel> recibos, string tipcom, bool isValorizado)
        {
            var listData = new List<DetalleIndicadorModel>();
            listData.Add(new DetalleIndicadorModel
            {
                Items = new List<string> { "Fecha", "Recibo", "Cliente", "Vendedor", "Total" }
            });

            var recibosOrder = recibos.OrderBy(x => x.Id).ToList();
            var vendedores = (IEnumerable<NumericValueSelectListItem>)Session["Vendedores"];
            foreach (var recibo in recibosOrder)
            {
                var vendedor = vendedores.FirstOrDefault(x => x.Value == Convert.ToInt32(recibo.NroVendedor)).Text;
                var fecha = recibo.FechaRecibo.Value.ToString("dd/MM/yyyy");

                listData.Add(new DetalleIndicadorModel
                {
                    Items = new List<string> { fecha, recibo.NumeroSiga, recibo.NombreCliente
                        , vendedor, recibo.StrTotal}
                });

            }
            listData.Add(new DetalleIndicadorModel
            {
                Items = new List<string> { "right", "right", "left", "left", "right" }
            });
            listData[0].Tipo = tipcom;
            return listData;
        }
        private void GetPedidosPorVendedor(TableroModel tablero, string baseUrl, bool isValorizado = false)
        {
            using (HttpClient client = new HttpClient())
            {
                string URL = baseUrl + "pedidos/-/";
                if (tablero.FiltroPreventa.FechaDesde.HasValue)
                {
                    URL += tablero.FiltroPreventa.FechaDesde.Value.ToString("yyyyMMdd") + "/";
                }
                else
                {
                    URL += "-/";
                }
                if (tablero.FiltroPreventa.FechaHasta.HasValue)
                {
                    URL += tablero.FiltroPreventa.FechaHasta.Value.ToString("yyyyMMdd") + "/";
                }
                else
                {
                    URL += "-/";
                }
                URL += (!string.IsNullOrEmpty(tablero.FiltroPreventa.IdCliente.ToString()) ? tablero.FiltroPreventa.IdCliente.ToString() : "0") + "/";
                URL += (!string.IsNullOrEmpty(tablero.FiltroPreventa.IdVendedor.ToString()) ? tablero.FiltroPreventa.IdVendedor.ToString() : "0") + "/";
                URL += tablero.IdSucursal + "/";
                URL += tablero.IdUsuario + "/";
                URL += tablero.IdEmpresa + "/";
                URL += (!string.IsNullOrEmpty(tablero.FiltroPreventa.IdZona.ToString()) ? tablero.FiltroPreventa.IdZona.ToString() : "0") + "/0/";

                URL += "/1/0";//Por ahora /{isDirectSale}/{idWorkDay}

                var responseTask = client.GetAsync(URL);
                responseTask.Wait();
                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<List<PedidoModel>>();
                    readTask.Wait();
                    var responseJson = result.Content.ReadAsStringAsync();
                    var pedidos = readTask.Result;

                    if (tablero.Sucursales != null)
                    {
                        pedidos = pedidos.Where(x => tablero.Sucursales.Contains(x.IdSucursal)).ToList();
                    }
                    if (pedidos != null && pedidos.Count > 0)
                    {

                        var value = pedidos.Sum(x => x.TotalComprobante);
                        if (!isValorizado)
                        {
                            value = pedidos.Count();
                        }
                        else
                        {
                            TotalVentas = value;
                        }

                        var valueStr = AspNetUtils.ToStringDecimal(value, true, "es-AR", 2);
                        var totalArticulos = 0;

                        var preList = pedidos.Select(x => x.Items).ToList();
                        var detalles = new List<DetallePedidoModel>();
                        preList.ForEach(x =>
                        {
                            detalles.AddRange(x.ToArray());
                        });
                        IEnumerable<IGrouping<string, DetallePedidoModel>> listxcodart;
                        listxcodart = detalles.GroupBy(x => x.CodigoArticulo);
                        var distincArt = listxcodart.Select(x => x.FirstOrDefault()).ToList();
                        totalArticulos = distincArt.Count();


                        tablero.Indicadores.Add(new IndicadorModel
                        {
                            Tipcom = (!isValorizado ? "PPV" : "VPV"),
                            Title = (isValorizado ? "Valorizado de " : "") + "Pedidos Por Vendedor",
                            Count = pedidos.Count,
                            Value = value,
                            ValueStr = valueStr,
                            Order = (!isValorizado ? 1:4),
                            HeaderSupport = isValorizado,
                            ListData = GetListData(pedidos, (!isValorizado ? "PPV" : "VPV"), isValorizado),
                            SubTitle = totalArticulos.ToString() + " Articulos",
                            ListArt = GetListData(detalles)

                        }); ;
                    }

                    if (pedidos.Count > 0)
                    {
                        if (tablero.Indicadores.Count > 0)
                        {
                            IEnumerable<IGrouping<string, PedidoModel>> listxsuc;
                            listxsuc = pedidos.GroupBy(x => x.NroVendedor);

                            List<TotalesModel> totales = new List<TotalesModel>();
                            var vendedores = (IEnumerable<NumericValueSelectListItem>)Session["Vendedores"];

                            foreach (var suc in listxsuc)
                            {
                                var total = new TotalesModel();
                                total.IdValor = Convert.ToInt32(suc.Key);
                                if (isValorizado)
                                {
                                    total.Valor = suc.ToList().Sum(x => x.TotalComprobante);
                                }
                                else {
                                    total.Valor = suc.ToList().Count();
                                }
                                total.Count = suc.ToList().Count();

                                if (total.Count == 0)
                                    continue;
                                total.Valorstr = AspNetUtils.ToStringDecimal(total.Valor, true, "es-AR", 2);
                                try
                                {
                                    var nombreValor = vendedores.FirstOrDefault(x => x.Value == total.IdValor).Text;// suc.ElementAt(0).NombreUsuario;
                                    total.NombreValor = nombreValor.Trim().PadRight(21, ' ');
                                    if (nombreValor.Trim().Length > 18)
                                        total.NombreAbreviadoValor = nombreValor.Trim().Substring(0, 18) + "...";
                                    else
                                        total.NombreAbreviadoValor = nombreValor;



                                    //total.Child = GetPedidoPorVendedor(suc.OrderBy(x => x.Id).OrderBy(x => x.NombreUsuario).ToList(), tablero, isValorizado);
                                    totales.Add(total);
                                }
                                catch
                                {
                                }

                            }

                            SetParticipacion(totales, pedidos.Count);

                            var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == (isValorizado ? "Valorizado de " : "") + "Pedidos Por Vendedor");
                            indicador.CharData = GetCharData(totales, indicador.Count);
                        }
                    }

                }
  
            
            
            }
        }
        private List<DetalleIndicadorModel> GetListData(List<DetallePedidoModel> articulos)
        {
            var listData = new List<DetalleIndicadorModel>();
            if (articulos != null && articulos.Count > 0)
            {
                listData.Add(new DetalleIndicadorModel
                {
                    Items = new List<string> { "Código", "Descripción", "Cantidad" }
                });

                var artiOrder = articulos.OrderBy(x => x.NombreArticulo).ToList();
                decimal count = 0;
                foreach (var art in artiOrder)
                {
                    if (!listData.Exists(l => l.Items.Exists(i => i == art.CodigoArticulo)))
                    {
                        decimal cantidad = articulos.Where(x => x.CodigoArticulo == art.CodigoArticulo)
                            .Sum(c => c.Cantidad);

                        listData.Add(new DetalleIndicadorModel
                        {
                            Items = new List<string> { art.CodigoArticulo, art.NombreArticulo
                            , cantidad.ToString("#,##0")}
                        });

                        count += cantidad;
                    }
                }

                listData.Add(new DetalleIndicadorModel
                {
                    Items = new List<string> { "right", "left", "right" }
                });
                listData[0].Cantidad = count.ToString("#,##0");

            }
            return listData;
        }
        private List<DetalleIndicadorModel> GetListData(List<PedidoModel> pedidos, string tipcom, bool isValorizado)
        {
            var listData = new List<DetalleIndicadorModel>();
            if (isValorizado)
            {
                listData.Add(new DetalleIndicadorModel
                {
                    Items = new List<string> { "Fecha", "Vendedor", "Comentario", "Cliente", "Total" }
                });
            }
            else
            {
                listData.Add(new DetalleIndicadorModel
                {
                    Items = new List<string> { "Fecha", "Vendedor", "Comentario", "Cliente" }
                });
            }

            var pedidosOrder = pedidos.OrderBy(x => x.Id).ToList();
            var vendedores = (IEnumerable<NumericValueSelectListItem>)Session["Vendedores"];
            foreach (var pedido in pedidosOrder)
            {
                var vendedor = vendedores.FirstOrDefault(x => x.Value == Convert.ToInt32(pedido.NroVendedor)).Text;
                var fecha = pedido.FechaPedido.Value.ToString("dd/MM/yyyy");
                var nota = "";
                if (!string.IsNullOrEmpty(pedido.Nota))
                {
                    nota = pedido.Nota.Trim();
                }
                if (isValorizado)
                {
                    listData.Add(new DetalleIndicadorModel
                    {
                        Items = new List<string> { fecha,  vendedor
                    ,nota,pedido.NombreCliente
                    , AspNetUtils.ToStringDecimal(pedido.TotalComprobante, true, "es-AR", 2)}
                    });

                }
                else
                {
                    listData.Add(new DetalleIndicadorModel
                    {
                        Items = new List<string> { fecha, vendedor
                    ,nota,pedido.NombreCliente}
                    });
                }

            }
            if (isValorizado)
            {
                listData.Add(new DetalleIndicadorModel
                {
                    Items = new List<string> { "right", "left", "left", "left", "right" }
                });


                listData[0].Cantidad = AspNetUtils.ToStringDecimal(pedidosOrder.Sum(x => x.TotalComprobante), true, "es-AR", 2);


            }
            else
            {
                listData.Add(new DetalleIndicadorModel
                {
                    Items = new List<string> { "right", "left", "left", "left" }
                });
            }
            listData[0].Tipo = tipcom;
            return listData;
        }
        private List<TotalesModel> GetPedidoPorVendedor(List<PedidoModel> pedidoModels, TableroModel tablero, bool isValorizado = false)
        {
            List<TotalesModel> totales = new List<TotalesModel>();
            var vendedores = (IEnumerable<NumericValueSelectListItem>)Session["Vendedores"];
            foreach (var vta in pedidoModels)
            {
                var total = new TotalesModel();
                total.IdValor = Convert.ToInt32(vta.NroVendedor);// vta.IdUsuario;
                var nombreValor = vendedores.FirstOrDefault(x => x.Value == total.IdValor).Text;
                total.NombreValor = nombreValor;// vta.NombreUsuario;
                total.TotalGralStr = vta.NombreCliente;
                total.Valorstr = AspNetUtils.ToStringDecimal(vta.TotalComprobante, true, "es-AR", 2);
                total.NombreAbreviadoValor = vta.Nota;
                total.Participacionstr = vta.FechaPedido.Value.ToString("dd/MM/yyyy");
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
                var filename = path + "DashBoard_directsales_Performance_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".txt";

                UtilDAC.WriteAllText(filename, "DashBoard Venta Directa Performance " + nombreEmpresa + Environment.NewLine + sb.ToString());
            }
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
                FiltroComparativo = tablero.FiltroComparativo

            };
        }
        private void SetParticipacion(List<TotalesModel> totales, decimal totGral)
        {
            foreach (TotalesModel tot in totales)
            {
                if (totGral > 0)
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
        [HttpGet]//usado
        public ActionResult GetDetalleComprativo(string title)
        {
            var listData = new List<DetalleIndicadorModel>();
            listData.Add(new DetalleIndicadorModel
            {
                Items = new List<string> { "DIA", "Fecha 1º Período", "Fecha 2º Período", "Cantidad 1º Período", "Cantidad 2º Período" }
            });
            if (Session["Tablero"] != null)
            {
                TableroModel tablero = (TableroModel)(Session["Tablero"]);
                var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == title);
                if (indicador != null)
                {
                    if (indicador.Totales != null)
                    {
                        foreach (var item in indicador.Totales)
                        {
                            listData.Add(new DetalleIndicadorModel
                            {
                                Items = new List<string> { item.ColumnSucName, item.NombreAbreviadoValor,item.Participacionstr, item.Valorstr, item.TotalGralStr}
                            });

                        }
                    }
                }
                listData.Add(new DetalleIndicadorModel
                {
                    Items = new List<string> { "left","right", "right", "right", "right" }
                });
                listData[0].Tipo = indicador.Tipcom;
            }

            return PartialView("Detalle", listData);
            //Session["DetalleIndicador"] = listData;
            //return Json(listData, JsonRequestBehavior.AllowGet);

        }
        [HttpGet]//usado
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
        [HttpGet]//se usa
        public ActionResult GetDetalleReciboPorMedio(string title, int codpag)
        {
            var listData = new List<DetalleIndicadorModel>();
            listData.Add(new DetalleIndicadorModel
            {
                Items = new List<string> { "Fecha", "Recibo", "Cliente", "Vendedor", "Total" }
            });
            if (Session["Tablero"] != null)
            {
                TableroModel tablero = (TableroModel)Session["Tablero"];
                var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == title);
                if (indicador != null)
                {
                    if (indicador.Totales != null)
                    {
                        var recibos = indicador.Totales.FirstOrDefault(x => x.IdValor == codpag).Child;
                        recibos = recibos.OrderByDescending(o => o.TotalGralStr.PadLeft(11, '0')).ToList();
                        var vendedores = (IEnumerable<NumericValueSelectListItem>)Session["Vendedores"];
                        var auxRecId = "0";
                        foreach (var x in recibos)
                        {
                            if (auxRecId != x.TotalGralStr)
                                auxRecId = x.TotalGralStr;
                            else
                                continue;

                            CobranzaModel recibo = GetRecibo(x.TotalGralStr);
                            
                            Int32.TryParse(recibo.NroVendedor, out int codvend);
                            var vendedorName = vendedores.FirstOrDefault(v => v.Value == codvend).Text;

                            listData.Add(new DetalleIndicadorModel
                            {
                                Items = new List<string> { recibo.FechaRecibo.Value.ToString("dd/MM/yyyy")
                                , recibo.NumeroSiga, recibo.NombreCliente, vendedorName, recibo.StrTotal}
                            });

                        }
                        
                        listData.Add(new DetalleIndicadorModel
                        {
                            Items = new List<string> { "right", "right", "left", "left", "right" }
                        });
                        listData[0].Tipo = indicador.Tipcom;
                    }
                }
            }

            return PartialView("Detalle", listData);
        }
        private CobranzaModel GetRecibo(string id)
        {
            using (var client = new HttpClient())
            {
                CobranzaModel model;
                client.BaseAddress = new Uri(AspNetUtils.GetSetting("URIWEBAPI"));
                var responseTask = client.GetAsync("recibo/" + id);
                responseTask.Wait();
                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<CobranzaModel>();
                    readTask.Wait();
                    model = readTask.Result;
                }
                else
                {
                    model = new CobranzaModel();
                }

                return model;
            }
        }
        [HttpGet]
        public ActionResult GetDetallePedidosPorVendedor(string title, int codusu, bool isValorizado = false)
        {
            Session["codusu"] = codusu;
            Session["title"] = title;
            var listData = new List<DetalleIndicadorModel>();
            if (isValorizado)
            {
                listData.Add(new DetalleIndicadorModel
                {
                    Items = new List<string> { "Fecha", "Vendedor", "Comentario", "Cliente", "Total" }
                });
            }
            else
            {
                listData.Add(new DetalleIndicadorModel
                {
                    Items = new List<string> { "Fecha", "Vendedor", "Comentario", "Cliente" }
                });
            }
            if (Session["Tablero"] != null)
            {
                TableroModel tablero = (TableroModel)Session["Tablero"];
                var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == title);
                if (indicador != null)
                {
                    if (indicador.Totales != null)
                    {
                        var NoCompras = indicador.Totales.FirstOrDefault(x => x.IdValor == codusu).Child;
                        foreach (var tarea in NoCompras)
                        {
                            if (isValorizado)
                            {
                                listData.Add(new DetalleIndicadorModel
                                {
                                    Items = new List<string> { tarea.Participacionstr, tarea.NombreValor.ToUpper().Trim(), tarea.NombreAbreviadoValor.ToUpper().Trim(), tarea.TotalGralStr.ToUpper().Trim(), tarea.Valorstr }
                                });
                            }
                            else
                            {
                                listData.Add(new DetalleIndicadorModel
                                {
                                    Items = new List<string> { tarea.Participacionstr, tarea.NombreValor.ToUpper().Trim(), tarea.NombreAbreviadoValor.ToUpper().Trim(), tarea.TotalGralStr.ToUpper().Trim() }
                                });
                            }
                        }
                        if (isValorizado)
                        {
                            listData.Add(new DetalleIndicadorModel
                            {
                                Items = new List<string> { "right", "left", "left", "left", "right" }
                            });
                        }
                        else
                        {
                            listData.Add(new DetalleIndicadorModel
                            {
                                Items = new List<string> { "right", "left", "left", "left" }
                            });
                        }
                        listData[0].Tipo = indicador.Tipcom;

                    }
                }
            }

            return PartialView("Detalle", listData);
        }
        [HttpGet]//usado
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
                        var colName = "Vendedor";
                        var valName = "";

                        var vendedores = (IEnumerable<NumericValueSelectListItem>)Session["Vendedores"];
                        valName = vendedores.FirstOrDefault(x => x.Value == idvalor).Text;

                        int pkColumn = indicador.ListData[0].Items.FindIndex(x => x == colName);
                        int lastColumn = indicador.ListData.Count()-1;
                        for (var x = 0; x < indicador.ListData.Count(); x++)
                        {
                            var lstData = indicador.ListData[x];
                            if (x > 0 && x<lastColumn)
                            {
                                if (pkColumn >=0 && lstData.Items[pkColumn].Trim().ToUpper()
                                    != valName.Trim().ToUpper())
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
        [HttpGet]//usado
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
        private static object[] GetCharData(List<TotalesModel> totales, int count = 0, string colName="Vendedor", string tipcom ="")
        {
            var chartData = new object[totales.Count + 1];
            if (tipcom != "PMV")
            {
                chartData[0] = new object[] { colName, "Valor", "Desglose", "Cantidad", "PrimaryKey" };
            }
            else
            {
                chartData[0] = new object[] { colName, "Valor" };//, "Cantidad", "PrimaryKey" };

            }
            int j = 0;
            foreach (var i in totales)
            {
                j++;
                var desglose = "";
                //desglose = i.NombreValor.Trim() + ": $ " + i.Valorstr;
                //if (i.Count > 0)
                //    desglose = Environment.NewLine + "Cant. " + i.Count.ToString() + " $ " + i.Valorstr;
                //else
                if (i.Count == i.Valor) { desglose = ""; }
                else { desglose = Environment.NewLine + " $ " + i.Valorstr; }

                if (tipcom != "PMV")
                {
                    chartData[j] = new object[] { i.NombreValor.ToString().Trim(), i.Valor, desglose, i.Count > 0 ? i.Count : count, i.IdValor };
                }
                else
                {
                    chartData[j] = new object[] { i.NombreValor.ToString().Trim(), i.Valor };//, i.Count > 0 ? i.Count : count, i.IdValor };

                }
            }
            if (totales.Count == 0)
            {
                if (tipcom != "PMV")
                {
                    chartData[0] = new object[] { "NO EXISTEN RESULTADOS", 0.00, "", 0, "0" };
                }
                else
                {
                    chartData[0] = new object[] { "NO EXISTEN RESULTADOS", 0.00 };//,  0, "0" };
                }
            }

            return chartData;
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
                chartData[j] = new object[] { i.ColumnSucName.ToString().Trim(), i.Valor, i.TotalGral, i.NombreAbreviadoValor, i.Participacionstr };
            }
            if (totales.Count == 0)
            {
                chartData[0] = new object[] { "NO EXISTEN RESULTADOS", 0.00, 0.00, "", "" };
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
        private IEnumerable<NumericValueSelectListItem> GetVendedoresCombo(string urlApi)
        {
            List<NumericValueSelectListItem> vendedores = new List<NumericValueSelectListItem>();
            vendedores = (List<NumericValueSelectListItem>)Session["Vendedores"];

            if (vendedores == null)
            {
                var URL = urlApi + "GetAllVendedores";
                if (WithoutApi)
                {
                    URL = urlApi + "vendedores/-/" + IdEmpresa;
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
        private IEnumerable<NumericValueSelectListItem> GetClientesCombo(string urlApi)
        {
            List<NumericValueSelectListItem> clientes = new List<NumericValueSelectListItem>();
            clientes = (List<NumericValueSelectListItem>)Session["Clientes"];
            if (clientes==null)
            {
                var URL = urlApi + "GetClientesCombo/-/-/-/-";
                if (WithoutApi)
                {
                    URL = urlApi + "clientesCombo/-/0/0/0/" + IdEmpresa;
                }
                try
                {
                    clientes = UtilUI.GetCollections<NumericValueSelectListItem>(URL, "", "");
                }
                catch (SocketException se)
                {
                    clientes = ExceptionHelper(se.Message, "Clientes", "Seleccione Cliente");
                }
                catch (WebException ex)
                {
                    clientes = ExceptionHelper(ex.Message, "Clientes", "Seleccione Cliente");
                }
                catch (Exception ge)
                {
                    clientes = ExceptionHelper(ge.Message, "Clientes", "Seleccione Cliente");
                }
            }
            return clientes;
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
                zonas = ExceptionHelper(se.Message, "Zonas", "Seleccione Zona");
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