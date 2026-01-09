using Newtonsoft.Json;
using PagedList;
using Softhouse.SigaMobile.BusinessComponent;
using Softhouse.SigaMobile.DataAccessComponents;
using Softhouse.SigaMobile.Entities;
using Softhouse.SigaMobile.Management.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Web;
using System.Web.Mvc;
using Utils;

namespace Softhouse.SigaMobile.Management.Controllers
{
    [SessionTimeout]
    public class DashboardPreventaController : Controller
    {
        UsuarioBC _userBC = new UsuarioBC();
        InputBC _inputBC = new InputBC();
        OutputBC outputBC = new OutputBC();
        public decimal TotalVentas { get; set; }
        public List<IndicadorVentaResponse> VentasSucursal { get; set; }
        public bool WithoutApi { get; set; }
        public int IdEmpresa { get; set; }
        // GET: Usuarios
        public ActionResult Index(TableroModel tablero)
        {
            var indicadores = new List<IndicadorModel>();
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("INICIO " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
            var user = new UsuarioModel();
            if (Session["_user"] != null)
            {
                user = (UsuarioModel)Session["_user"];
                string baseUrl = user.UrlApi;
                WithoutApi = user.WithoutApi;
                if (WithoutApi) { baseUrl = AspNetUtils.GetSetting("URIWEBAPI"); }

                var empresa = (EmpresaModel)Session["_Empresa_"];
                IdEmpresa = empresa.Id;


                ViewBag.Sucursales = (IEnumerable<NumericValueSelectListItem>)Session["sucur"];
                if (ViewBag.Sucursales == null)
                {
                    ViewBag.Sucursales = GetSucursalesCombo(user.IdEmpresa, user.IsBackdoor || user.IsSuperUser);
                    Session["sucur"] = ViewBag.Sucursales;
                    sb.AppendLine("GetSucursalesCombo " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                }

                ViewBag.Clientes = (IEnumerable<NumericValueSelectListItem>)Session["Clientes"];
                if (ViewBag.Clientes == null)
                {
                    ViewBag.Clientes = GetClientesCombo(baseUrl);
                    Session["Clientes"] = ViewBag.Clientes;
                    sb.AppendLine("GetClientesCombo " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                }

                ViewBag.VendedoresPV = GetVendedoresCombo(baseUrl);
                Session["Vendedores"] = ViewBag.VendedoresPV;
                sb.AppendLine("GetVendedoresCombo " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));

                ViewBag.ZonasPV = GetZonasCombo(baseUrl);
                Session["Zonas"] = ViewBag.ZonasPV;
                sb.AppendLine("GetZonasCombo " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));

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
                        if (Security.TienePermiso(Security.Permisos.PedidosPorVendedor, user))
                        {
                            GetPedidosPorVendedor(tablero, baseUrl);
                            sb.AppendLine("GetPedidosPorVendedor " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                        }
                        if (Security.TienePermiso(Security.Permisos.RecibosPorVendedor, user))
                        {
                            GetRecibosPorVendedor(tablero, baseUrl);
                            sb.AppendLine("GetRecibosPorVendedor " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                        }
                        if (Security.TienePermiso(Security.Permisos.NoComprasPorVendedor, user))
                        {
                            GetNoComprasPorVendedor(tablero, baseUrl);
                            sb.AppendLine("GetNoComprasPorVendedor " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                        }
                        if (Security.TienePermiso(Security.Permisos.ValorizadoPedidosPorVendedor, user))
                        {
                            GetValorizadoPedidosPorVendedor(tablero, baseUrl);
                            sb.AppendLine("GetValorizadoPedidosPorVendedor " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                        }
                        if (Security.TienePermiso(Security.Permisos.ValorizadoRecibosPorVendedor, user))
                        {
                            GetValorizadoRecibosPorVendedor(tablero, baseUrl);
                            sb.AppendLine("GetValorizadoRecibosPorVendedor " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                        }
                        if (Security.TienePermiso(Security.Permisos.NoComprasPorMotivo, user))
                        {
                            GetNoComprasPorMotivo(tablero, baseUrl);
                            sb.AppendLine("GetNoComprasPorMotivo " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                        }
                        if (Security.TienePermiso(Security.Permisos.RecibosPorMedioPago, user))
                        {
                            GetRecibosPorMedioPago(tablero, baseUrl);
                            sb.AppendLine("GetRecibosPorMedioPago " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                        }

                        GetMasVendidosPreventa(tablero, baseUrl);
                        sb.AppendLine("GetMasVendidosPreventa " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));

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
            sb.AppendLine("FINAL " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
            //WriteLog(sb);
            return View(tablero);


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

                URL += "/0/0";//Por ahora /{isDirectSale}/{idWorkDay}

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
        private void GetMasVendidosPreventa(TableroModel tablero, string baseUrl, bool isValorizado = false)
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

                URL += "/0/0";//Por ahora /{isDirectSale}/{idWorkDay}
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
        private void GetNoComprasPorMotivo(TableroModel tablero, string baseUrl)
        {
            using (HttpClient client = new HttpClient())
            {
                string URL = baseUrl + "NoCompras/-/";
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
                URL += tablero.IdUsuario + "/";
                URL += tablero.IdEmpresa + "/0";
                URL += "/0/0";//Por ahora /{isDirectSale}/{idWorkDay}

                var responseTask = client.GetAsync(URL);
                responseTask.Wait();
                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<List<NoCompraModel>>();
                    readTask.Wait();
                    var responseJson = result.Content.ReadAsStringAsync();
                    var noCompras = readTask.Result;

                    if (tablero.Sucursales != null)
                    {
                        noCompras = noCompras.Where(x => tablero.Sucursales.Contains(x.IdSucursal)).ToList();
                    }

                    if (noCompras != null && noCompras.Count > 0)
                    {
                        var value = noCompras.Count();
                        var valueStr = AspNetUtils.ToStringDecimal(value, true, "es-AR", 2);
                        tablero.Indicadores.Add(new IndicadorModel
                        {
                            Tipcom = "NCM",
                            Title = "No Compras Por Motivo",
                            Count = noCompras.Count,
                            Value = value,
                            ValueStr = valueStr,
                            Order = 6,
                        }); ;
                    }

                    if (noCompras.Count > 0)
                    {
                        if (tablero.Indicadores.Count > 0)
                        {
                            IEnumerable<IGrouping<int, NoCompraModel>> listxsuc;
                            listxsuc = noCompras.GroupBy(x => x.IdMotivo);

                            List<TotalesModel> totales = new List<TotalesModel>();
                            foreach (var suc in listxsuc)
                            {
                                var total = new TotalesModel();
                                total.IdValor = suc.Key;
                                total.Valor = noCompras.Count(x => x.IdMotivo == suc.Key);
                                total.Count = noCompras.Count(x => x.IdMotivo == suc.Key);

                                if (total.Count == 0)
                                    continue;
                                total.Valorstr = AspNetUtils.ToStringDecimal(total.Valor, true, "es-AR", 2);
                                try
                                {
                                    var nombreValor = suc.ElementAt(0).NombreMotivo;
                                    total.NombreValor = nombreValor.Trim().PadRight(21, ' ');
                                    if (nombreValor.Trim().Length > 18)
                                        total.NombreAbreviadoValor = nombreValor.Trim().Substring(0, 18) + "...";
                                    else
                                        total.NombreAbreviadoValor = nombreValor;



                                    //total.Child = GetTareasCumplidasPorUsuario(suc.Where(x => x.Estado != Enums.EstadoTareaUsuario.Pendiente).OrderBy(x => x.Descripcion).ToList(), tablero);
                                    total.Child = GetNoCompraPorMotivo(suc.OrderBy(x => x.Id).OrderBy(x => x.NombreMotivo).ToList(), tablero);
                                    totales.Add(total);
                                }
                                catch
                                {
                                }

                            }

                            SetParticipacion(totales, noCompras.Count);

                            var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == "No Compras Por Motivo");
                            indicador.Totales = totales;
                        }
                    }

                }
            }
        }
        private List<TotalesModel> GetNoCompraPorMotivo(List<NoCompraModel> noCompraModels, TableroModel tablero)
        {
            List<TotalesModel> totales = new List<TotalesModel>();
            var vendedores = (IEnumerable<NumericValueSelectListItem>)Session["Vendedores"];
            foreach (var vta in noCompraModels)
            {
                var total = new TotalesModel();
                total.IdValor = vta.IdMotivo;
                total.NombreValor = vta.NombreMotivo;
                var vendedor = vendedores.FirstOrDefault(x => x.Value == Convert.ToInt32(vta.NroVendedor)).Text;
                total.NombreTotalGral = vendedor;
                total.TotalGralStr = vta.NombreCliente;
                total.Valorstr = vta.FechaMotivo.Value.ToString("dd/MM/yyyy");
                total.NombreAbreviadoValor = vta.Nota;
                totales.Add(total);

            }

            return totales;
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
        private void GetNoComprasPorVendedor(TableroModel tablero, string baseUrl)
        {
            using (HttpClient client = new HttpClient())
            {
                string URL = baseUrl + "NoCompras/-/";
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
                URL += tablero.IdUsuario + "/";
                URL += tablero.IdEmpresa + "/0";
                URL += "/0/0";//Por ahora /{isDirectSale}/{idWorkDay}

                var responseTask = client.GetAsync(URL);
                responseTask.Wait();
                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<List<NoCompraModel>>();
                    readTask.Wait();
                    var responseJson = result.Content.ReadAsStringAsync();
                    var notBuys = readTask.Result;

                    if (tablero.Sucursales != null)
                    {
                        notBuys = notBuys.Where(x => tablero.Sucursales.Contains(x.IdSucursal)).ToList();
                    }
                    if (notBuys != null && notBuys.Count > 0)
                    {

                        var value = notBuys.Count();
                        var valueStr = AspNetUtils.ToStringDecimal(value, true, "es-AR", 2);
                        tablero.Indicadores.Add(new IndicadorModel
                        {
                            Tipcom = "NCV",
                            Title = "No Compras Por Vendedor",
                            Count = notBuys.Count,
                            Value = value,
                            ValueStr = valueStr,
                            Order = 3,
                            HeaderSupport = true,
                            ListData = GetListData(notBuys)
                        });
                    }

                    if (notBuys.Count > 0)
                    {
                        if (tablero.Indicadores.Count > 0)
                        {
                            IEnumerable<IGrouping<string, NoCompraModel>> listxsuc;
                            listxsuc = notBuys.GroupBy(x => x.NroVendedor);

                            List<TotalesModel> totales = new List<TotalesModel>();
                            var vendedores = (IEnumerable<NumericValueSelectListItem>)Session["Vendedores"];

                            foreach (var suc in listxsuc)
                            {
                                var total = new TotalesModel();
                                total.IdValor = Convert.ToInt32(suc.Key);                             total.Valor = suc.ToList().Count();
                                total.Count = suc.ToList().Count();

                                if (total.Count == 0)
                                    continue;
                                total.Valorstr = AspNetUtils.ToStringDecimal(total.Valor, true, "es-AR", 2);
                                try
                                {
                                    var nombreValor = vendedores.FirstOrDefault(x => x.Value == total.IdValor).Text; ;
                                    total.NombreValor = nombreValor.Trim().PadRight(21, ' ');
                                    if (nombreValor.Trim().Length > 18)
                                        total.NombreAbreviadoValor = nombreValor.Trim().Substring(0, 18) + "...";
                                    else
                                        total.NombreAbreviadoValor = nombreValor;



                                    total.Child = GetNoCompraPorVendedor(suc.OrderBy(x => x.Id).OrderBy(x => x.NombreUsuario).ToList(), tablero);
                                    totales.Add(total);
                                }
                                catch
                                {
                                }

                            }

                            SetParticipacion(totales, notBuys.Count);

                            var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == "No Compras Por Vendedor");
                            indicador.Totales = totales;
                        }
                    }

                }



            }
        }

        private List<TotalesModel> GetNoCompraPorVendedor(List<NoCompraModel> noCompraModels, TableroModel tablero)
        {
            List<TotalesModel> totales = new List<TotalesModel>();
            var vendedores = (IEnumerable<NumericValueSelectListItem>)Session["Vendedores"];
            foreach (var vta in noCompraModels)
            {
                var total = new TotalesModel();
                total.IdValor = Convert.ToInt32(vta.NroVendedor);// vta.IdUsuario;
                var nombreValor = vendedores.FirstOrDefault(x => x.Value == total.IdValor).Text;
                total.NombreValor = nombreValor;// vta.NombreUsuario;
                total.NombreTotalGral = vta.NombreMotivo;
                total.TotalGralStr = vta.NombreCliente;
                total.Valorstr = vta.FechaMotivo.Value.ToString("dd/MM/yyyy");
                total.NombreAbreviadoValor = vta.Nota;
                totales.Add(total);

            }

            return totales;
        }

        private List<DetalleIndicadorModel> GetListData(List<NoCompraModel> notBuys)
        {
            var listData = new List<DetalleIndicadorModel>();
            listData.Add(new DetalleIndicadorModel
            {
                Items = new List<string> { "Fecha", "Motivo", "Comentario", "Vendedor", "Cliente" }
            });
            var notBuysOrder = notBuys.OrderBy(x => x.Id).ToList();
            var vendedores = (IEnumerable<NumericValueSelectListItem>)Session["Vendedores"];
            foreach (var notBuy in notBuysOrder)
            {
                var vendedor = vendedores.FirstOrDefault(x => x.Value == Convert.ToInt32(notBuy.NroVendedor)).Text; //notBuy.NombreUsuario;
                var nota = "";
                if (!string.IsNullOrEmpty(notBuy.Nota))
                {
                    nota = notBuy.Nota.Trim();
                }
                var fecha = notBuy.FechaMotivo.Value.ToString("dd/MM/yyyy");

                listData.Add(new DetalleIndicadorModel
                {
                    Items = new List<string> { fecha, notBuy.NombreMotivo
                    , nota, vendedor
                        ,notBuy.NombreCliente}
                });
            }
            listData.Add(new DetalleIndicadorModel
            {
                Items = new List<string> { "right", "left", "left", "left", "left" }
            });
            listData[0].Tipo = "NCV";

            return listData;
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

                URL += "/0/0";//Por ahora /{isDirectSale}/{idWorkDay}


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
                URL += (!string.IsNullOrEmpty(tablero.FiltroPreventa.IdVendedor.ToString()) ? tablero.FiltroPreventa.IdVendedor.ToString() : "0") + "/0/";
                URL += tablero.IdUsuario + "/";
                URL += tablero.IdEmpresa + "/0";

                URL += "/0/0";//Por ahora /{isDirectSale}/{idWorkDay}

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
                            , cantidad.ToString()}
                        });

                        count += cantidad;
                    }

                }

                listData.Add(new DetalleIndicadorModel
                {
                    Items = new List<string> { "right", "left", "right" }
                });

                listData[0].Cantidad = count.ToString();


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
        private static void WriteLog(StringBuilder sb)
        {
            if (System.Diagnostics.Debugger.IsAttached || AspNetUtils.GetSetting("developer") == "1")
            {
                string path = AspNetUtils.GetSetting("PATH_RESOURCES");
                string patronBusqueda = "DashBoard_Performance_*.txt";
                UtilBC.DeleteFileLog(path, patronBusqueda);
                var filename = path + "DashBoard_Performance_" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".txt";

                UtilDAC.WriteAllText(filename, sb.ToString());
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
        [HttpGet]//se usa
        public ActionResult GetDetalleNoComprasPorMotivo(string title, int codmot)
        {
            Session["codmot"] = codmot;
            Session["title"] = title;
            var listData = new List<DetalleIndicadorModel>();
            listData.Add(new DetalleIndicadorModel
            {
                Items = new List<string> { "Fecha", "Vendedor", "Comentario", "Cliente" }
            });
            if (Session["Tablero"] != null)
            {
                TableroModel tablero = (TableroModel)Session["Tablero"];
                var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == title);
                if (indicador != null)
                {
                    if (indicador.Totales != null)
                    {
                        var NoCompras = indicador.Totales.FirstOrDefault(x => x.IdValor == codmot).Child;
                        foreach (var notBuy in NoCompras)
                        {
                            var nota = "";
                            if (!string.IsNullOrEmpty(notBuy.NombreAbreviadoValor))
                            {
                                nota = notBuy.NombreAbreviadoValor.ToUpper().Trim();
                            }
                            listData.Add(new DetalleIndicadorModel
                            {
                                Items = new List<string> { notBuy.Valorstr
                                , notBuy.NombreTotalGral.ToUpper().Trim()
                                , nota
                                , notBuy.TotalGralStr.ToUpper().Trim() }
                            });

                        }
                        listData.Add(new DetalleIndicadorModel
                        {
                            Items = new List<string> { "right", "left", "left", "left" }
                        });
                        listData[0].Tipo = indicador.Tipcom;

                    }
                }
            }

            return PartialView("Detalle", listData);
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

        [HttpGet]//se usa
        public ActionResult GetDetalleNoComprasPorVendedor(string title, int codusu)
        {
            Session["codusu"] = codusu;
            Session["title"] = title;
            var listData = new List<DetalleIndicadorModel>();
            listData.Add(new DetalleIndicadorModel
            {
                Items = new List<string> { "Fecha", "Motivo", "Comentario", "Cliente" }
            });
            if (Session["Tablero"] != null)
            {
                TableroModel tablero = (TableroModel)Session["Tablero"];
                var indicador = tablero.Indicadores.FirstOrDefault(x => x.Title == title);
                if (indicador != null)
                {
                    if (indicador.Totales != null)
                    {
                        var NoCompras = indicador.Totales.FirstOrDefault(x => x.IdValor == codusu).Child;
                        foreach (var notBuy in NoCompras)
                        {
                            var nota = "";
                            if (!string.IsNullOrEmpty(notBuy.NombreAbreviadoValor))
                            {
                                nota = notBuy.NombreAbreviadoValor.ToUpper().Trim();
                            }
                            listData.Add(new DetalleIndicadorModel
                            {
                                Items = new List<string> { notBuy.Valorstr
                                , notBuy.NombreTotalGral.ToUpper().Trim()
                                , nota, notBuy.TotalGralStr.ToUpper().Trim() }
                            });

                        }
                        listData.Add(new DetalleIndicadorModel
                        {
                            Items = new List<string> { "right", "left", "left", "left" }
                        });
                        listData[0].Tipo = indicador.Tipcom;

                    }
                }
            }

            return PartialView("Detalle", listData);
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
                using (var client = new HttpClient())
                {
                    var responseTask = client.GetAsync(URL);
                    responseTask.Wait();

                    var result = responseTask.Result;
                    if (result.IsSuccessStatusCode)
                    {
                        var readTask = result.Content.ReadAsStringAsync();
                        readTask.Wait();
                        var responseJson = readTask.Result;
                        var lstDepositos = UtilUI.Deserialize<List<VendedorModel>>(responseJson, true);

                        vendedores = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Vendedor",
                        Value = 0
                    }
                    };

                        lstDepositos.ForEach(x =>
                        {
                            vendedores.Add(new NumericValueSelectListItem
                            {
                                Text = x.NombreVendedor,
                                Value = Convert.ToInt32(x.CodigoVendedor)
                            }); ;
                        });
                    }
                    else //web api sent error response 
                    {
                        //Podría darse mayor detalle del error..

                        vendedores = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Vendedor",
                        Value = 0
                    }
                };

                        ModelState.AddModelError(string.Empty, "Error obteniendo Empresas. Contáctese con el administrador.");
                    }
                }

            }
            return vendedores;

        }
        private IEnumerable<NumericValueSelectListItem> GetClientesCombo(string urlApi)
        {
            List<NumericValueSelectListItem> clientes = new List<NumericValueSelectListItem>();
            var URL = urlApi + "GetClientesCombo/-/-/-/-";
            if (WithoutApi)
            {
                URL = urlApi + "clientesCombo/-/0/0/0/" + IdEmpresa;
            }
            using (var client = new HttpClient())
            {

                var responseTask = client.GetAsync(URL);
                responseTask.Wait();

                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsStringAsync();
                    readTask.Wait();
                    var responseJson = readTask.Result;
                    clientes = UtilUI.Deserialize<List<NumericValueSelectListItem>>(responseJson, true);
                }
                else //web api sent error response 
                {
                    //Podría darse mayor detalle del error..

                    clientes = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Vendedor",
                        Value = 0
                    }
                };

