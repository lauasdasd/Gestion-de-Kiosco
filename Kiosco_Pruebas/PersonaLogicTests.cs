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
    public class PersonaLogicTests
    {
        private PersonaLogic logic;

        [TestInitialize]
        public void Setup()
        {
            logic = new PersonaLogic();
        }

        [TestMethod]
        public void ValidarDatos_CamposCompletosDevuelveTrue()
        {
            bool resultado = logic.ValidarDatos("Juan", "123456");
            Assert.IsTrue(resultado);
        }

        [TestMethod]
        public void ValidarDatos_NombreVacioDevuelveFalse()
        {
            bool resultado = logic.ValidarDatos("", "123456");
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void ValidarDatos_DocumentoVacioDevuelveFalse()
        {
            bool resultado = logic.ValidarDatos("Juan", "");
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void GenerarQueryInsertar_ContienePalabraINSERT()
        {
            string query = logic.GenerarQueryInsertar();
            StringAssert.Contains(query, "INSERT INTO persona");
        }

        [TestMethod]
        public void GenerarQueryActualizar_ContienePalabraUPDATE()
        {
            string query = logic.GenerarQueryActualizar();
            StringAssert.Contains(query, "UPDATE persona SET");
        }

        [TestMethod]
        public void GenerarQueryEliminar_ContieneDELETE()
        {
            string query = logic.GenerarQueryEliminar();
            StringAssert.Contains(query, "DELETE FROM persona");
        }

        [TestMethod]
        public void TieneRolesMarcados_CuandoNingunoDevuelveFalse()
        {
            bool resultado = logic.TieneRolesMarcados(false, false, false);
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void TieneRolesMarcados_CuandoUnoDevuelveTrue()
        {
            bool resultado = logic.TieneRolesMarcados(true, false, false);
            Assert.IsTrue(resultado);
        }

        [TestMethod]
        public void EsEmailValido_CorreoCorrectoDevuelveTrue()
        {
            bool resultado = logic.EsEmailValido("test@correo.com");
            Assert.IsTrue(resultado);
        }

        [TestMethod]
        public void NormalizarTexto_DevuelveMayusculasYTrim()
        {
            string resultado = logic.NormalizarTexto("  hola ");
            Assert.AreEqual("HOLA", resultado);
        }
    }
}
