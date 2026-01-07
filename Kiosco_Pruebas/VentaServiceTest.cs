using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using kiosco;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Kiosco_Pruebas
{
    [TestClass]
    public class VentaServiceTests
    {
        private VentaService venta;

        [TestInitialize]
        public void Setup()
        {
            venta = new VentaService();
        }

        [TestMethod]
        public void CalcularSubtotal_ValoresValidos()
        {
            var result = venta.CalcularSubtotal(2, 50);
            Assert.AreEqual(100, result);
        }

        [TestMethod]
        public void CalcularSubtotal_CantidadNegativa_DebeLanzarExcepcion()
        {
            Assert.ThrowsException<ArgumentException>(() => venta.CalcularSubtotal(-1, 50));
        }

        [TestMethod]
        public void CalcularSubtotal_PrecioNegativo_DebeLanzarExcepcion()
        {
            Assert.ThrowsException<ArgumentException>(() => venta.CalcularSubtotal(2, -10));
        }

        [TestMethod]
        public void CalcularTotal_ListaVacia_DebeDevolverCero()
        {
            var result = venta.CalcularTotal(new List<decimal>());
            Assert.AreEqual(0, result);
        }

        [TestMethod]
        public void CalcularTotal_SubtotalesValidos()
        {
            var result = venta.CalcularTotal(new List<decimal> { 100, 50, 50 });
            Assert.AreEqual(200, result);
        }

        [TestMethod]
        public void CalcularTotal_SubtotalNegativo_DebeLanzarExcepcion()
        {
            Assert.ThrowsException<ArgumentException>(() => venta.CalcularTotal(new List<decimal> { -100 }));
        }

        [TestMethod]
        public void CalcularVuelto_EfectivoCorrecto()
        {
            var result = venta.CalcularVuelto(100, 150, "Efectivo");
            Assert.IsTrue(result.Contains("VUELTO"));
        }

        [TestMethod]
        public void CalcularVuelto_PagoInsuficiente()
        {
            var result = venta.CalcularVuelto(200, 100, "Efectivo");
            Assert.AreEqual("Pago insuficiente", result);
        }

        [TestMethod]
        public void CalcularVuelto_MetodoNoEfectivo_DebeEstarVacio()
        {
            var result = venta.CalcularVuelto(100, 200, "Tarjeta");
            Assert.AreEqual("", result);
        }

        [TestMethod]
        public void ValidarStock_Suficiente()
        {
            Assert.IsTrue(venta.ValidarStock(3, 5));
        }

        [TestMethod]
        public void ValidarStock_SinStock()
        {
            Assert.IsFalse(venta.ValidarStock(10, 5));
        }

        [TestMethod]
        public void ValidarStock_CeroInvalido()
        {
            Assert.IsFalse(venta.ValidarStock(0, 5));
        }

        [TestMethod]
        public void ValidarConfirmacionVenta_SinFilas()
        {
            var result = venta.ValidarConfirmacionVenta(0, 1, 1, 100);
            Assert.AreEqual("Debe agregar al menos un producto.", result);
        }

        [TestMethod]
        public void ValidarConfirmacionVenta_SinCliente()
        {
            var result = venta.ValidarConfirmacionVenta(1, 0, 1, 100);
            Assert.AreEqual("Seleccione un cliente.", result);
        }

        [TestMethod]
        public void ValidarConfirmacionVenta_SinUsuario()
        {
            var result = venta.ValidarConfirmacionVenta(1, 1, 0, 100);
            Assert.AreEqual("Error de sesión.", result);
        }

        [TestMethod]
        public void ValidarConfirmacionVenta_TotalCero()
        {
            var result = venta.ValidarConfirmacionVenta(1, 1, 1, 0);
            Assert.AreEqual("Total no válido.", result);
        }

        [TestMethod]
        public void ValidarConfirmacionVenta_Valida()
        {
            var result = venta.ValidarConfirmacionVenta(1, 1, 1, 100);
            Assert.AreEqual("OK", result);
        }

        [TestMethod]
        public void ObtenerEstado_CuentaCorriente()
        {
            var result = venta.ObtenerEstadoPorMetodoPago("Cuenta Corriente");
            Assert.AreEqual("pendiente", result);
        }

        [TestMethod]
        public void ObtenerEstado_Efectivo()
        {
            var result = venta.ObtenerEstadoPorMetodoPago("Efectivo");
            Assert.AreEqual("cancelado", result);
        }

        [TestMethod]
        public void CalcularNuevoStock_Valido()
        {
            var result = venta.CalcularNuevoStock(10, 3);
            Assert.AreEqual(7, result);
        }

        [TestMethod]
        public void CalcularNuevoStock_SinStock_DebeLanzarExcepcion()
        {
            Assert.ThrowsException<InvalidOperationException>(() => venta.CalcularNuevoStock(2, 5));
        }
    }
}
