using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using kiosco;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Kiosco_Pruebas
{
    [TestClass]
    public class RetirosServiceTests
    {
        private RetirosService service;

        [TestInitialize]
        public void Setup()
        {
            service = new RetirosService();
        }

        [TestMethod]
        public void CalcularMontoCaja_DeberiaSerCorrecto()
        {
            decimal resultado = service.CalcularMontoCaja(1000, 500, 200, 300);
            Assert.AreEqual(1400, resultado);
        }

        [TestMethod]
        public void ValidarCampos_DeberiaRetornarTrue_CuandoCamposCompletos()
        {
            bool valido = service.ValidarCampos("100", "Retiro diario");
            Assert.IsTrue(valido);
        }

        [TestMethod]
        public void ValidarCampos_DeberiaRetornarFalse_SiHayCampoVacio()
        {
            bool valido = service.ValidarCampos("", "Motivo");
            Assert.IsFalse(valido);
        }

        [TestMethod]
        public void EsMontoValido_DeberiaRetornarTrue_ConNumeroValido()
        {
            bool valido = service.EsMontoValido("123.45");
            Assert.IsTrue(valido);
        }

        [TestMethod]
        public void EsMontoValido_DeberiaRetornarFalse_ConTexto()
        {
            bool valido = service.EsMontoValido("abc");
            Assert.IsFalse(valido);
        }

        [TestMethod]
        public void TieneSaldoSuficiente_DeberiaRetornarTrue_SiAlcanza()
        {
            bool resultado = service.TieneSaldoSuficiente(100, 200);
            Assert.IsTrue(resultado);
        }

        [TestMethod]
        public void TieneSaldoSuficiente_DeberiaRetornarFalse_SiNoAlcanza()
        {
            bool resultado = service.TieneSaldoSuficiente(500, 300);
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void ObtenerTotalRetiros_DeberiaSumarCorrectamente()
        {
            DataTable dt = service.CrearTablaEjemplo();
            decimal total = service.ObtenerTotalRetiros(dt);
            Assert.AreEqual(150, total);
        }

        [TestMethod]
        public void ValidarUsuario_DeberiaRetornarFalse_SiEsVacio()
        {
            bool resultado = service.ValidarUsuario("");
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void FormatearMoneda_DeberiaRetornarFormatoCorrecto()
        {
            string resultado = service.FormatearMoneda(123.45m);
            Assert.IsTrue(resultado.Contains("123,45") || resultado.Contains("123.45"));
        }
    }
}