                    ModelState.AddModelError(string.Empty, "Error obteniendo Empresas. Contáctese con el administrador.");
                }
            }

            return clientes;
        }
        private IEnumerable<NumericValueSelectListItem> GetZonasCombo(string urlApi)
        {
            List<NumericValueSelectListItem> zonas = new List<NumericValueSelectListItem>();

            zonas = (List<NumericValueSelectListItem>)Session["Zonas"];

            if (zonas == null)
            {
                var URL = urlApi + "GetAllZonas";
                if (WithoutApi)
                {
                    URL = urlApi + "zonas/-/0/" + IdEmpresa;
                }
                using (var client = new HttpClient())
                {
                    try
                    {
                        var responseTask = client.GetAsync(URL);
                        responseTask.Wait();

                        var result = responseTask.Result;
                        if (result.IsSuccessStatusCode)
                        {
                            var readTask = result.Content.ReadAsStringAsync();
                            readTask.Wait();
                            var responseJson = readTask.Result;
                            var lstDepositos = UtilUI.Deserialize<List<Zona>>(responseJson, true);

                            //var readTask = result.Content.ReadAsAsync<List<DepositoModel>>();
                            //readTask.Wait();
                            //var lstDepositos = readTask.Result;

                            zonas = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = "Seleccione Zona",
                        Value = 0
                    }
                    };

                            lstDepositos.ForEach(x =>
                            {
                                zonas.Add(new NumericValueSelectListItem
                                {
                                    Text = x.NombreZona,
                                    Value = Convert.ToInt32(x.CodigoZona)
                                }); ;
                            });
                        }
                        else //web api sent error response 
                        {
                            zonas = new List<NumericValueSelectListItem> {
                        new NumericValueSelectListItem(){
                            Text = "Seleccione Zona",
                            Value = 0
                                }
                            };
                        }

                    }
                    catch (SocketException se)
                    {
                        zonas = ExceptionHelper(se.Message, "Zonas");
                    }
                    catch (WebException ex)
                    {
                        zonas = ExceptionHelper(ex.Message, "Zonas");
                    }
                    catch (Exception ge)
                    {
                        zonas = ExceptionHelper(ge.Message, "Zonas");
                    }
                }

            }
            return zonas;
        }
        private List<NumericValueSelectListItem> ExceptionHelper(string message, string entityName)
        {
            List<NumericValueSelectListItem> lst = new List<NumericValueSelectListItem> {
                    new NumericValueSelectListItem(){
                        Text = "Seleccione "+entityName,
                        Value = 0
                     }
                    };
            ModelState.AddModelError(string.Empty, "Error obteniendo " + entityName + "." + Environment.NewLine + message + Environment.NewLine + " Contáctese con el administrador.");
            return lst;
        }
    }
}