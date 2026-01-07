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
    public class CuentaCorrienteServiceTests
    {
        private CuentaCorrienteService service;

        [TestInitialize]
        public void Setup()
        {
            service = new CuentaCorrienteService();
        }

        [TestMethod]
        public void CalcularSaldo_DeberiaRetornarSaldoPositivo()
        {
            decimal resultado = service.CalcularSaldo(100m, 150m);
            Assert.AreEqual(50m, resultado);
        }

        [TestMethod]
        public void CalcularSaldo_DeberiaRetornarSaldoNegativo()
        {
            decimal resultado = service.CalcularSaldo(200m, 150m);
            Assert.AreEqual(-50m, resultado);
        }

        [TestMethod]
        public void ValidarMonto_DeberiaRetornarTrueSiNumeroValido()
        {
            bool resultado = service.ValidarMonto("250");
            Assert.IsTrue(resultado);
        }

        [TestMethod]
        public void ValidarMonto_DeberiaRetornarFalseSiTextoNoNumero()
        {
            bool resultado = service.ValidarMonto("abc");
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void ObtenerEstado_DeberiaRetornarAFavor()
        {
            string estado = service.ObtenerEstado(100);
            Assert.AreEqual("A favor del cliente", estado);
        }

        [TestMethod]
        public void ObtenerEstado_DeberiaRetornarDebeDinero()
        {
            string estado = service.ObtenerEstado(-50);
            Assert.AreEqual("Debe dinero", estado);
        }

        [TestMethod]
        public void ObtenerEstado_DeberiaRetornarEquilibrio()
        {
            string estado = service.ObtenerEstado(0);
            Assert.AreEqual("Cuenta en equilibrio", estado);
        }

        [TestMethod]
        public void AplicarPago_DeberiaSumarAlSaldo()
        {
            decimal nuevoSaldo = service.AplicarPago(100, 50);
            Assert.AreEqual(150m, nuevoSaldo);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void AplicarPago_NoDeberiaPermitirPagoNegativo()
        {
            service.AplicarPago(100, -10);
        }

        [TestMethod]
        public void RegistrarCompra_DeberiaRestarDelSaldo()
        {
            decimal nuevoSaldo = service.RegistrarCompra(200, 50);
            Assert.AreEqual(150m, nuevoSaldo);
        }
    }
}
