using Softhouse.SigaMobile.Management.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace Softhouse.SigaMobile.Management
{
    public static class Security
    {
        public enum Permisos
        {
            VentaPorDepartamento = 14,
            VentaPorMediodePago = 15,
            VentaPorSucursal = 16,
            CobranzaPorMediodePago = 17,
            CuponesPorTarjetasCreditoDebito = 18,
            VentaPorVendedor = 19,
            VentaPorMarca = 20,
            SaldoClientes = 21,
            SaldoProveedores = 22,
            RemitosInternosRecibidos = 23,
            RemitosInternosPendientes = 24,
            RequerimientosInternosRealizados = 25,
            RequerimientosInternosPendientes = 26,
            RecepcionesMercaderias = 27,
            DevolucionesMercaderias = 28,
            InventariosStock = 29,
            OrdenesCompraRecepcionadas = 30,
            OrdenesCompraEfectuadas = 31,
            EtiquetasGondola = 32,
            ValorizadoStock = 33,
            ObjetivosPorSucursal = 34,
            TareasCumplidas = 35,
            PagosPorMedioPago = 36,
            GenerarPedido = 37,
            GenerarCobranza = 38,
            GenerarNoCompra = 39,
            ConsultarClientes = 40,
            PedidosPorVendedor = 41,
            RecibosPorVendedor = 42,
            NoComprasPorVendedor = 43,
            ValorizadoPedidosPorVendedor = 44,
            ValorizadoRecibosPorVendedor = 45,
            NoComprasPorMotivo = 46,
            RecibosPorMedioPago = 47,
            Preventa=48,
            ModificarDestinoPedido = 49,
            GenerarPedidoVtaDirecta = 50,
            GenerarCobranzaVtaDirecta = 51,
            ConsultarClientesVtaDirecta = 52,
            AsignarMultizona=53,
            PermiteRealizarDescuentosVtaDirecta = 54,
            VentaDirecta = 55,
            VentaPorCajero = 56,
            PermiteModificarListaPedido = 57,
            CierresZFaltantes = 58,
            PermiteAplicarRecargosPreventa = 59,
            GenerarNoCompraVtaDirecta = 60,
            PermiteRealizarDescuentosPreventa = 62,
            PermiteAplicarRecargosVtaDirecta = 63,
            PermitirReenviarEntrega=64,
            PermitirVisualizarVendedores=65,
            PermiteModificarPrecioPreventa = 66,
            PermiteModificarPrecioVtaDirecta = 67,
            PermiteVisualizarVentaPorProveedor = 68,
            PermiteVisualizarSobrantesInternos = 69,
            PermiteVisualizarFaltantesInternos = 70,
            PermiteVisualizarAjustesDeStock = 71,
            PermitirVisualizarUbicacionCliente = 74
        }

        public static bool TienePermiso(Permisos accion, UsuarioModel user)
        {

            if (user.IsBackdoor)
                return true;
            if (user.Permisos == null && (user == null || user.Id == 0))
                return true;
            if (user.Permisos == null)
                return false;

            bool returnValue = user.Permisos.ToList().Exists(x => x.IdPermiso == (int)accion);
            return returnValue;
        }
        public static bool TienePermiso(int accion, UsuarioModel user)
        {

            if (user.IsBackdoor)
                return true;
            if (user.Permisos == null && (user == null || user.Id == 0))
                return true;
            if (user.Permisos == null)
                return false;

            bool returnValue = user.Permisos.ToList().Exists(x => x.IdPermiso == accion);
            return returnValue;
        }
    }
}
