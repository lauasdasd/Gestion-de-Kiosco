using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace kiosco
{
    public class reportesVentasService
    {
        // ==========================================================
        // 🔹 Cálculos generales
        // ==========================================================
        public decimal CalcularSubtotal(int cantidad, decimal precioUnitario)
        {
            if (cantidad < 0 || precioUnitario < 0)
                throw new ArgumentException("Cantidad y precio deben ser positivos.");

            return cantidad * precioUnitario;
        }

        public decimal CalcularTotal(List<decimal> subtotales)
        {
            if (subtotales == null || subtotales.Count == 0)
                return 0;

            decimal total = 0;
            foreach (var s in subtotales)
            {
                if (s < 0) throw new ArgumentException("Subtotal inválido.");
                total += s;
            }
            return total;
        }

        public decimal CalcularIVA(decimal total, decimal porcentajeIVA = 21)
        {
            if (total < 0) throw new ArgumentException("El total no puede ser negativo.");
            return total * (porcentajeIVA / 100);
        }

        public decimal CalcularTotalConIVA(decimal total, decimal porcentajeIVA = 21)
        {
            if (total < 0) throw new ArgumentException("El total no puede ser negativo.");
            return total + CalcularIVA(total, porcentajeIVA);
        }

        // ==========================================================
        // 🔹 Validaciones de datos
        // ==========================================================
        public bool ValidarClienteSeleccionado(int idCliente)
        {
            return idCliente > 0;
        }

        public bool ValidarFechas(DateTime desde, DateTime hasta)
        {
            return desde <= hasta;
        }

        public bool ValidarCamposVenta(decimal total, int idCliente)
        {
            return total > 0 && idCliente > 0;
        }

        // ==========================================================
        // 🔹 Filtrado y estado
        // ==========================================================
        public string ObtenerEstadoVenta(string metodoPago)
        {
            if (string.IsNullOrWhiteSpace(metodoPago))
                throw new ArgumentException("Método de pago inválido.");

            return metodoPago == "Cuenta Corriente" ? "pendiente" : "cancelado";
        }

        public List<string> FiltrarVentasPorCliente(List<(int idCliente, string clienteNombre)> ventas, int idCliente)
        {
            if (ventas == null) return new List<string>();
            return ventas.Where(v => v.idCliente == idCliente).Select(v => v.clienteNombre).ToList();
        }

        // ==========================================================
        // 🔹 Estadísticas
        // ==========================================================
        public decimal CalcularPromedioPrecios(List<decimal> precios)
        {
            if (precios == null || precios.Count == 0) return 0;
            foreach (var p in precios)
                if (p < 0) throw new ArgumentException("Precio inválido.");
            return Math.Round(precios.Average(), 2);
        }

        public int ContarVentasCliente(List<int> clientes, int idCliente)
        {
            return clientes?.FindAll(p => p == idCliente).Count ?? 0;
        }

        // ==========================================================
        // 🔹 Generación de tabla para reporte (simula detalle)
        // ==========================================================
        public DataTable GenerarTablaVentas(List<(string producto, int cantidad, decimal precio)> detalles)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Producto");
            dt.Columns.Add("Cantidad", typeof(int));
            dt.Columns.Add("Precio", typeof(decimal));
            dt.Columns.Add("Subtotal", typeof(decimal));

            foreach (var item in detalles)
            {
                if (item.cantidad < 0 || item.precio < 0)
                    throw new ArgumentException("Valores inválidos en el detalle.");

                var subtotal = item.cantidad * item.precio;
                dt.Rows.Add(item.producto, item.cantidad, item.precio, subtotal);
            }

            return dt;
        }
    }
}
