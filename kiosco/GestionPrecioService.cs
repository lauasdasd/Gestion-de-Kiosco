using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kiosco
{
    public class GestionPrecioService
    {
        // Método para calcular el nuevo precio a partir del porcentaje
        public decimal CalcularNuevoPrecio(decimal precioActual, decimal porcentajeAumento)
        {
            if (precioActual < 0)
                throw new ArgumentException("El precio no puede ser negativo.");
            if (porcentajeAumento < -100)
                throw new ArgumentException("El porcentaje no puede ser menor que -100%.");

            decimal aumento = precioActual * (porcentajeAumento / 100);
            return Math.Round(precioActual + aumento, 2);
        }

        // Método para formatear el porcentaje correctamente con punto decimal
        public string FormatearPorcentaje(decimal valor)
        {
            return string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:0.##}%", valor);
        }

        // Método para calcular el porcentaje de variación entre dos precios
        public decimal CalcularVariacion(decimal precioAnterior, decimal precioNuevo)
        {
            if (precioAnterior <= 0)
                throw new ArgumentException("El precio anterior debe ser mayor que cero.");

            decimal variacion = ((precioNuevo - precioAnterior) / precioAnterior) * 100;
            return Math.Round(variacion, 2);
        }

        // Método para aplicar un descuento
        public decimal AplicarDescuento(decimal precio, decimal porcentajeDescuento)
        {
            if (precio < 0)
                throw new ArgumentException("El precio no puede ser negativo.");
            if (porcentajeDescuento < 0 || porcentajeDescuento > 100)
                throw new ArgumentException("El descuento debe estar entre 0 y 100.");

            decimal descuento = precio * (porcentajeDescuento / 100);
            return Math.Round(precio - descuento, 2);
        }
    }
}