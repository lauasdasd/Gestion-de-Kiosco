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
    public class ProductoServiceTests
    {
        private ProductoService service;

        [TestInitialize]
        public void Setup()
        {
            service = new ProductoService();
        }

        [TestMethod]
        public void ValidarCamposBasicos_DatosCorrectos_DeberiaRetornarTrue()
        {
            bool result = service.ValidarCamposBasicos("Coca", "10", new object(), new object());
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void ValidarCamposBasicos_NombreVacio_DeberiaRetornarFalse()
        {
            bool result = service.ValidarCamposBasicos("", "10", new object(), new object());
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void CalcularPrecioConIVA_21Porciento_DeberiaRetornarCorrecto()
        {
            decimal result = service.CalcularPrecioConIVA(100, 21);
            Assert.AreEqual(121, result);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CalcularPrecioConIVA_Negativo_DeberiaLanzarExcepcion()
        {
            service.CalcularPrecioConIVA(-100, 21);
        }

        [TestMethod]
        public void CalcularStockFinal_EntradaYSalida_DeberiaSerCorrecto()
        {
            int result = service.CalcularStockFinal(10, 5, 3);
            Assert.AreEqual(12, result);
        }

        [TestMethod]
        public void EsCodigoBarraValido_CodigoDe12_DeberiaSerValido()
        {
            bool result = service.EsCodigoBarraValido("123456789012");
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void FormatearPrecio_DeberiaDevolverFormatoMoneda()
        {
            string result = service.FormatearPrecio(123.45m);
            Assert.IsTrue(result.Contains("123"));
        }

        [TestMethod]
        public void ValidarStockDisponible_StockMayor_DeberiaRetornarTrue()
        {
            bool result = service.ValidarStockDisponible(10, 5);
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void AplicarDescuento_10Porciento_DeberiaRetornar90()
        {
            decimal result = service.AplicarDescuento(100, 10);
            Assert.AreEqual(90, result);
        }

        [TestMethod]
        public void NormalizarNombre_DeberiaConvertirAMayusculas()
        {
            string result = service.NormalizarNombre("  coca cola ");
            Assert.AreEqual("COCA COLA", result);
        }
    }
}
