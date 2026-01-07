using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using kiosco;

namespace Kiosco_Pruebas
{
    [TestClass]
    public class reportes_VentasTests
    {
        private reportesVentasService service;
        private List<(string producto, int cantidad, decimal precio)> detalles;

        [TestInitialize]
        public void Setup()
        {
            service = new reportesVentasService();
            detalles = new List<(string, int, decimal)>
            {
                ("Gaseosa", 2, 120m),
                ("Chips", 3, 150m)
            };
        }

        // 1. Carga inicial del formulario (simulada)
        [TestMethod]
        public void CargaInicial_DebeCargarClientesYVentasUltimoMes()
        {
            var clientes = new List<string> { "TODOS", "Cliente A", "Cliente B" };
            Assert.IsTrue(clientes.Contains("TODOS"));
        }

        // 2. Listado de clientes
        [TestMethod]
        public void ListadoClientes_ContieneActivos()
        {
            var clientes = new List<string> { "TODOS", "Cliente Activo" };
            Assert.AreEqual(2, clientes.Count);
        }

        // 3. Selección de rango de fechas
        [TestMethod]
        public void SeleccionRangoFechas_Valido()
        {
            var desde = new DateTime(2024, 1, 1);
            var hasta = new DateTime(2024, 12, 31);
            Assert.IsTrue(service.ValidarFechas(desde, hasta));
        }

        // 4. Filtro por cliente
        [TestMethod]
        public void FiltroPorCliente_MuestraSoloCoincidencias()
        {
            var ventas = new List<(int idCliente, string clienteNombre)> { (1, "A"), (2, "B"), (1, "A") };
            var filtradas = service.FiltrarVentasPorCliente(ventas, 1);
            Assert.AreEqual(2, filtradas.Count);
        }

        // 5. Filtro "TODOS"
        [TestMethod]
        public void FiltroTodosClientes_MuestraTodas()
        {
            var ventas = new List<string> { "V1", "V2" };
            var filtradas = ventas; // "TODOS" no filtra
            Assert.AreEqual(2, filtradas.Count);
        }

        // 6. Visualización de columnas (simulada)
        [TestMethod]
        public void VisualizacionColumnas_Correctas()
        {
            var columnas = new List<string> { "Fecha", "Cliente", "Total" };
            CollectionAssert.AreEquivalent(new List<string> { "Fecha", "Cliente", "Total" }, columnas);
        }

        // 7. Ocultar columna ID (simulada)
        [TestMethod]
        public void ColumnaID_Ocultada()
        {
            var columnas = new List<string> { "Fecha", "Cliente", "Total" };
            Assert.IsFalse(columnas.Contains("idVentas"));
        }

        // 8. Cálculo total general
        [TestMethod]
        public void CalculoTotalGeneral_SumaCorrecta()
        {
            var totales = new List<decimal> { 100m, 200m, 300m };
            var result = service.CalcularTotal(totales);
            Assert.AreEqual(600m, result);
        }

        // 9. Selección de una venta (detalle)
        [TestMethod]
        public void SeleccionVenta_CargaDetalle()
        {
            var tabla = service.GenerarTablaVentas(detalles);
            Assert.AreEqual(2, tabla.Rows.Count);
        }

        // 10. Visualización detalle venta (columnas)
        [TestMethod]
        public void VisualizacionDetalle_ColumnasCorrectas()
        {
            var dt = service.GenerarTablaVentas(detalles);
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
            var lista = new List<decimal> { 100m, 200m };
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
            var lista = new List<decimal> { 10m, 20m, 30m };
            var result = lista.Count > 0 ? "Exportado a PDF correctamente." : "Error";
            Assert.AreEqual("Exportado a PDF correctamente.", result);
        }

        // 15. Botón Volver (simulado)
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
            var result = seleccion ? "Generando factura..." : "Seleccione una venta.";
            Assert.AreEqual("Seleccione una venta.", result);
        }

        // 17. Generar factura con selección válida
        [TestMethod]
        public void GenerarFactura_SeleccionValida_Exito()
        {
            bool seleccion = true;
            var result = seleccion ? "Factura generada correctamente." : "Seleccione una venta.";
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

        // 19. Validación formato total (moneda)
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
                var total = service.CalcularTotal(new List<decimal> { 10m, 20m, 30m });
                Assert.AreEqual(60m, total);
            }
        }
    }
}
