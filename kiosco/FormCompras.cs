using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Globalization;
using System.Collections.Generic; // Necesario para Diccionario

namespace kiosco
{
    public partial class FormCompras : Form
    {
        // ============================================================
        // 🔹 Variables de Control
        // ============================================================
        private bool modoEdicion = false;
        private int filaEditandoIndex = -1;

        // Nuevo: DataTable con todos los productos y sus datos clave
        private DataTable dtProductosCompleto;
        // Nuevo: Diccionario para mapear ID de Categoría a su Porcentaje de Ganancia
        private Dictionary<int, decimal> dictPorcentajesGanancia = new Dictionary<int, decimal>();

        // NOTA: Asegúrate de que exista Conexion.ObtenerConexion() que devuelva MySqlConnection abierta o cerrada.
        public FormCompras()
        {
            InitializeComponent();
        }

        private void FormCompras_Load(object sender, EventArgs e)
        {
            CargarProveedores();
            CargarDatosProductosParaBusqueda(); // Nuevo: Carga productos y categorías/ganancias
            ConfigurarDataGridView();
            ConfigurarAutocompletadoProducto(); // Nuevo: Configura el autocompletado
            LimpiarCampos();

            // Desvincular eventos del antiguo comboCategoria
            // comboCategoria.SelectedIndexChanged -= ComboCategoria_SelectedIndexChanged; // Esta línea ya no es necesaria si eliminas el control.

            // Adjuntar eventos a los nuevos controles
            txtProducto.TextChanged += TxtProducto_TextChanged; // Nuevo evento para buscar
            txtCantidad.TextChanged += CalcularPrecioPrevio;
            txtPrecioCompra.TextChanged += CalcularPrecioPrevio;
            dgvDetalle.CellDoubleClick += dgvDetalle_CellDoubleClick;
        }

