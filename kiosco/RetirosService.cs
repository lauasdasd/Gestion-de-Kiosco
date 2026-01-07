using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kiosco
{
    public class RetirosService
    {
        public decimal CalcularMontoCaja(decimal apertura, decimal ventasEfectivo, decimal pagosCC, decimal retiros)
        {
            return apertura + ventasEfectivo + pagosCC - retiros;
        }

        public bool ValidarCampos(string monto, string motivo)
        {
            return !(string.IsNullOrWhiteSpace(monto) || string.IsNullOrWhiteSpace(motivo));
        }

        public bool EsMontoValido(string montoTexto)
        {
            return decimal.TryParse(montoTexto, out decimal _);
        }

        public bool TieneSaldoSuficiente(decimal montoRetiro, decimal montoDisponible)
        {
            return montoRetiro <= montoDisponible;
        }

        public DataTable FiltrarRetiros(DataTable dt, DateTime? desde, DateTime? hasta)
        {
            DataView dv = dt.DefaultView;
            string filtro = "";

            if (desde != null)
                filtro += $"Fecha >= #{desde.Value:MM/dd/yyyy}#";

            if (hasta != null)
            {
                if (filtro.Length > 0) filtro += " AND ";
                filtro += $"Fecha <= #{hasta.Value:MM/dd/yyyy}#";
            }

            dv.RowFilter = filtro;
            return dv.ToTable();
        }

        public decimal ObtenerTotalRetiros(DataTable dt)
        {
            decimal total = 0;
            foreach (DataRow row in dt.Rows)
            {
                total += Convert.ToDecimal(row["Monto"]);
            }
            return total;
        }

        public bool ValidarUsuario(string nombre)
        {
            return !string.IsNullOrEmpty(nombre);
        }

        public string FormatearMoneda(decimal monto)
        {
            return monto.ToString("C2");
        }

        public DataTable CrearTablaEjemplo()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Persona", typeof(string));
            dt.Columns.Add("Monto", typeof(decimal));
            dt.Columns.Add("Motivo", typeof(string));
            dt.Columns.Add("Fecha", typeof(DateTime));

            dt.Rows.Add("Juan", 100, "Compra", DateTime.Today);
            dt.Rows.Add("Ana", 50, "Reintegro", DateTime.Today.AddDays(-1));
            return dt;
        }
    }
}
