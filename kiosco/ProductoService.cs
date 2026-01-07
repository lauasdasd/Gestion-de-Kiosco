using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace kiosco
{
    public class ProductoService
    {
        public bool ValidarCamposBasicos(string nombre, string stockStr, object categoria, object proveedor)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return false;

            if (string.IsNullOrWhiteSpace(stockStr) || !int.TryParse(stockStr, out _))
                return false;

            if (categoria == null)
                return false;

            if (proveedor == null)
                return false;

            return true;
        }

        public decimal CalcularPrecioConIVA(decimal precioBase, decimal ivaPorcentaje)
        {
            if (precioBase < 0 || ivaPorcentaje < 0)
                throw new ArgumentException("Valores negativos no permitidos.");

            return precioBase + (precioBase * ivaPorcentaje / 100);
        }

        public int CalcularStockFinal(int stockActual, int entradas, int salidas)
        {
            if (stockActual < 0 || entradas < 0 || salidas < 0)
                throw new ArgumentException("Stock no puede ser negativo.");

            return stockActual + entradas - salidas;
        }

        public string FormatearPrecio(decimal precio)
        {
            return precio.ToString("C2");
        }

        public bool EsCodigoBarraValido(string codigo)
        {
            return !string.IsNullOrWhiteSpace(codigo) && codigo.Length >= 8 && codigo.Length <= 13;
        }

        public DataTable SimularCargaProductos()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("idproductos", typeof(int));
            dt.Columns.Add("nombre", typeof(string));
            dt.Columns.Add("stock", typeof(int));
            dt.Columns.Add("categoria", typeof(string));

            dt.Rows.Add(1, "Coca Cola", 50, "Bebidas");
            dt.Rows.Add(2, "Galletitas Oreo", 30, "Snacks");

            return dt;
        }

        public bool ValidarStockDisponible(int stockActual, int cantidadSolicitada)
        {
            return cantidadSolicitada <= stockActual;
        }

        public string GenerarCodigoBarraAleatorio()
        {
            Random rnd = new Random();
            return rnd.Next(10000000, 99999999).ToString();
        }

        public decimal AplicarDescuento(decimal precio, decimal descuentoPorcentaje)
        {
            if (descuentoPorcentaje < 0 || descuentoPorcentaje > 100)
                throw new ArgumentException("Porcentaje inválido.");

            return precio - (precio * descuentoPorcentaje / 100);
        }

        public string NormalizarNombre(string nombre)
        {
            return nombre.Trim().ToUpperInvariant();
        }
    }
}
