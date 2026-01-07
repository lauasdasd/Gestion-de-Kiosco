using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace kiosco
{
    public class CuentaCorrienteService
    {
        public decimal CalcularSaldo(decimal totalCompras, decimal totalPagos)
        {
            return totalPagos - totalCompras;
        }

        public bool ValidarMonto(string montoTexto)
        {
            decimal valor;
            return decimal.TryParse(montoTexto, out valor) && valor >= 0;
        }

        public string ObtenerEstado(decimal saldo)
        {
            if (saldo > 0) return "A favor del cliente";
            if (saldo < 0) return "Debe dinero";
            return "Cuenta en equilibrio";
        }

        public decimal AplicarPago(decimal saldoActual, decimal pago)
        {
            if (pago < 0) throw new ArgumentException("El pago no puede ser negativo");
            return saldoActual + pago;
        }

        public decimal RegistrarCompra(decimal saldoActual, decimal compra)
        {
            if (compra < 0) throw new ArgumentException("La compra no puede ser negativa");
            return saldoActual - compra;
        }

        // Simulación de obtener de DB (sin depender del Form)
        public DataTable ObtenerHistorialPagos(int idCliente)
        {
            using (var conexion = Conexion.ObtenerConexion())
            {
                string query = "SELECT * FROM pagos WHERE idcliente = @id";
                MySqlCommand cmd = new MySqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@id", idCliente);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
