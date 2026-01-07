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
    public class CategoriaServiceTests
    {
        private CategoriaService service;

        [TestInitialize]
        public void Setup()
        {
            service = new CategoriaService();
        }

        [TestMethod]
        public void ValidarCampos_DeberiaRetornarTrue_SiDatosValidos()
        {
            bool resultado = service.ValidarCampos("Bebidas", "10.5");
            Assert.IsTrue(resultado);
        }

        [TestMethod]
        public void ValidarCampos_DeberiaRetornarFalse_SiPorcentajeNoNumero()
        {
            bool resultado = service.ValidarCampos("Bebidas", "abc");
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void AgregarCategoria_DeberiaAgregarCorrectamente()
        {
            string resultado = service.AgregarCategoria("Golosinas", 15);
            Assert.AreEqual("Agregado", resultado);
            Assert.AreEqual(1, service.ContarCategorias());
        }

        [TestMethod]
        public void AgregarCategoria_DeberiaDetectarDuplicado()
        {
            service.AgregarCategoria("Golosinas", 15);
            string resultado = service.AgregarCategoria("Golosinas", 20);
            Assert.AreEqual("Duplicado", resultado);
        }

        [TestMethod]
        public void EditarCategoria_DeberiaModificarCorrectamente()
        {
            service.AgregarCategoria("Bebidas", 10);
            string resultado = service.EditarCategoria(1, "Bebidas frías", 12);
            Assert.AreEqual("Editado", resultado);
        }

        [TestMethod]
        public void EditarCategoria_DeberiaRetornarNoEncontrado_SiIdNoExiste()
        {
            string resultado = service.EditarCategoria(99, "Comidas", 10);
            Assert.AreEqual("NoEncontrado", resultado);
        }

        [TestMethod]
        public void EliminarCategoria_DeberiaEliminarCorrectamente()
        {
            service.AgregarCategoria("Limpieza", 25);
            string resultado = service.EliminarCategoria(1);
            Assert.AreEqual("Eliminado", resultado);
            Assert.AreEqual(0, service.ContarCategorias());
        }

        [TestMethod]
        public void EliminarCategoria_DeberiaRetornarNoEncontrado_SiNoExiste()
        {
            string resultado = service.EliminarCategoria(50);
            Assert.AreEqual("NoEncontrado", resultado);
        }

        [TestMethod]
        public void FormatearPorcentaje_DeberiaRetornarTextoCorrecto()
        {
            string resultado = service.FormatearPorcentaje(12.345m);
            Assert.AreEqual("12,35%", resultado);
        }

        [TestMethod]
        public void LimpiarCategorias_DeberiaVaciarLista()
        {
            service.AgregarCategoria("Limpieza", 25);
            service.AgregarCategoria("Golosinas", 10);
            service.LimpiarCategorias();
            Assert.AreEqual(0, service.ContarCategorias());
        }
    }
}
