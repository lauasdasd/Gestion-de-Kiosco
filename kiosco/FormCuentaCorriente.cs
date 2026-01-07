using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace kiosco
{
    public partial class FormCuentaCorriente : Form
    {
        public FormCuentaCorriente()
        {
            InitializeComponent();
            this.Load += FormCuentaCorriente_Load;
            cmbCliente.SelectedIndexChanged += cmbCliente_SelectedIndexChanged;
            dgvCuentas.CellClick += dgvCuentas_CellClick;

            cmbTipoPago.Items.Add("Efectivo");
            cmbTipoPago.Items.Add("Billetera virtual");
            cmbTipoPago.Items.Add("Tarjeta");
            cmbTipoPago.SelectedIndex = 0; // Por defecto Efectivo

        }

        private void FormCuentaCorriente_Load(object sender, EventArgs e)
        {
            CargarClientes();
        }

        // ------------------------------------------------------------
        // 🔹 Cargar clientes en el ComboBox
        // ------------------------------------------------------------
        private void CargarClientes()
        {
            try
            {
                using (MySqlConnection conexion = Conexion.ObtenerConexion())
                {
                    string query = "SELECT idpersona, nombre FROM persona WHERE cliente = 1";
                    MySqlDataAdapter da = new MySqlDataAdapter(query, conexion);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbCliente.DataSource = dt;
                    cmbCliente.DisplayMember = "nombre";
                    cmbCliente.ValueMember = "idpersona";
                    cmbCliente.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes: " + ex.Message);
            }
        }

        // ------------------------------------------------------------
        // 🔹 Cuando se selecciona un cliente
        // ------------------------------------------------------------
        private void cmbCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCliente.SelectedIndex == -1 || cmbCliente.SelectedValue == null)
            {
                dgvCuentas.DataSource = null;
                dgvDetalleCuenta.DataSource = null;
                dataGridView1.DataSource = null;
                lblSaldo.Text = "Saldo actual: $0.00";
                return;
            }

            if (cmbCliente.SelectedValue is DataRowView)
                return;

            int idCliente = Convert.ToInt32(cmbCliente.SelectedValue);
            CargarCuentaCorriente(idCliente);
            CargarPagosCuentaCorriente(idCliente);
        }

        // ------------------------------------------------------------
        // 🔹 Cargar movimientos de la cuenta corriente (CARGOS y PAGOS)
        // ------------------------------------------------------------
        private void CargarCuentaCorriente(int idCliente)
        {
            try
            {
                using (MySqlConnection conexion = Conexion.ObtenerConexion())
                {
                    // Obtener id de cuenta corriente
                    string qCuenta = "SELECT idcuenta_corriente FROM cuenta_corriente WHERE idpersona = @idCliente";
                    using (MySqlCommand cmdCuenta = new MySqlCommand(qCuenta, conexion))
                    {
                        cmdCuenta.Parameters.AddWithValue("@idCliente", idCliente);
                        object result = cmdCuenta.ExecuteScalar();

                        if (result == null)
                        {
                            dgvCuentas.DataSource = null;
                            dgvDetalleCuenta.DataSource = null;
                            lblSaldo.Text = "Saldo actual: $0.00";
                            return;
                        }

                        int idCuenta = Convert.ToInt32(result);

                        // 1️⃣ Solo las ventas pendientes para mostrar en el datagrid
                        string queryVentas = @"
                    SELECT 
                                v.idventas AS 'ID',
                                v.fecha AS 'Fecha',
                                v.total AS 'Monto',
                                SUM(CASE WHEN dv.estado = 'cancelado' THEN dv.precio * dv.cantidad ELSE 0 END) AS 'Pagado',
                                (v.total - SUM(CASE WHEN dv.estado = 'cancelado' THEN dv.precio * dv.cantidad ELSE 0 END)) AS 'Pendiente',
                                'DEBE' AS 'Tipo'
                            FROM ventas v
                            INNER JOIN detalle_venta dv ON v.idventas = dv.idventa
                            WHERE v.idpersona = @idCliente
                              AND v.metodo_pago = 'Cuenta Corriente'
                            GROUP BY v.idventas
                            HAVING Pendiente > 0
                            ORDER BY v.fecha ASC;
                            
                            ";

                        using (MySqlCommand cmdVentas = new MySqlCommand(queryVentas, conexion))
                        {
                            cmdVentas.Parameters.AddWithValue("@idCliente", idCliente);

                            MySqlDataAdapter da = new MySqlDataAdapter(cmdVentas);
                            DataTable dtVentas = new DataTable();
                            da.Fill(dtVentas);

                            dgvCuentas.DataSource = dtVentas;
                        }

                        // 2️⃣ Calcular saldo total (suma de ventas - suma de pagos)
                        decimal debe = 0;
                        decimal haber = 0;

                        // Total ventas por cuenta corriente
                        string qDebe = @"SELECT COALESCE(SUM(total),0) FROM ventas 
                                 WHERE idpersona=@idCliente AND metodo_pago='Cuenta Corriente'";
                        using (MySqlCommand cmdDebe = new MySqlCommand(qDebe, conexion))
                        {
                            cmdDebe.Parameters.AddWithValue("@idCliente", idCliente);
                            debe = Convert.ToDecimal(cmdDebe.ExecuteScalar());
                        }

                        // Total pagos
                        string qHaber = @"SELECT COALESCE(SUM(monto_pagado),0) FROM pagos_cuenta_corriente p
                                  INNER JOIN cuenta_corriente c ON p.idcuenta_corriente=c.idcuenta_corriente
                                  WHERE c.idpersona=@idCliente";
                        using (MySqlCommand cmdHaber = new MySqlCommand(qHaber, conexion))
                        {
                            cmdHaber.Parameters.AddWithValue("@idCliente", idCliente);
                            haber = Convert.ToDecimal(cmdHaber.ExecuteScalar());
                        }

                        decimal saldo = debe - haber;
                        lblSaldo.Text = $"Saldo actual: ${saldo:N2}";

                        dgvDetalleCuenta.DataSource = null; // limpiar detalle al cambiar cliente
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar cuenta corriente: " + ex.Message);
            }
        }


        // ------------------------------------------------------------
        // 🔹 Click en un movimiento para ver detalle si es CARGO
        // ------------------------------------------------------------
        private void dgvCuentas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvCuentas.Rows[e.RowIndex];
            if (row.Cells["Tipo"].Value.ToString() != "DEBE") return;

            int idVenta = Convert.ToInt32(row.Cells["ID"].Value);
            CargarDetalleVenta(idVenta);
        }

        // ------------------------------------------------------------
        // 🔹 Cargar detalle de venta
        // ------------------------------------------------------------
        private void CargarDetalleVenta(int idVenta)
        {
            try
            {
                using (MySqlConnection conexion = Conexion.ObtenerConexion())
                {
                    string query = @"
                        SELECT 
                            p.nombre AS Producto,
                            dv.cantidad AS Cantidad,
                            dv.precio AS Precio,
                            (dv.cantidad * dv.precio) AS Subtotal,
                            dv.estado
                        FROM detalle_venta dv
                        INNER JOIN productos p ON dv.idproducto = p.idproductos
                        WHERE dv.idventa = @idVenta;
                    ";

                    using (MySqlCommand cmd = new MySqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@idVenta", idVenta);
                        MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvDetalleCuenta.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar detalle de venta: " + ex.Message);
            }
        }

        // ------------------------------------------------------------
        // 🔹 Registrar un pago manual (botón)
        // ------------------------------------------------------------
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (cmbCliente.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un cliente primero.");
                return;
            }

            if (!decimal.TryParse(txtMontoPago.Text, out decimal monto) || monto <= 0)
            {
                MessageBox.Show("Ingrese un monto válido.");
                return;
            }

            if (cmbTipoPago.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un tipo de pago.");
                return;
            }

            int idCliente = Convert.ToInt32(cmbCliente.SelectedValue);
            string tipoPago = cmbTipoPago.SelectedItem.ToString(); // Obtener tipo de pago seleccionado

            // Llamamos a RegistrarPago y luego recargamos vistas
            RegistrarPago(idCliente, monto, tipoPago);
            txtMontoPago.Clear();
            cmbTipoPago.SelectedIndex = 0; // Reiniciar al valor por defecto
            CargarCuentaCorriente(idCliente);
            CargarPagosCuentaCorriente(idCliente);
        }
        private void RegistrarPago(int idCliente, decimal monto, string tipoPago, MySqlConnection conexion = null, MySqlTransaction tran = null)
        {
            bool cerrarConexion = false;
            MySqlTransaction transaccionLocal = null;

            try
            {
                if (conexion == null)
                {
                    conexion = Conexion.ObtenerConexion();
                    if (conexion.State != ConnectionState.Open)
                        conexion.Open();
                    cerrarConexion = true;
                }

                transaccionLocal = tran ?? conexion.BeginTransaction();

                // 1️⃣ Obtener id de cuenta corriente
                int idCuenta;
                string qCuenta = "SELECT idcuenta_corriente FROM cuenta_corriente WHERE idpersona = @idCliente";
                using (MySqlCommand cmdCuenta = new MySqlCommand(qCuenta, conexion, transaccionLocal))
                {
                    cmdCuenta.Parameters.AddWithValue("@idCliente", idCliente);
                    object result = cmdCuenta.ExecuteScalar();
                    if (result == null)
                    {
                        MessageBox.Show("El cliente no tiene una cuenta corriente registrada.");
                        if (tran == null) transaccionLocal.Rollback();
                        return;
                    }
                    idCuenta = Convert.ToInt32(result);
                }

                // 2️⃣ Registrar pago en pagos_cuenta_corriente (tipo de pago incluido)
                string qPago = @"
INSERT INTO pagos_cuenta_corriente (idcuenta_corriente, monto_pagado, fecha_pago, tipo_pago)
VALUES (@idCuenta, @monto, NOW(), @tipoPago);
";
                using (MySqlCommand cmdPago = new MySqlCommand(qPago, conexion, transaccionLocal))
                {
                    cmdPago.Parameters.AddWithValue("@idCuenta", idCuenta);
                    cmdPago.Parameters.AddWithValue("@monto", monto);
                    cmdPago.Parameters.AddWithValue("@tipoPago", tipoPago);
                    cmdPago.ExecuteNonQuery();
                }

                // 3️⃣ Traer detalles pendientes de ventas por cuenta corriente
                var detallesPendientes = new List<(int idDetalle, int idVenta, decimal totalDetalle, decimal montoPagado)>();
                string qDetalles = @"
SELECT dv.iddetalle_venta, dv.idventa, (dv.precio * dv.cantidad) AS total, dv.monto_pagado
FROM detalle_venta dv
INNER JOIN ventas v ON v.idventas = dv.idventa
WHERE v.idpersona = @idCliente
  AND v.metodo_pago = 'Cuenta Corriente'
  AND dv.estado = 'pendiente'
ORDER BY v.fecha ASC, dv.iddetalle_venta ASC;
";
                using (MySqlCommand cmdDetalles = new MySqlCommand(qDetalles, conexion, transaccionLocal))
                {
                    cmdDetalles.Parameters.AddWithValue("@idCliente", idCliente);
                    using (MySqlDataReader rdr = cmdDetalles.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            detallesPendientes.Add((
                                rdr.GetInt32("iddetalle_venta"),
                                rdr.GetInt32("idVenta"),
                                rdr.GetDecimal("total"),
                                rdr.GetDecimal("monto_pagado")
                            ));
                        }
                    }
                }

                // 4️⃣ Aplicar pago a los detalles pendientes
                decimal montoRestante = monto;
                var ventasAFinalizar = new HashSet<int>(); // Ventas que podrían quedar canceladas

                foreach (var d in detallesPendientes)
                {
                    if (montoRestante <= 0) break;

                    decimal faltante = d.totalDetalle - d.montoPagado;

                    if (montoRestante >= faltante)
                    {
                        // Pago completo del detalle
                        string qUpdate = "UPDATE detalle_venta SET monto_pagado = @montoTotal, estado = 'cancelado' WHERE iddetalle_venta = @id";
                        using (MySqlCommand cmdUpd = new MySqlCommand(qUpdate, conexion, transaccionLocal))
                        {
                            cmdUpd.Parameters.AddWithValue("@montoTotal", d.totalDetalle);
                            cmdUpd.Parameters.AddWithValue("@id", d.idDetalle);
                            cmdUpd.ExecuteNonQuery();
                        }
                        montoRestante -= faltante;
                    }
                    else
                    {
                        // Pago parcial
                        string qUpdateParcial = "UPDATE detalle_venta SET monto_pagado = monto_pagado + @montoParcial WHERE iddetalle_venta = @id";
                        using (MySqlCommand cmdUpd = new MySqlCommand(qUpdateParcial, conexion, transaccionLocal))
                        {
                            cmdUpd.Parameters.AddWithValue("@montoParcial", montoRestante);
                            cmdUpd.Parameters.AddWithValue("@id", d.idDetalle);
                            cmdUpd.ExecuteNonQuery();
                        }
                        montoRestante = 0;
                    }

                    ventasAFinalizar.Add(d.idVenta);
                }

                // 5️⃣ Marcar ventas completamente pagadas con boolean cuenta_corriente_cancelada
                // 5️⃣ Marcar ventas completamente pagadas con cuenta_cancelada = 1
                foreach (var idVenta in ventasAFinalizar)
                {
                    // Verificar que todos los detalles estén cancelados
                    string qCheck = "SELECT COUNT(*) FROM detalle_venta WHERE idventa = @idVenta AND estado <> 'cancelado'";
                    using (MySqlCommand cmdCheck = new MySqlCommand(qCheck, conexion, transaccionLocal))
                    {
                        cmdCheck.Parameters.AddWithValue("@idVenta", idVenta);
                        int pendientes = Convert.ToInt32(cmdCheck.ExecuteScalar());

                        // ✅ Mostrar info para debug (puede reemplazarse por Console.WriteLine)
                        Console.WriteLine($"Venta {idVenta}: detalles pendientes = {pendientes}");

                        if (pendientes == 0)
                        {
                            string qUpdVenta = "UPDATE ventas SET cuenta_cancelada = 1 WHERE idventas = @idVenta";
                            using (MySqlCommand cmdUpdVenta = new MySqlCommand(qUpdVenta, conexion, transaccionLocal))
                            {
                                cmdUpdVenta.Parameters.AddWithValue("@idVenta", idVenta);
                                int filas = cmdUpdVenta.ExecuteNonQuery();

                                if (filas == 0)
                                {
                                    Console.WriteLine($"⚠️ No se actualizó la venta {idVenta} (ninguna fila afectada)");
                                }
                                else
                                {
                                    Console.WriteLine($"✅ Venta {idVenta} marcada como cancelada.");
                                }
                            }
                        }
                    }
                }


                // 6️⃣ Actualizar saldo pendiente de la cuenta
                string qSaldo = @"
UPDATE cuenta_corriente
SET saldo_pendiente = GREATEST(saldo_pendiente - @monto, 0)
WHERE idcuenta_corriente = @idCuenta;
";
                using (MySqlCommand cmdSaldo = new MySqlCommand(qSaldo, conexion, transaccionLocal))
                {
                    cmdSaldo.Parameters.AddWithValue("@monto", monto);
                    cmdSaldo.Parameters.AddWithValue("@idCuenta", idCuenta);
                    cmdSaldo.ExecuteNonQuery();
                }

                if (tran == null) transaccionLocal.Commit();
                MessageBox.Show("Pago registrado correctamente.");
            }
            catch (Exception ex)
            {
                try { if (tran == null) transaccionLocal?.Rollback(); } catch { }
                MessageBox.Show("Error al registrar pago: " + ex.Message);
            }
            finally
            {
                if (cerrarConexion && conexion != null) conexion.Close();
            }
        }


        // ------------------------------------------------------------
        // 🔹 Cargar pagos manuales de la cuenta corriente en dataGridView1
        // ------------------------------------------------------------
        private void CargarPagosCuentaCorriente(int idCliente)
        {
            try
            {
                using (MySqlConnection conexion = Conexion.ObtenerConexion())
                {
                    string qCuenta = "SELECT idcuenta_corriente FROM cuenta_corriente WHERE idpersona = @idCliente";
                    using (MySqlCommand cmdCuenta = new MySqlCommand(qCuenta, conexion))
                    {
                        cmdCuenta.Parameters.AddWithValue("@idCliente", idCliente);
                        object result = cmdCuenta.ExecuteScalar();

                        if (result == null)
                        {
                            dataGridView1.DataSource = null;
                            return;
                        }

                        int idCuenta = Convert.ToInt32(result);

                        string query = @"
                            SELECT
                                idpago AS 'ID Pago',
                                monto_pagado AS 'Monto',
                                tipo_pago AS 'Tipo de Pago',
                                fecha_pago AS 'Fecha'
                            FROM pagos_cuenta_corriente
                            WHERE idcuenta_corriente = @idCuenta
                            ORDER BY fecha_pago DESC;
                        ";

                        using (MySqlCommand cmd = new MySqlCommand(query, conexion))
                        {
                            cmd.Parameters.AddWithValue("@idCuenta", idCuenta);
                            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dataGridView1.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar pagos: " + ex.Message);
            }
        }

        private void dgvCuentas_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dgvDetalleCuenta_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

    }
}
