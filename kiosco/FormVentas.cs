using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace kiosco
{
    public partial class FormVentas : Form
    {
        private ListBox lstSugerencias;

        public FormVentas()
        {
            InitializeComponent();
            CrearListBoxSugerencias();
        }

        private void FormVentas_Load(object sender, EventArgs e)
        {
            panelNuevoCliente.Visible = false;
            // Configurar DataGridView
            dgvDetalle.Columns.Clear();
            dgvDetalle.AllowUserToAddRows = false;

            dgvDetalle.Columns.Add("IdProducto", "ID");
            dgvDetalle.Columns["IdProducto"].Visible = false;
            dgvDetalle.Columns.Add("Producto", "Producto");
            dgvDetalle.Columns.Add("Cantidad", "Cantidad");
            dgvDetalle.Columns["Cantidad"].ReadOnly = false; // Esto permite editarla
            dgvDetalle.Columns.Add("Precio", "Precio");
            dgvDetalle.Columns.Add("Subtotal", "Subtotal");
            dgvDetalle.CellValueChanged += dgvDetalle_CellValueChanged;


            DataGridViewButtonColumn colEliminar = new DataGridViewButtonColumn();
            colEliminar.Name = "Eliminar";
            colEliminar.HeaderText = "Acción";
            colEliminar.Text = "❌ Eliminar";
            colEliminar.UseColumnTextForButtonValue = true;
            dgvDetalle.Columns.Add(colEliminar);

            dgvDetalle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvDetalle.CurrentCellDirtyStateChanged += (s, ev) =>
            {
                if (dgvDetalle.IsCurrentCellDirty)
                {
                    dgvDetalle.CommitEdit(DataGridViewDataErrorContexts.Commit);
                }
            };


            // Combos
            cmbMetodoPago.Items.Clear();
            cmbMetodoPago.Items.Add(new ComboBoxItem("", 0)); // opción vacía
            cmbMetodoPago.Items.Add(new ComboBoxItem("Efectivo", 1));
            cmbMetodoPago.Items.Add(new ComboBoxItem("Tarjeta", 2));
            cmbMetodoPago.Items.Add(new ComboBoxItem("Billetera Virtual", 3));
            cmbMetodoPago.Items.Add(new ComboBoxItem("Cuenta Corriente", 4));

            cmbTipoComprobante.Items.Clear();
            cmbTipoComprobante.Items.Add(new ComboBoxItem("", 0)); // opción vacía
            cmbTipoComprobante.Items.Add(new ComboBoxItem("Ticket", 1));
            cmbTipoComprobante.Items.Add(new ComboBoxItem("Factura A", 2));
            cmbTipoComprobante.Items.Add(new ComboBoxItem("Factura B", 3));
            cmbTipoComprobante.Items.Add(new ComboBoxItem("Factura C", 4));

            cmbMetodoPago.SelectedIndex = 0;
            cmbTipoComprobante.SelectedIndex = 0;

            cmbMetodoPago.SelectedIndexChanged += CmbMetodoPago_SelectedIndexChanged;
            CmbMetodoPago_SelectedIndexChanged(null, null); // inicializamos el estado del txtPagoCliente


            CargarClientes();
        }

        private void CmbMetodoPago_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMetodoPago.Text == "Efectivo")
            {
                txtPagoCliente.Enabled = true;
            }
            else
            {
                txtPagoCliente.Enabled = false;
                txtPagoCliente.Text = "";
                lblVuelto.Text = "";
            }
        }


        // Crear ListBox dinámico de sugerencias
        private void CrearListBoxSugerencias()
        {
            lstSugerencias = new ListBox
            {
                Visible = false,
                Width = txtBuscarProducto.Width,
                Height = 100,
                Location = new Point(txtBuscarProducto.Left, txtBuscarProducto.Bottom)
            };
            lstSugerencias.Click += lstSugerencias_Click;
            this.Controls.Add(lstSugerencias);
            lstSugerencias.BringToFront();
        }

        // Autocompletado mientras escribís
        private void txtBuscarProducto_KeyDown(object sender, EventArgs e)
        {
            string texto = txtBuscarProducto.Text.Trim();
            lstSugerencias.Items.Clear();

            if (texto.Length < 1)
            {
                lstSugerencias.Visible = false;
                return;
            }

            string query = @"
                SELECT DISTINCT p.idproductos, p.nombre, p.codigo_barra, p.stock, dc.precio_venta
                FROM productos p
                LEFT JOIN detalle_compra dc ON p.idproductos = dc.idproducto
                WHERE p.nombre LIKE @texto or p.codigo_barra LIKE @texto
                ORDER BY p.nombre
                LIMIT 10";

            using (MySqlConnection conn = Conexion.ObtenerConexion())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@texto", texto + "%");
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        int idProd = Convert.ToInt32(dr["idproductos"]);
                        string nombre = dr["nombre"].ToString();
                        int stock = Convert.ToInt32(dr["stock"]);
                        if (stock > 0)
                            lstSugerencias.Items.Add(new ComboboxItem(nombre, idProd));
                    }
                }
            }

            lstSugerencias.Visible = lstSugerencias.Items.Count > 0;
        }

        // Seleccionar producto de la lista
        private void lstSugerencias_Click(object sender, EventArgs e)
        {
            if (lstSugerencias.SelectedItem == null) return;

            var producto = (ComboboxItem)lstSugerencias.SelectedItem;
            AgregarProductoVenta(producto.Value, producto.Text);

            lstSugerencias.Visible = false;
            txtBuscarProducto.Clear();
        }

        // Agregar o aumentar cantidad si ya existe
        private void AgregarProductoVenta(int idProd, string nombre)
        {
            int stock = ObtenerStockProducto(idProd);
            decimal precio = ObtenerPrecioProducto(idProd);

            bool existe = false;
            foreach (DataGridViewRow fila in dgvDetalle.Rows)
            {
                if (Convert.ToInt32(fila.Cells["IdProducto"].Value) == idProd)
                {
                    int cantidadActual = Convert.ToInt32(fila.Cells["Cantidad"].Value);
                    if (cantidadActual + 1 <= stock)
                    {
                        fila.Cells["Cantidad"].Value = cantidadActual + 1;
                        fila.Cells["Subtotal"].Value = (cantidadActual + 1) * precio;
                    }
                    else
                    {
                        MessageBox.Show("No hay suficiente stock para aumentar la cantidad.");
                    }
                    existe = true;
                    break;
                }
            }

            if (!existe)
            {
                dgvDetalle.Rows.Add(idProd, nombre, 1, precio, precio);
            }

            CalcularTotal();
        }

        private decimal ObtenerPrecioProducto(int idProd)
        {
            decimal precio = 0;
            string query = @"SELECT dc.precio_venta FROM detalle_compra dc
                             WHERE dc.idproducto=@idProd
                             ORDER BY dc.iddetalle_compra DESC
                             LIMIT 1";

            using (MySqlConnection conn = Conexion.ObtenerConexion())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@idProd", idProd);
                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                    precio = Convert.ToDecimal(result);
            }
            return precio;
        }

        private int ObtenerStockProducto(int idProd)
        {
            int stock = 0;
            string query = @"SELECT stock FROM productos WHERE idproductos=@idProd";
            using (MySqlConnection conn = Conexion.ObtenerConexion())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@idProd", idProd);
                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                    stock = Convert.ToInt32(result);
            }
            return stock;
        }

        private void dgvDetalle_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvDetalle.Columns["Eliminar"].Index && e.RowIndex >= 0)
            {
                dgvDetalle.Rows.RemoveAt(e.RowIndex);
                CalcularTotal();
            }
        }

        private void dgvDetalle_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != dgvDetalle.Columns["Cantidad"].Index) return;

            DataGridViewRow fila = dgvDetalle.Rows[e.RowIndex];

            // Validar que la celda no sea null o vacía
            if (fila.Cells["Cantidad"].Value == null || string.IsNullOrWhiteSpace(fila.Cells["Cantidad"].Value.ToString()))
            {
                fila.Cells["Cantidad"].Value = 1; // valor mínimo por defecto
            }

            int idProd = Convert.ToInt32(fila.Cells["IdProducto"].Value);
            int cantidadNueva = 0;

            if (!int.TryParse(fila.Cells["Cantidad"].Value.ToString(), out cantidadNueva))
            {
                MessageBox.Show("Cantidad inválida");
                fila.Cells["Cantidad"].Value = 1;
                return;
            }

            // Traer stock actual del producto
            using (MySqlConnection conn = Conexion.ObtenerConexion())
            {
                string queryStock = "SELECT stock FROM productos WHERE idproductos=@id";
                using (MySqlCommand cmd = new MySqlCommand(queryStock, conn))
                {
                    cmd.Parameters.AddWithValue("@id", idProd);
                    int stock = Convert.ToInt32(cmd.ExecuteScalar());

                    if (cantidadNueva > stock)
                    {
                        MessageBox.Show($"No hay suficiente stock. Máximo disponible: {stock}");
                        fila.Cells["Cantidad"].Value = stock; // se ajusta automáticamente al máximo
                        cantidadNueva = stock; // actualizamos la variable para recalcular subtotal
                    }
                }
            }

            // Recalcular subtotal
            decimal precio = Convert.ToDecimal(fila.Cells["Precio"].Value);
            fila.Cells["Subtotal"].Value = cantidadNueva * precio;

            CalcularTotal();
        }


        private void CalcularTotal()
        {
            decimal total = 0;
            foreach (DataGridViewRow row in dgvDetalle.Rows)
            {
                total += Convert.ToDecimal(row.Cells["Subtotal"].Value);
            }
            lblTotal.Text = $"TOTAL: {total:C}";
            CalcularVuelto();
        }

        private void CalcularVuelto()
        {
            if (cmbMetodoPago.Text != "Efectivo") { lblVuelto.Text = ""; return; }

            if (decimal.TryParse(lblTotal.Text.Replace("TOTAL:", "").Replace("$", "").Trim(), out decimal total)
                && decimal.TryParse(txtPagoCliente.Text, out decimal pago))
            {
                if (pago >= total)
                {
                    decimal vuelto = pago - total;
                    lblVuelto.Text = $"VUELTO: {vuelto:C}";
                }
                else
                {
                    lblVuelto.Text = "Pago insuficiente";
                }
            }
        }

        private void txtPagoCliente_TextChanged(object sender, EventArgs e)
        {
            CalcularVuelto();
        }

        private void btnConfirmarVenta_Click(object sender, EventArgs e)
        {
            if (dgvDetalle.Rows.Count == 0)
            {
                MessageBox.Show("Debe agregar al menos un producto.");
                return;
            }

            //  Validar cliente
            if (cmbCliente.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un cliente.");
                return;
            }

            //  Validar método de pago
            if (cmbMetodoPago.SelectedItem == null || ((ComboBoxItem)cmbMetodoPago.SelectedItem).Value == 0)
            {
                MessageBox.Show("Seleccione un método de pago.");
                return;
            }

            //  Validar tipo de comprobante
            if (cmbTipoComprobante.SelectedItem == null || ((ComboBoxItem)cmbTipoComprobante.SelectedItem).Value == 0)
            {
                MessageBox.Show("Seleccione un tipo de comprobante.");
                return;
            }


            ComboBoxItem cliente = (ComboBoxItem)cmbCliente.SelectedItem;
            int idCliente = cliente.Value;
            int idUsuario = Sesion.IdUsuario;

            if (idUsuario <= 0)
            {
                MessageBox.Show("Error de sesión: No se pudo identificar al usuario. Intente iniciar sesión nuevamente.", "Error de Usuario", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!decimal.TryParse(lblTotal.Text.Replace("TOTAL:", "").Replace("$", "").Trim(), out decimal total))
            {
                MessageBox.Show("Total no válido.");
                return;
            }

            using (MySqlConnection conn = Conexion.ObtenerConexion())
            {
                MySqlTransaction tran = conn.BeginTransaction();
                try
                {
                    // 1️⃣ Registrar la venta
                    string queryVenta = @"INSERT INTO ventas 
                                            (fecha, metodo_pago, tipo_comprobante, total, enviado_por_email, idpersona, idusuario, cuenta_cancelada)
                                            VALUES (NOW(), @metodo, @comprobante, @total, @enviado, @idpersona, @idusuario, @cuenta_cancelada);
                                            SELECT LAST_INSERT_ID();";

                    int idVenta = 0;
                    // ... dentro de btnConfirmarVenta_Click
                    using (MySqlCommand cmd = new MySqlCommand(queryVenta, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@metodo", cmbMetodoPago.Text);
                        cmd.Parameters.AddWithValue("@comprobante", cmbTipoComprobante.Text);
                        cmd.Parameters.AddWithValue("@total", total);
                        cmd.Parameters.AddWithValue("@enviado", chkEnviarEmail.Checked ? 1 : 0);
                        cmd.Parameters.AddWithValue("@idpersona", idCliente);
                        cmd.Parameters.AddWithValue("@idusuario", idUsuario);

                        //  ESTA ES LA ÚNICA LÍNEA PARA EL PARÁMETRO cuenta_cancelada
                        int esCancelada = (cmbMetodoPago.Text == "Cuenta Corriente") ? 0 : 1;
                        cmd.Parameters.AddWithValue("@cuenta_cancelada", esCancelada); // USAMOS AddWithValue

                        idVenta = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // Registrar detalle de venta y actualizar stock
                    foreach (DataGridViewRow row in dgvDetalle.Rows)
                    {
                        int idProd = Convert.ToInt32(row.Cells["IdProducto"].Value);
                        int cant = Convert.ToInt32(row.Cells["Cantidad"].Value);
                        decimal precio = Convert.ToDecimal(row.Cells["Precio"].Value);

                        string estado = (cmbMetodoPago.Text == "Cuenta Corriente") ? "pendiente" : "cancelado";

                        string queryDetalle = @"
                    INSERT INTO detalle_venta (idventa, idproducto, cantidad, precio, estado)
                    VALUES (@idventa, @idproducto, @cant, @precio, @estado)";
                        using (MySqlCommand cmd = new MySqlCommand(queryDetalle, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@idventa", idVenta);
                            cmd.Parameters.AddWithValue("@idproducto", idProd);
                            cmd.Parameters.AddWithValue("@cant", cant);
                            cmd.Parameters.AddWithValue("@precio", precio);
                            cmd.Parameters.AddWithValue("@estado", estado);
                            cmd.ExecuteNonQuery();
                        }

                        string queryStock = "UPDATE productos SET stock = stock - @cant WHERE idproductos=@id";
                        using (MySqlCommand cmd = new MySqlCommand(queryStock, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@cant", cant);
                            cmd.Parameters.AddWithValue("@id", idProd);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Si es venta por Cuenta Corriente, actualizar o crear cuenta
                    if (cmbMetodoPago.Text == "Cuenta Corriente")
                    {
                        int idCuentaCorriente = 0;

                        string qCuenta = "SELECT idcuenta_corriente FROM cuenta_corriente WHERE idpersona=@idCliente";
                        using (MySqlCommand cmd = new MySqlCommand(qCuenta, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@idCliente", idCliente);
                            object result = cmd.ExecuteScalar();
                            if (result != null)
                            {
                                idCuentaCorriente = Convert.ToInt32(result);

                                // Actualizar saldo total y pendiente
                                string qActualizarSaldo = @"
                            UPDATE cuenta_corriente
                            SET saldo_total = saldo_total + @total,
                                saldo_pendiente = saldo_pendiente + @total
                            WHERE idcuenta_corriente = @idCuenta";
                                using (MySqlCommand cmdSaldo = new MySqlCommand(qActualizarSaldo, conn, tran))
                                {
                                    cmdSaldo.Parameters.AddWithValue("@total", total);
                                    cmdSaldo.Parameters.AddWithValue("@idCuenta", idCuentaCorriente);
                                    cmdSaldo.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                // Crear nueva cuenta
                                string qCrearCuenta = @"
                            INSERT INTO cuenta_corriente (idpersona, saldo_total, saldo_pendiente, fecha_creacion)
                            VALUES (@idCliente, @total, @total, NOW());
                            SELECT LAST_INSERT_ID();";
                                using (MySqlCommand cmdCrear = new MySqlCommand(qCrearCuenta, conn, tran))
                                {
                                    cmdCrear.Parameters.AddWithValue("@idCliente", idCliente);
                                    cmdCrear.Parameters.AddWithValue("@total", total);
                                    idCuentaCorriente = Convert.ToInt32(cmdCrear.ExecuteScalar());
                                }
                            }
                        }
                    }

                    tran.Commit();
                    MessageBox.Show("Venta registrada correctamente.");
                    dgvDetalle.Rows.Clear();
                    CalcularTotal();
                    lblVuelto.Text = "";
                    txtPagoCliente.Clear();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Error al registrar venta: " + ex.Message);
                }
            }
        }



        private void CargarClientes()
        {
            // Limpiar el combo antes de volver a cargar
            cmbCliente.Items.Clear();

            // "Consumidor Final"
            cmbCliente.Items.Add(new ComboBoxItem("Consumidor Final", 14));

            string query = "SELECT DISTINCT idpersona, nombre FROM persona WHERE cliente = 1 AND nombre != 'Consumidor Final' ORDER BY nombre";
            using (MySqlConnection conn = Conexion.ObtenerConexion())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            using (MySqlDataReader dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    cmbCliente.Items.Add(new ComboBoxItem(dr["nombre"].ToString(), Convert.ToInt32(dr["idpersona"])));
                }
            }

            // ComboBox sin selección al iniciar
            cmbCliente.SelectedIndex = -1;
        }



        private void txtBuscarProducto_TextChanged(object sender, EventArgs e)
        {

        }
        private void AbrirFormulario(Form formHijo)
        {
            panelNuevoCliente.Controls.Clear();
            formHijo.TopLevel = false;
            formHijo.Dock = DockStyle.Fill;
            panelNuevoCliente.Controls.Add(formHijo);
            formHijo.Show();

        }
        private void btnAgregarCliente_Click(object sender, EventArgs e)
        {
            panelNuevoCliente.Visible = true;

            
            var form = new FormPersonas(true); // chkCliente
            form.cerrarPanelNuevoCliente += CerrarFormularioCliente;
            form.ClienteGuardado += CerrarFormularioCliente;

            
            AbrirFormulario(form);
        }
        private void CerrarFormularioCliente()
        {
            panelNuevoCliente.Controls.Clear();
            
            panelNuevoCliente.Visible = false;
            CargarClientes();
        }

        private void cmbCliente_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }

    // Clase auxiliar para ComboBox/ListBox
    public class ComboboxItem
    {
        public string Text { get; set; }
        public int Value { get; set; }
        public ComboboxItem(string text, int value)
        {
            Text = text;
            Value = value;
        }
        public override string ToString()
        {
            return Text;
        }
    }
}
