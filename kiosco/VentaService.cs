using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kiosco
{
    public class VentaService
    {
        public decimal CalcularSubtotal(int cantidad, decimal precio)
        {
            if (cantidad < 0 || precio < 0)
                throw new ArgumentException("Cantidad y precio deben ser positivos.");

            return cantidad * precio;
        }

        public decimal CalcularTotal(List<decimal> subtotales)
        {
            if (subtotales == null || subtotales.Count == 0)
                return 0;

            decimal total = 0;
            foreach (var s in subtotales)
            {
                if (s < 0) throw new ArgumentException("El subtotal no puede ser negativo.");
                total += s;
            }
            return total;
        }

        public string CalcularVuelto(decimal total, decimal pagoCliente, string metodoPago)
        {
            if (metodoPago != "Efectivo")
                return "";

            if (pagoCliente < total)
                return "Pago insuficiente";

            return $"VUELTO: {pagoCliente - total:C}";
        }

        public bool ValidarStock(int cantidad, int stockDisponible)
        {
            if (cantidad <= 0)
                return false;
            return cantidad <= stockDisponible;
        }

        public string ValidarConfirmacionVenta(int filas, int clienteSeleccionado, int idUsuario, decimal total)
        {
            if (filas == 0)
                return "Debe agregar al menos un producto.";

            if (clienteSeleccionado <= 0)
                return "Seleccione un cliente.";

            if (idUsuario <= 0)
                return "Error de sesión.";

            if (total <= 0)
                return "Total no válido.";

            return "OK";
        }

        public string ObtenerEstadoPorMetodoPago(string metodo)
        {
            if (metodo == "Cuenta Corriente")
                return "pendiente";
            else
                return "cancelado";
        }

        public int CalcularNuevoStock(int stockActual, int cantidadVendida)
        {
            if (cantidadVendida < 0)
                throw new ArgumentException("Cantidad inválida.");

            if (cantidadVendida > stockActual)
                throw new InvalidOperationException("Stock insuficiente.");

            return stockActual - cantidadVendida;
        }
    }
}
