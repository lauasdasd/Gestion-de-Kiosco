using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kiosco
{
    public class CierreCajaService
    {
        public double CalcularTotalEsperado(double montoApertura, double totalEfectivo, double totalPagos, double totalRetiros)
        {
            return montoApertura + totalEfectivo + totalPagos - totalRetiros;
        }

        public double CalcularDiferencia(double totalEsperado, double totalReal)
        {
            return totalReal - totalEsperado;
        }

        public bool ValidarCampos(double? totalEsperado, double? totalReal)
        {
            return totalEsperado.HasValue && totalReal.HasValue;
        }

        public bool PuedeCerrarCaja(DateTime fechaApertura, DateTime fechaCierre)
        {
            return fechaCierre >= fechaApertura;
        }

        public bool CajaYaCerrada(string estado)
        {
            return estado == "Cerrada";
        }

        public bool CajaAbierta(string estado)
        {
            return estado == "Abierta";
        }

        public string GenerarMensajeCierreCorrecto()
        {
            return "Cierre de caja guardado correctamente ✅ Se cerrará la sesión.";
        }

        public string GenerarMensajeError(string error)
        {
            return $"Error al guardar el cierre: {error}";
        }

        public double CalcularTotalVentas(double totalEfectivo, double totalTarjeta, double totalBilletera)
        {
            return totalEfectivo + totalTarjeta + totalBilletera;
        }

        public double RedondearDosDecimales(double valor)
        {
            return Math.Round(valor, 2);
        }

        public string ObtenerEstadoCaja(double diferencia)
        {
            if (diferencia == 0) return "Equilibrada";
            if (diferencia > 0) return "Sobrante";
            return "Faltante";
        }
    }
}