        // ------------------------------------------------------------
        // 🔹 Carga Inicial de ComboBox/Datos
        // ------------------------------------------------------------
        private void CargarProveedores()
        {
            try
            {
                using (MySqlConnection conexion = Conexion.ObtenerConexion())
                {
                    string query = "SELECT idpersona, nombre FROM persona WHERE proveedor = 1";
                    MySqlDataAdapter da = new MySqlDataAdapter(query, conexion);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    comboProveedor.DataSource = dt;
                    comboProveedor.DisplayMember = "nombre";
                    comboProveedor.ValueMember = "idpersona";
                    comboProveedor.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar proveedores: " + ex.Message);
            }
        }

        private void CargarDatosProductosParaBusqueda()
        {
            try
            {
                using (MySqlConnection conexion = Conexion.ObtenerConexion())
                {
                    // Nueva consulta que une productos y categoría para obtener el porcentaje de ganancia
                    string query = "SELECT p.idproductos, p.nombre AS nombre_producto, p.idcategoria, c.nombre AS nombre_categoria, c.porcentaje_ganancia " +
                                     "FROM productos p INNER JOIN categoria c ON p.idcategoria = c.idcategoria";

                    MySqlDataAdapter da = new MySqlDataAdapter(query, conexion);
                    dtProductosCompleto = new DataTable();
                    da.Fill(dtProductosCompleto);

                    // Llenar el diccionario de porcentajes para cálculos rápidos
                    dictPorcentajesGanancia.Clear();
                    var categorias = dtProductosCompleto.AsEnumerable()
                                             .Select(row => new
                                             {
                                                 IdCategoria = row.Field<int>("idcategoria"),
                                                 Porcentaje = row.Field<decimal>("porcentaje_ganancia")
                                             })
                                             .Distinct();

                    foreach (var cat in categorias)
                    {
                        if (!dictPorcentajesGanancia.ContainsKey(cat.IdCategoria))
                        {
                            // Asegurarse de que el porcentaje sea de tipo decimal
                            dictPorcentajesGanancia.Add(cat.IdCategoria, cat.Porcentaje);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos de productos: " + ex.Message);
            }
        }

        private void ConfigurarAutocompletadoProducto()
        {
            if (dtProductosCompleto == null || dtProductosCompleto.Rows.Count == 0) return;

            var source = new AutoCompleteStringCollection();
            // Carga solo los nombres de los productos para el autocompletado
            source.AddRange(dtProductosCompleto.AsEnumerable()
                               .Select(row => row.Field<string>("nombre_producto"))
                               .Distinct()
                               .ToArray());

            txtProducto.AutoCompleteCustomSource = source;
            // 🔄 CAMBIO AQUÍ: Usamos Suggest para mostrar la lista desplegable sin autocompletar el texto.
            txtProducto.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtProducto.AutoCompleteSource = AutoCompleteSource.CustomSource;
        }

        // ------------------------------------------------------------
        // 🔹 Lógica de Búsqueda y Selección de Productos
        // ------------------------------------------------------------
        private void TxtProducto_TextChanged(object sender, EventArgs e)
        {
            // Solo queremos ejecutar la lógica si el texto del producto *coincide* con un producto existente.
            // Esto evita múltiples búsquedas mientras el usuario escribe.
            DataRow[] resultados = dtProductosCompleto.Select($"nombre_producto = '{txtProducto.Text.Replace("'", "''")}'");

            if (resultados.Length > 0)
            {
                // Producto encontrado, cargamos datos
                int idCategoria = resultados[0].Field<int>("idcategoria");
                string nombreCategoria = resultados[0].Field<string>("nombre_categoria");

                // Almacenar los IDs en las etiquetas para uso posterior
                lblCategoria.Tag = idCategoria;
                txtProducto.Tag = resultados[0].Field<int>("idproductos");

                lblCategoria.Text = $"Categoría: {nombreCategoria}";
                CalcularPrecioPrevio(null, null); // Recalcular con la nueva categoría

                // Una vez seleccionado un producto, movemos el foco a la Cantidad
                if (!modoEdicion) // Si no estamos en edición, el producto ya está "seleccionado"
                {
                    txtCantidad.Focus();
                }
            }
            else
            {
                // Producto no encontrado, limpiar tags y categoría
                lblCategoria.Text = "Categoría: N/A";
                lblCategoria.Tag = null;
                txtProducto.Tag = null;
                CalcularPrecioPrevio(null, null); // Limpiar cálculo si el producto no es válido
            }
        }

        // ------------------------------------------------------------
        // 🔹 Configuración y Cálculos (SIN MODIFICAR ConfigurarDataGridView)
        // ------------------------------------------------------------
        private void ConfigurarDataGridView()
        {
            dgvDetalle.Columns.Clear();

            dgvDetalle.Columns.Add("IdProveedor", "IdProveedor");
            dgvDetalle.Columns.Add("Proveedor", "Proveedor");
            dgvDetalle.Columns.Add("IdCategoria", "IdCategoria");
            dgvDetalle.Columns.Add("Categoria", "Categoría");
            dgvDetalle.Columns.Add("IdProducto", "IdProducto");
            dgvDetalle.Columns.Add("Producto", "Producto");
            dgvDetalle.Columns.Add("Cantidad", "Cantidad");
            dgvDetalle.Columns.Add("PrecioCompra", "Precio Compra");
            dgvDetalle.Columns.Add("PrecioVenta", "Precio Venta");
            dgvDetalle.Columns.Add("Subtotal", "Subtotal");

            // ocultar IDs
            dgvDetalle.Columns["IdProveedor"].Visible = false;
            dgvDetalle.Columns["IdCategoria"].Visible = false;
            dgvDetalle.Columns["IdProducto"].Visible = false;

            dgvDetalle.Columns["PrecioCompra"].DefaultCellStyle.Format = "N2";
            dgvDetalle.Columns["PrecioVenta"].DefaultCellStyle.Format = "N0"; // redondeado a centena
            dgvDetalle.Columns["Subtotal"].DefaultCellStyle.Format = "N2";

            dgvDetalle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Evitamos que el usuario cree una fila 'vacía' haciendo click en la última fila.
            dgvDetalle.AllowUserToAddRows = false;
        }

        private decimal CalcularPrecioVenta(decimal precioCompra, decimal porcentajeGanancia)
        {
            // ... (función sin modificar)
            decimal precioBase = precioCompra + (precioCompra * (porcentajeGanancia / 100m));
            decimal precioConIVA = precioBase * 1.21m;
            decimal precioRedondeado = Math.Ceiling(precioConIVA / 100m) * 100m;

            if (precioRedondeado == 0 && precioConIVA > 0)
            {
                return 100m; // Mínimo de 100 para evitar precio 0
            }

            return precioRedondeado;
        }

        private void CalcularPrecioPrevio(object sender, EventArgs e)
        {
            // Obtener datos del producto seleccionado (usando el Tag de la categoría)
            if (lblCategoria.Tag == null)
            {
                // Limpiar la visualización si no hay un producto/categoría válida
                lblTotal.Text = dgvDetalle.Rows.Count == 0 ? "Ingrese producto, cantidad y precio de compra" : "Calcular Total de la compra cargada";
                return;
            }

            // Obtener el ID de categoría y el porcentaje de ganancia
            int idCategoria = Convert.ToInt32(lblCategoria.Tag);
            if (!dictPorcentajesGanancia.TryGetValue(idCategoria, out decimal porcentajeGanancia))
            {
                MessageBox.Show("Error: Porcentaje de ganancia no encontrado para la categoría.");
                return;
            }

            // Intentamos parsear con la cultura actual
            if (decimal.TryParse(txtCantidad.Text, NumberStyles.Any, CultureInfo.CurrentCulture, out decimal cantidad) &&
                decimal.TryParse(txtPrecioCompra.Text, NumberStyles.Any, CultureInfo.CurrentCulture, out decimal precioCompra))
            {
                decimal precioVenta = CalcularPrecioVenta(precioCompra, porcentajeGanancia);
                decimal subtotal = cantidad * precioCompra;
                decimal totalConIVA = cantidad * precioVenta;

                lblTotal.Text =
                    $"Subtotal: ${subtotal:N2} (Costo)\n" +
                    $"Precio de venta (c/u con IVA): ${precioVenta:N0}\n" +
                    $"Total con IVA: ${totalConIVA:N2} (Estimado de Venta)";
            }
            else
            {
                // Mostrar el total de la tabla si hay filas, o el mensaje de solicitud
                if (dgvDetalle.Rows.Count > 0)
                {
                    CalcularTotal();
                }
                else
                {
                    lblTotal.Text = "Ingrese cantidad, precio de compra y categoría";
                }
            }
        }

        // ------------------------------------------------------------
        // 🔹 Lógica de EDICIÓN (ADAPTADA)
        // ------------------------------------------------------------
        private void dgvDetalle_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvDetalle.Rows.Count) return;

            modoEdicion = true;
            filaEditandoIndex = e.RowIndex;
            btnAgregar.Text = "Actualizar";
            CargarCamposParaEdicion(dgvDetalle.Rows[e.RowIndex]);
        }

        private void CargarCamposParaEdicion(DataGridViewRow fila) // Renombrada de LimpiarCamposParaEdicion
        {
            try
            {
                int idCategoria = Convert.ToInt32(fila.Cells["IdCategoria"].Value);
                int idProducto = Convert.ToInt32(fila.Cells["IdProducto"].Value);
                string productoNombre = fila.Cells["Producto"].Value.ToString();
                string categoriaNombre = fila.Cells["Categoria"].Value.ToString();

                // 1. Cargar datos de categoría y producto en los tags y el campo de texto
                DataRow[] resultados = dtProductosCompleto.Select($"idproductos = {idProducto}");

                if (resultados.Length > 0)
                {
                    lblCategoria.Tag = idCategoria;
                    txtProducto.Tag = idProducto;
                    lblCategoria.Text = $"Categoría: {categoriaNombre}";
                    txtProducto.Text = productoNombre;
                }
                else
                {
                    MessageBox.Show("Advertencia: El producto no pudo encontrarse en la lista maestra. Verifique la base de datos.", "Datos Faltantes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    lblCategoria.Tag = null;
                    txtProducto.Tag = null;
                    lblCategoria.Text = "Categoría: ERROR";
                    txtProducto.Text = productoNombre; // Aún mostramos el nombre
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos para edición: " + ex.Message);
            }

            // Mostrar valores en los controles
            txtCantidad.Text = Convert.ToDecimal(fila.Cells["Cantidad"].Value).ToString(CultureInfo.CurrentCulture);
            txtPrecioCompra.Text = Convert.ToDecimal(fila.Cells["PrecioCompra"].Value).ToString(CultureInfo.CurrentCulture);
            CalcularPrecioPrevio(null, null);
        }

        // ------------------------------------------------------------
        // 🔹 Botón AGREGAR/ACTUALIZAR (ADAPTADO)
        // ------------------------------------------------------------
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            // Usamos los Tags para obtener los IDs
            int idProveedor = Convert.ToInt32(comboProveedor.SelectedValue);
            string proveedor = comboProveedor.GetItemText(comboProveedor.SelectedItem);

            int idCategoria = Convert.ToInt32(lblCategoria.Tag);
            string categoria = lblCategoria.Text.Replace("Categoría: ", "").Trim();

            int idProducto = Convert.ToInt32(txtProducto.Tag);
            string producto = txtProducto.Text.Trim();

            decimal cantidad = decimal.Parse(txtCantidad.Text, NumberStyles.Any, CultureInfo.CurrentCulture);
            decimal precioCompra = decimal.Parse(txtPrecioCompra.Text, NumberStyles.Any, CultureInfo.CurrentCulture);

            // Obtener el porcentaje de ganancia desde el diccionario
            decimal porcentajeGanancia = dictPorcentajesGanancia.ContainsKey(idCategoria) ? dictPorcentajesGanancia[idCategoria] : 0m;

            decimal precioVenta = CalcularPrecioVenta(precioCompra, porcentajeGanancia);
            decimal subtotal = cantidad * precioCompra;

            if (modoEdicion)
            {
                // MODO EDICIÓN
                DataGridViewRow fila = dgvDetalle.Rows[filaEditandoIndex];

                foreach (DataGridViewRow r in dgvDetalle.Rows)
                {
                    if (r.Index == filaEditandoIndex) continue;

                    if (Convert.ToInt32(r.Cells["IdProducto"].Value) == idProducto &&
                        Convert.ToInt32(r.Cells["IdProveedor"].Value) == idProveedor)
                    {
                        MessageBox.Show("Este producto ya está agregado en otra fila para este proveedor.");
                        return;
                    }
                }

                fila.Cells["IdProveedor"].Value = idProveedor;
                fila.Cells["Proveedor"].Value = proveedor;
                fila.Cells["IdCategoria"].Value = idCategoria;
                fila.Cells["Categoria"].Value = categoria;
                fila.Cells["IdProducto"].Value = idProducto;
                fila.Cells["Producto"].Value = producto;
                fila.Cells["Cantidad"].Value = cantidad;
                fila.Cells["PrecioCompra"].Value = precioCompra;
                fila.Cells["PrecioVenta"].Value = precioVenta;
                fila.Cells["Subtotal"].Value = subtotal;

                modoEdicion = false;
                filaEditandoIndex = -1;
                btnAgregar.Text = "Agregar";
            }
            else
            {
                // MODO AGREGAR
                foreach (DataGridViewRow fila in dgvDetalle.Rows)
                {
                    if (Convert.ToInt32(fila.Cells["IdProducto"].Value) == idProducto &&
                        Convert.ToInt32(fila.Cells["IdProveedor"].Value) == idProveedor)
                    {
                        MessageBox.Show("Este producto ya fue agregado para este proveedor.");
                        return;
                    }
                }

                if (dgvDetalle.Rows.Count == 0)
                    comboProveedor.Enabled = false;

                // Agregar la fila con valores
                dgvDetalle.Rows.Add(idProveedor, proveedor, idCategoria, categoria, idProducto, producto, cantidad, precioCompra, precioVenta, subtotal);
            }

            CalcularTotal();
            LimpiarCampos();
        }

        // ------------------------------------------------------------
        // 🔹 Botón GUARDAR (SIN MODIFICAR)
        // ------------------------------------------------------------
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (dgvDetalle.Rows.Count == 0)
            {
                MessageBox.Show("No hay productos para guardar.");
                return;
            }

            try
            {
                using (MySqlConnection conexion = Conexion.ObtenerConexion())
                {
                    if (conexion.State != ConnectionState.Open)
                        conexion.Open();

                    using (MySqlTransaction transaccion = conexion.BeginTransaction())
                    {
                        try
                        {
                            decimal totalCompraSinIVA = 0;
                            foreach (DataGridViewRow fila in dgvDetalle.Rows)
                            {
                                totalCompraSinIVA += Convert.ToDecimal(fila.Cells["Subtotal"].Value);
                            }

                            // 1. Insertar en la tabla compras
                            string queryCompra = "INSERT INTO compras (idpersona, idusuario, total, fecha) VALUES (@idPersona, @idUsuario, @total, @fecha)";
                            using (MySqlCommand cmd = new MySqlCommand(queryCompra, conexion, transaccion))
                            {
                                cmd.Parameters.AddWithValue("@idPersona", Convert.ToInt32(dgvDetalle.Rows[0].Cells["IdProveedor"].Value));
                                cmd.Parameters.AddWithValue("@idUsuario", Sesion.IdUsuario);
                                cmd.Parameters.AddWithValue("@total", totalCompraSinIVA);
                                cmd.Parameters.AddWithValue("@fecha", DateTime.Now);
                                cmd.ExecuteNonQuery();
                            }

                            long idCompra = Convert.ToInt64(new MySqlCommand("SELECT LAST_INSERT_ID()", conexion, transaccion).ExecuteScalar());

                            string queryDetalle = "INSERT INTO detalle_compra (idcompra, idproducto, cantidad, precio_compra, precio_venta) VALUES (@idCompra, @idProducto, @cantidad, @precioCompra, @precioVenta)";
                            string queryStock = "UPDATE productos SET stock = stock + @cantidad WHERE idproductos = @idProducto";

                            // 2. Insertar detalles y actualizar stock
                            foreach (DataGridViewRow fila in dgvDetalle.Rows)
                            {
                                int idProducto = Convert.ToInt32(fila.Cells["IdProducto"].Value);
                                // IMPORTANTE: la cantidad debe ser INT para la DB.
                                int cantidad = Convert.ToInt32(Math.Round(Convert.ToDecimal(fila.Cells["Cantidad"].Value)));
                                decimal precioCompra = Convert.ToDecimal(fila.Cells["PrecioCompra"].Value);

                                // LECTURA SEGURA: obtener el valor decimal completo de la celda.
                                decimal precioVenta;
                                object pvObj = fila.Cells["PrecioVenta"].Value;
                                if (pvObj is decimal dec) precioVenta = dec;
                                else if (!decimal.TryParse(pvObj?.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out precioVenta))
                                    precioVenta = Convert.ToDecimal(pvObj, CultureInfo.CurrentCulture);

                                using (MySqlCommand cmd = new MySqlCommand(queryDetalle, conexion, transaccion))
                                {
                                    cmd.Parameters.AddWithValue("@idCompra", idCompra);
                                    cmd.Parameters.AddWithValue("@idProducto", idProducto);
                                    cmd.Parameters.AddWithValue("@cantidad", cantidad);
                                    cmd.Parameters.AddWithValue("@precioCompra", precioCompra);
                                    cmd.Parameters.AddWithValue("@precioVenta", precioVenta);
                                    cmd.ExecuteNonQuery();
                                }

                                using (MySqlCommand cmdStock = new MySqlCommand(queryStock, conexion, transaccion))
                                {
                                    cmdStock.Parameters.AddWithValue("@cantidad", cantidad);
                                    cmdStock.Parameters.AddWithValue("@idProducto", idProducto);
                                    cmdStock.ExecuteNonQuery();
                                }
                            }

                            transaccion.Commit();
                            MessageBox.Show("Compra registrada correctamente. Los precios de venta y stock han sido actualizados. ✅");

                            dgvDetalle.Rows.Clear();
                            lblTotal.Text = "";
                            comboProveedor.Enabled = true;
                            comboProveedor.SelectedIndex = -1;
                            LimpiarCampos(); // Limpiar el resto de campos
                        }
                        catch (Exception ex)
                        {
                            transaccion.Rollback();
                            MessageBox.Show("Error al guardar la compra: " + ex.Message);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión: " + ex.Message);
            }
        }

        // ------------------------------------------------------------
        // 🔹 Botón ELIMINAR (SIN MODIFICAR)
        // ------------------------------------------------------------
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvDetalle.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una fila para eliminar");
                return;
            }

            if (MessageBox.Show("¿Está seguro que desea eliminar la fila seleccionada?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                int selectedIndex = dgvDetalle.SelectedRows[0].Index;
                dgvDetalle.Rows.Remove(dgvDetalle.SelectedRows[0]);
                CalcularTotal();

                if (dgvDetalle.Rows.Count == 0)
                    comboProveedor.Enabled = true;

                if (selectedIndex == filaEditandoIndex)
                {
                    modoEdicion = false;
                    filaEditandoIndex = -1;
                    btnAgregar.Text = "Agregar";
                    LimpiarCampos();
                }
            }
        }

        // ------------------------------------------------------------
        // 🔹 Total y Limpieza (ADAPTADA)
        // ------------------------------------------------------------
        private void CalcularTotal()
        {
            decimal total = 0;
            decimal costo = 0;
            foreach (DataGridViewRow row in dgvDetalle.Rows)
            {
                costo += Convert.ToDecimal(row.Cells["Subtotal"].Value);
                total += Convert.ToDecimal(row.Cells["Cantidad"].Value) *
                            Convert.ToDecimal(row.Cells["PrecioVenta"].Value);
            }
            lblTotal.Text = $"Costo Total (sin IVA): ${costo:N2}\n" +
                            $"Venta Total (con IVA): ${total:N2}";
        }

        private bool ValidarCampos()
        {
            if (comboProveedor.SelectedIndex == -1) { MessageBox.Show("Seleccione un proveedor"); return false; }
            if (txtProducto.Tag == null || !int.TryParse(txtProducto.Tag.ToString(), out _)) { MessageBox.Show("Seleccione un producto válido de la lista."); return false; }
            if (!decimal.TryParse(txtCantidad.Text, NumberStyles.Any, CultureInfo.CurrentCulture, out decimal cantidad) || cantidad <= 0) { MessageBox.Show("Ingrese una cantidad válida y mayor a cero"); return false; }
            if (!decimal.TryParse(txtPrecioCompra.Text, NumberStyles.Any, CultureInfo.CurrentCulture, out decimal precioCompra) || precioCompra <= 0) { MessageBox.Show("Ingrese un precio de compra válido y mayor a cero"); return false; }
            return true;
        }

        private void LimpiarCampos()
        {
            // Se limpian los campos de detalle y los tags asociados
            txtProducto.Clear();
            txtProducto.Tag = null;
            lblCategoria.Text = "Categoría: N/A";
            lblCategoria.Tag = null;
            txtCantidad.Clear();
            txtPrecioCompra.Clear();

            if (dgvDetalle.Rows.Count == 0)
            {
                lblTotal.Text = "Ingrese producto, cantidad y precio de compra";
            }

            modoEdicion = false;
            filaEditandoIndex = -1;
            btnAgregar.Text = "Agregar";
        }

        private void lblProveedor_Click(object sender, EventArgs e)
        {

        }

        private void comboProveedor_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // El helper ObtenerIdProductoPorNombre ya no es necesario gracias a los Tags.
    }
}