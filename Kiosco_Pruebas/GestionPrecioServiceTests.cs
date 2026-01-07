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
    public class GestionPrecioServiceTests
    {
        private GestionPrecioService service;

        [TestInitialize]
        public void Setup()
        {
            service = new GestionPrecioService();
        }

        [TestMethod]
        public void CalcularNuevoPrecio_DeberiaAumentarCorrectamente()
        {
            decimal resultado = service.CalcularNuevoPrecio(100, 10);
            Assert.AreEqual(110m, resultado);
        }

        [TestMethod]
        public void CalcularNuevoPrecio_DeberiaReducirCorrectamente()
        {
            decimal resultado = service.CalcularNuevoPrecio(100, -20);
            Assert.AreEqual(80m, resultado);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CalcularNuevoPrecio_DeberiaLanzarExcepcion_PrecioNegativo()
        {
            service.CalcularNuevoPrecio(-50, 10);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CalcularNuevoPrecio_DeberiaLanzarExcepcion_PorcentajeInvalido()
        {
            service.CalcularNuevoPrecio(100, -150);
        }

        [TestMethod]
        public void FormatearPorcentaje_DeberiaRetornarTextoCorrecto()
        {
            string resultado = service.FormatearPorcentaje(12.35m);
            Assert.AreEqual("12.35%", resultado);
        }

        [TestMethod]
        public void CalcularVariacion_DeberiaRetornarPorcentajeCorrecto()
        {
            decimal resultado = service.CalcularVariacion(100, 120);
            Assert.AreEqual(20m, resultado);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CalcularVariacion_DeberiaLanzarExcepcion_SiPrecioAnteriorEsCero()
        {
            service.CalcularVariacion(0, 120);
        }

        [TestMethod]
        public void AplicarDescuento_DeberiaReducirPrecioCorrectamente()
        {
            decimal resultado = service.AplicarDescuento(200, 25);
            Assert.AreEqual(150m, resultado);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void AplicarDescuento_DeberiaLanzarExcepcion_DescuentoInvalido()
        {
            service.AplicarDescuento(100, 150);
        }

        [TestMethod]
        public void AplicarDescuento_DeberiaFuncionarConCero()
        {
            decimal resultado = service.AplicarDescuento(100, 0);
            Assert.AreEqual(100m, resultado);
        }
    }
}
