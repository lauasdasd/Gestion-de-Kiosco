using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace kiosco
{
    public partial class FormRetiros : Form
    {
        private Timer timerCaja;

        public FormRetiros()
        {
            InitializeComponent();
        }

        private void FormRetiros_Load(object sender, EventArgs e)
        {
            // Usuario logueado
            txtPersona.Text = Sesion.NombreUsuario;
            txtPersona.ReadOnly = true;
            

            // Cargar historial y monto en caja
            CargarRetiros();
            ActualizarMontoCaja();

            // Timer para actualizar monto disponible en caja
            timerCaja = new Timer();
            timerCaja.Interval = 1000; // cada segundo
            timerCaja.Tick += TimerCaja_Tick;
            timerCaja.Start();
        }

        private void TimerCaja_Tick(object sender, EventArgs e)
        {
            ActualizarMontoCaja();
        }

        private void ActualizarMontoCaja()
        {
            lblCaja.Text = ObtenerMontoCaja().ToString("C2");
        }

        private decimal ObtenerMontoCaja()
        {
            decimal montoApertura = 0;
            decimal totalEfectivo = 0;
            decimal totalCuentaCorriente = 0;
            decimal totalRetiros = 0;

            using (var conexion = Conexion.ObtenerConexion())
            {
                // Obtener monto y fecha de apertura de la caja activa
                DateTime fechaApertura;
                MySqlCommand cmdCaja = new MySqlCommand(
                    "SELECT monto_apertura, fecha_apertura FROM caja WHERE idusuario=@idusuario AND estado='Abierta'", conexion);
                cmdCaja.Parameters.AddWithValue("@idusuario", Sesion.IdUsuario);

                using (var reader = cmdCaja.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        montoApertura = reader.GetDecimal("monto_apertura");
                        fechaApertura = reader.GetDateTime("fecha_apertura");
                    }
                    else
                    {
                        MessageBox.Show("No hay caja abierta para el usuario.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return 0;
                    }
                }

                // Ventas en efectivo de la caja actual
                string sqlEfectivo = @"SELECT IFNULL(SUM(total),0) FROM ventas 
                               WHERE metodo_pago='Efectivo' 
                               AND fecha >= @fechaApertura;";
                MySqlCommand cmdEfectivo = new MySqlCommand(sqlEfectivo, conexion);
                cmdEfectivo.Parameters.AddWithValue("@fechaApertura", fechaApertura);
                totalEfectivo = Convert.ToDecimal(cmdEfectivo.ExecuteScalar());

                // Pagos de cuenta corriente en efectivo de la caja actual
                string sqlCuenta = @"SELECT IFNULL(SUM(monto_pagado),0) 
                             FROM pagos_cuenta_corriente 
                             WHERE tipo_pago='Efectivo' 
                             AND fecha_pago >= @fechaApertura;";
                MySqlCommand cmdCuenta = new MySqlCommand(sqlCuenta, conexion);
                cmdCuenta.Parameters.AddWithValue("@fechaApertura", fechaApertura);
                totalCuentaCorriente = Convert.ToDecimal(cmdCuenta.ExecuteScalar());

                // Retiros de la caja actual
                string sqlRetiros = @"SELECT IFNULL(SUM(monto),0) FROM retiro
                              WHERE fecha >= @fechaApertura;";
                MySqlCommand cmdRetiros = new MySqlCommand(sqlRetiros, conexion);
                cmdRetiros.Parameters.AddWithValue("@fechaApertura", fechaApertura);
                totalRetiros = Convert.ToDecimal(cmdRetiros.ExecuteScalar());
            }

            // Total disponible en caja = monto de apertura + efectivo + pagos CC - retiros
            return montoApertura + totalEfectivo + totalCuentaCorriente - totalRetiros;
        }

        // ===================== GUARDAR =====================
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMonto.Text) || string.IsNullOrWhiteSpace(txtMotivo.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtMonto.Text, out decimal monto))
            {
                MessageBox.Show("Monto inválido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int idPersona = ObtenerIdPersona();
            if (idPersona == 0)
            {
                MessageBox.Show("No se pudo identificar al usuario logueado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal montoDisponible = ObtenerMontoCaja();
            if (monto > montoDisponible)
            {
                MessageBox.Show($"No hay suficiente efectivo en caja. Disponible: {montoDisponible:C2}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (var conexion = Conexion.ObtenerConexion())
                {
                    string sql = @"INSERT INTO retiro (idpersona, fecha, monto, motivo)
                                   VALUES (@idpersona, NOW(), @monto, @motivo)";
                    MySqlCommand cmd = new MySqlCommand(sql, conexion);
                    cmd.Parameters.AddWithValue("@idpersona", idPersona);
                    cmd.Parameters.AddWithValue("@monto", monto);
                    cmd.Parameters.AddWithValue("@motivo", txtMotivo.Text.Trim());
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Retiro registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarRetiros();
                ActualizarMontoCaja();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar el retiro: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===================== LIMPIAR =====================
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtMonto.Clear();
            txtMotivo.Clear();
            dtpDesde.Checked = false;
            dtpHasta.Checked = false;

            txtPersona.Text = Sesion.NombreUsuario; // Mantener usuario logueado
        }

        // ===================== FILTRAR =====================
        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            DateTime? desde = dtpDesde.Checked ? dtpDesde.Value.Date : (DateTime?)null;
            DateTime? hasta = dtpHasta.Checked ? dtpHasta.Value.Date.AddDays(1).AddSeconds(-1) : (DateTime?)null;

            CargarRetiros(desde, hasta);
        }

        // ===================== CARGAR HISTORIAL =====================
        private void CargarRetiros(DateTime? desde = null, DateTime? hasta = null)
        {
            try
            {
                using (var conexion = Conexion.ObtenerConexion())
                {
                    string sql = @"SELECT p.nombre AS Persona, r.monto AS Monto, 
                                          r.motivo AS Motivo, r.fecha AS Fecha
                                   FROM retiro r
                                   LEFT JOIN persona p ON r.idpersona = p.idpersona
                                   WHERE (@desde IS NULL OR r.fecha >= @desde)
                                     AND (@hasta IS NULL OR r.fecha <= @hasta)
                                   ORDER BY r.fecha DESC;";
                    MySqlCommand cmd = new MySqlCommand(sql, conexion);
                    cmd.Parameters.AddWithValue("@desde", (object)desde ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@hasta", (object)hasta ?? DBNull.Value);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvRetiros.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los retiros: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===================== OBTENER ID PERSONA =====================
        private int ObtenerIdPersona()
        {
            using (var conexion = Conexion.ObtenerConexion())
            {
                string sql = "SELECT idpersona FROM persona WHERE nombre = @nombre LIMIT 1;";
                MySqlCommand cmd = new MySqlCommand(sql, conexion);
                cmd.Parameters.AddWithValue("@nombre", Sesion.NombreUsuario);
                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }

    }
}
