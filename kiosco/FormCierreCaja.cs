using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace kiosco
{
    public partial class FormCierreCaja : Form
    {
        public FormCierreCaja()
        {
            InitializeComponent();
            lblFecha.Text = DateTime.Now.ToString("dd/MM/yyyy");
            CalcularTotales();
            CargarHistorialCaja(); 
        }

        private void CalcularTotales()
        {
            try
            {
                using (var conexion = Conexion.ObtenerConexion())
                {
                    // Obtener datos de la caja activa
                    double montoApertura = 0.0;
                    DateTime fechaApertura = DateTime.MinValue;

                    MySqlCommand cmdApertura = new MySqlCommand(
                        "SELECT monto_apertura, fecha_apertura FROM caja WHERE idusuario=@idusuario AND estado='Abierta'", conexion);
                    cmdApertura.Parameters.AddWithValue("@idusuario", Sesion.IdUsuario);

                    using (MySqlDataReader reader = cmdApertura.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            montoApertura = reader.GetDouble("monto_apertura");
                            fechaApertura = reader.GetDateTime("fecha_apertura");
                        }
                        else
                        {
                            MessageBox.Show("No hay caja abierta para el usuario.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }


                    double totalEfectivo = ObtenerTotal(conexion,
    "SELECT IFNULL(SUM(total),0) FROM ventas WHERE metodo_pago='Efectivo' AND fecha >= @fechaApertura",
    fechaApertura);

                    double totalTarjeta = ObtenerTotal(conexion,
                        "SELECT IFNULL(SUM(total),0) FROM ventas WHERE metodo_pago='Tarjeta' AND fecha >= @fechaApertura",
                        fechaApertura)
                        + ObtenerTotal(conexion,
                        "SELECT IFNULL(SUM(monto_pagado),0) FROM pagos_cuenta_corriente WHERE tipo_pago='Tarjeta' AND fecha_pago >= @fechaApertura",
                        fechaApertura);

                    double totalBilletera = ObtenerTotal(conexion,
                        "SELECT IFNULL(SUM(total),0) FROM ventas WHERE metodo_pago='Billetera Virtual' AND fecha >= @fechaApertura",
                        fechaApertura)
                        + ObtenerTotal(conexion,
                        "SELECT IFNULL(SUM(monto_pagado),0) FROM pagos_cuenta_corriente WHERE tipo_pago='Billetera Virtual' AND fecha_pago >= @fechaApertura",
                        fechaApertura);

                    double totalPagos = ObtenerTotal(conexion,
                        "SELECT IFNULL(SUM(monto_pagado),0) FROM pagos_cuenta_corriente WHERE tipo_pago='Efectivo' AND fecha_pago >= @fechaApertura",
                        fechaApertura);

                    double totalRetiros = ObtenerTotal(conexion,
                        "SELECT IFNULL(SUM(monto),0) FROM retiro WHERE fecha >= @fechaApertura",
                        fechaApertura);


                    // Total esperado: efectivo + pagos - retiros + monto apertura
                    double totalEsperado = montoApertura + totalEfectivo + totalPagos - totalRetiros;

                    // Mostrar en los TextBox
                    txtMontoApertura.Text = montoApertura.ToString("0.00");
                    txtTotalVentas.Text = totalEfectivo.ToString("0.00");
                    txtTotalTarjeta.Text = totalTarjeta.ToString("0.00");
                    txtTotalBilletera.Text = totalBilletera.ToString("0.00");
                    txtTotalPagos.Text = totalPagos.ToString("0.00");
                    txtTotalRetiros.Text = totalRetiros.ToString("0.00");
                    txtTotalEsperado.Text = totalEsperado.ToString("0.00");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al calcular totales: " + ex.Message);
            }
        }

        private double ObtenerTotal(MySqlConnection conexion, string query, DateTime fechaApertura)
        {
            using (MySqlCommand cmd = new MySqlCommand(query, conexion))
            {
                cmd.Parameters.AddWithValue("@fechaApertura", fechaApertura);
                object result = cmd.ExecuteScalar();
                return result != DBNull.Value ? Convert.ToDouble(result) : 0.0;
            }
        }




        private void txtTotalReal_TextChanged(object sender, EventArgs e)
        {
            if (double.TryParse(txtTotalEsperado.Text, out double esperado) &&
                double.TryParse(txtTotalReal.Text, out double real))
            {
                txtDiferencia.Text = (real - esperado).ToString("0.00");
            }
        }
        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTotalEsperado.Text) ||
                    string.IsNullOrWhiteSpace(txtTotalReal.Text))
                {
                    MessageBox.Show("Completá los totales antes de guardar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var conexion = Conexion.ObtenerConexion())
                {
                    // Evitar duplicar cierre del mismo día
                    MySqlCommand checkCmd = new MySqlCommand("SELECT COUNT(*) FROM caja WHERE DATE(fecha_cierre)=CURDATE()", conexion);
                    int existe = Convert.ToInt32(checkCmd.ExecuteScalar());
                    

                    // Insertar nuevo cierre
                    string update = @"UPDATE caja 
                  SET fecha_cierre=NOW(), 
                      total_esperado=@total_esperado, 
                      total_real=@total_real, 
                      diferencia=@diferencia, 
                      estado='Cerrada'
                  WHERE idusuario=@idusuario AND estado='Abierta'";

                    MySqlCommand cmd = new MySqlCommand(update, conexion);
                    cmd.Parameters.AddWithValue("@idusuario", Sesion.IdUsuario);
                    cmd.Parameters.AddWithValue("@total_esperado", Convert.ToDecimal(txtTotalEsperado.Text));
                    cmd.Parameters.AddWithValue("@total_real", Convert.ToDecimal(txtTotalReal.Text));
                    cmd.Parameters.AddWithValue("@diferencia", Convert.ToDecimal(txtDiferencia.Text));
                    cmd.ExecuteNonQuery();


                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Cierre de caja guardado correctamente ✅ Se cerrará la sesión.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Cerrar toda la sesión
                    Application.Exit(); // cierra todo el programa para que se vuelva a iniciar sesión
                    // Limpiar campos
                    LimpiarCampos();
                    CargarHistorialCaja(); // refresca historial
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar el cierre: " + ex.Message);
            }
        }

        private void btnCalcular_Click_1(object sender, EventArgs e)
        {
            CalcularTotales();
        }

        private void LimpiarCampos()
        {
            txtTotalVentas.Clear();
            txtTotalTarjeta.Clear();
            txtTotalBilletera.Clear();
            txtTotalPagos.Clear();
            txtTotalRetiros.Clear();
            txtTotalEsperado.Clear();
            txtTotalReal.Clear();
            txtDiferencia.Clear();
            txtMontoApertura.Clear();

            // Actualiza la fecha por si el usuario lo deja abierto
            lblFecha.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }

        private void CargarHistorialCaja()
        {
            try
            {
                using (var conexion = Conexion.ObtenerConexion())
                {
                    string query = @"SELECT p.nombre, c.fecha_apertura, c.fecha_cierre, c.monto_apertura, c.total_esperado, c.total_real, c.diferencia, c.estado
                                     FROM caja c
                                     INNER JOIN usuarios u ON u.idusuarios = c.idusuario
                                     INNER JOIN persona p ON p.idpersona = u.idpersona
                                     ORDER BY fecha_apertura DESC";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conexion);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvHistorialCaja.DataSource = dt;
                    dgvHistorialCaja.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar historial: " + ex.Message);
            }
        }

    }
}
