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
    public class CierreCajaServiceTests
    {
        private CierreCajaService service;

        [TestInitialize]
        public void Setup()
        {
            service = new CierreCajaService();
        }

        [TestMethod]
        public void CalcularTotalEsperado_DeberiaSerCorrecto()
        {
            double resultado = service.CalcularTotalEsperado(1000, 500, 200, 100);
            Assert.AreEqual(1600, resultado);
        }

        [TestMethod]
        public void CalcularDiferencia_DeberiaSerCorrecto()
        {
            double resultado = service.CalcularDiferencia(1500, 1600);
            Assert.AreEqual(100, resultado);
        }

        [TestMethod]
        public void ValidarCampos_DeberiaRetornarTrue_SiValoresNoNulos()
        {
            bool resultado = service.ValidarCampos(1000, 1200);
            Assert.IsTrue(resultado);
        }

        [TestMethod]
        public void ValidarCampos_DeberiaRetornarFalse_SiHayNulos()
        {
            bool resultado = service.ValidarCampos(null, 1200);
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void PuedeCerrarCaja_DeberiaRetornarTrue_SiCierrePosterior()
        {
            bool resultado = service.PuedeCerrarCaja(DateTime.Now.AddHours(-2), DateTime.Now);
            Assert.IsTrue(resultado);
        }

        [TestMethod]
        public void CajaYaCerrada_DeberiaRetornarTrue_SiEstadoCerrada()
        {
            Assert.IsTrue(service.CajaYaCerrada("Cerrada"));
        }

        [TestMethod]
        public void CajaAbierta_DeberiaRetornarTrue_SiEstadoAbierta()
        {
            Assert.IsTrue(service.CajaAbierta("Abierta"));
        }

        [TestMethod]
        public void CalcularTotalVentas_DeberiaSumarTodosLosMetodos()
        {
            double total = service.CalcularTotalVentas(500, 300, 200);
            Assert.AreEqual(1000, total);
        }

        [TestMethod]
        public void RedondearDosDecimales_DeberiaRedondearCorrectamente()
        {
            double valor = service.RedondearDosDecimales(123.4567);
            Assert.AreEqual(123.46, valor);
        }

        [TestMethod]
        public void ObtenerEstadoCaja_DeberiaRetornarEquilibrada()
        {
            string estado = service.ObtenerEstadoCaja(0);
            Assert.AreEqual("Equilibrada", estado);
        }
    }
}
