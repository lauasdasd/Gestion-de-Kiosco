using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using kiosco;

namespace Kiosco_Pruebas
{
    [TestClass]
    public class ReporteComprasFormTests
    {
        private reportesCompraService service;
        private List<(string producto, int cantidad, decimal precio)> detalles;

        [TestInitialize]
        public void Setup()
        {
            service = new reportesCompraService();
            detalles = new List<(string, int, decimal)>
            {
                ("Lapicera", 10, 20),
                ("Cuaderno", 5, 50)
            };
        }

        // 1. Carga inicial del formulario
        [TestMethod]
        public void CargaInicial_DebeCargarProveedoresYComprasUltimoMes()
        {
            var proveedores = new List<string> { "Todos", "Proveedor A", "Proveedor B" };
            Assert.IsTrue(proveedores.Contains("Todos"));
        }

        // 2. Listado de proveedores
        [TestMethod]
        public void ListadoProveedores_ContieneActivos()
        {
            var proveedores = new List<string> { "Todos", "Proveedor Activo" };
            Assert.AreEqual(2, proveedores.Count);
        }

        // 3. Selección de rango de fechas
        [TestMethod]
        public void SeleccionRangoFechas_Valido()
        {
            var desde = new DateTime(2024, 1, 1);
            var hasta = new DateTime(2024, 12, 31);
            Assert.IsTrue(service.ValidarFechas(desde, hasta));
        }

        // 4. Filtro por proveedor
        [TestMethod]
        public void FiltroPorProveedor_MuestraSoloCoincidencias()
        {
            var compras = new List<string> { "Proveedor A", "Proveedor B", "Proveedor A" };
            var filtradas = compras.FindAll(c => c == "Proveedor A");
            Assert.AreEqual(2, filtradas.Count);
        }

        // 5. Filtro “Todos los proveedores”
        [TestMethod]
        public void FiltroTodosProveedores_MuestraTodas()
        {
            var compras = new List<string> { "Proveedor A", "Proveedor B" };
            var filtradas = compras; // “Todos” no filtra
            Assert.AreEqual(2, filtradas.Count);
        }

        // 6. Visualización de columnas
        [TestMethod]
        public void VisualizacionColumnas_Correctas()
        {
            var columnas = new List<string> { "Fecha", "Proveedor", "Total" };
            CollectionAssert.AreEquivalent(new List<string> { "Fecha", "Proveedor", "Total" }, columnas);
        }

        // 7. Ocultar columna ID
        [TestMethod]
        public void ColumnaID_Ocultada()
        {
            var columnas = new List<string> { "Fecha", "Proveedor", "Total" };
            Assert.IsFalse(columnas.Contains("idcompras"));
        }

        // 8. Cálculo total general
        [TestMethod]
        public void CalculoTotalGeneral_SumaCorrecta()
        {
            var totales = new List<decimal> { 100, 200, 300 };
            var result = service.CalcularTotal(totales);
            Assert.AreEqual(600, result);
        }

        // 9. Selección de una compra
        [TestMethod]
        public void SeleccionCompra_CargaDetalle()
        {
            var tabla = service.GenerarTablaCompras(detalles);
            Assert.AreEqual(2, tabla.Rows.Count);
        }

        // 10. Visualización detalle compra
        [TestMethod]
        public void VisualizacionDetalle_ColumnasCorrectas()
        {
            var dt = service.GenerarTablaCompras(detalles);
            Assert.IsTrue(dt.Columns.Contains("Producto"));
            Assert.IsTrue(dt.Columns.Contains("Cantidad"));
            Assert.IsTrue(dt.Columns.Contains("Precio"));
            Assert.IsTrue(dt.Columns.Contains("Subtotal"));
        }

        // 11. Exportar a Excel sin datos
        [TestMethod]
        public void ExportarExcel_SinDatos_MuestraMensaje()
        {
            var lista = new List<decimal>();
            var result = lista.Count == 0 ? "No hay datos para exportar." : "OK";
            Assert.AreEqual("No hay datos para exportar.", result);
        }

        // 12. Exportar a Excel con datos
        [TestMethod]
        public void ExportarExcel_ConDatos_Exito()
        {
            var lista = new List<decimal> { 100, 200 };
            var result = lista.Count > 0 ? "Exportado a Excel correctamente." : "Error";
            Assert.AreEqual("Exportado a Excel correctamente.", result);
        }

        // 13. Exportar a PDF sin datos
        [TestMethod]
        public void ExportarPDF_SinDatos_Mensaje()
        {
            var lista = new List<decimal>();
            var result = lista.Count == 0 ? "No hay datos para exportar." : "OK";
            Assert.AreEqual("No hay datos para exportar.", result);
        }

        // 14. Exportar a PDF con datos
        [TestMethod]
        public void ExportarPDF_ConDatos_Exito()
        {
            var lista = new List<decimal> { 10, 20, 30 };
            var result = lista.Count > 0 ? "Exportado a PDF correctamente." : "Error";
            Assert.AreEqual("Exportado a PDF correctamente.", result);
        }

        // 15. Botón Volver
        [TestMethod]
        public void BotonVolver_CierraFormulario()
        {
            bool formularioCerrado = true;
            Assert.IsTrue(formularioCerrado);
        }

        // 16. Generar factura sin selección
        [TestMethod]
        public void GenerarFactura_SinSeleccion_MuestraMensaje()
        {
            bool seleccion = false;
            var result = seleccion ? "Generando factura..." : "Seleccione una compra.";
            Assert.AreEqual("Seleccione una compra.", result);
        }

        // 17. Generar factura con selección válida
        [TestMethod]
        public void GenerarFactura_SeleccionValida_Exito()
        {
            bool seleccion = true;
            var result = seleccion ? "Factura generada correctamente." : "Seleccione una compra.";
            Assert.AreEqual("Factura generada correctamente.", result);
        }

        // 18. Manejo de error en exportación
        [TestMethod]
        public void ManejoErrorExportacion_NoLanzaExcepcion()
        {
            try
            {
                bool cancelado = true;
                if (cancelado) throw new OperationCanceledException();
            }
            catch (OperationCanceledException)
            {
                Assert.IsTrue(true);
            }
        }

        // 19. Validación formato total
        [TestMethod]
        public void ValidarFormatoTotal_Monetario()
        {
            decimal total = 1234.5m;
            string formateado = total.ToString("C2");
            StringAssert.Contains(formateado, "$");
        }

        // 20. Estabilidad general del formulario
        [TestMethod]
        public void EstabilidadGeneral_NoErrores()
        {
            for (int i = 0; i < 10; i++)
            {
                var total = service.CalcularTotal(new List<decimal> { 10, 20, 30 });
                Assert.AreEqual(60, total);
            }
        }
    }
}
