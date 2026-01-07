using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace kiosco
{
    public partial class FormProductos : Form
    {
        public FormProductos()
        {
            InitializeComponent();
            // Eventos
            this.Load += FormProductos_Load;
            dgvProductos.CellClick += dgvProductos_CellClick;
            btnAgregar.Click += btnAgregar_Click;
            btnEditar.Click += btnEditar_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnVolver.Click += btnVolver_Click;
        }

        public class ComboBoxItem
        {
            public string Text { get; set; }
            public int Value { get; set; }

            public ComboBoxItem(string text, int value)
            {
                Text = text;
                Value = value;
            }

            public override string ToString()
            {
                return Text;
            }
        }

        private void FormProductos_Load(object sender, EventArgs e)
        {
            CargarCategorias();
            CargarProveedores();
            CargarProductos();
            LimpiarCampos();
        }

        private void CargarCategorias()
        {
            cmbCategoria.Items.Clear();
            string query = "SELECT idcategoria, nombre FROM categoria ORDER BY nombre";

            using (MySqlConnection conn = Conexion.ObtenerConexion())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            using (MySqlDataReader dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                    cmbCategoria.Items.Add(new ComboBoxItem(dr["nombre"].ToString(), Convert.ToInt32(dr["idcategoria"])));
            }
            if (cmbCategoria.Items.Count > 0) cmbCategoria.SelectedIndex = 0;
        }

        private void CargarProveedores()
        {
            cmbProveedor.Items.Clear();
            string query = "SELECT idpersona, nombre FROM persona WHERE proveedor = 1 ORDER BY nombre";

            using (MySqlConnection conn = Conexion.ObtenerConexion())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            using (MySqlDataReader dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                    cmbProveedor.Items.Add(new ComboBoxItem(dr["nombre"].ToString(), Convert.ToInt32(dr["idpersona"])));
            }
            if (cmbProveedor.Items.Count > 0) cmbProveedor.SelectedIndex = 0;
        }

        /// <summary>
        /// Carga productos y trae el último precio de venta desde detalle_compra (subconsulta).
        /// </summary>
        private void CargarProductos()
        {
            string query = @"
                                SELECT 
                                    p.idproductos,
                                    p.codigo_barra,
                                    p.nombre,
                                    p.stock,
                                    c.nombre AS categoria,
                                    pr.nombre AS proveedor,
                                    (
                                        SELECT dc.precio_venta
                                        FROM detalle_compra dc
                                        JOIN compras co ON co.idcompras = dc.idcompra OR co.idcompras = dc.idcompra
                                        WHERE dc.idproducto = p.idproductos OR dc.idproducto = p.idproductos
                                        ORDER BY co.fecha DESC
                                        LIMIT 1
                                    ) AS precio_venta_ultimo
                                FROM productos p
                                INNER JOIN categoria c ON p.idcategoria = c.idcategoria
                                LEFT JOIN persona pr ON p.idproveedor = pr.idpersona
                                ORDER BY p.idproductos DESC;
                                ";

            // IMPORTANTE: arriba hay la subconsulta. Si tu columna en detalle_compra se llama 'idproducto' o 'idproductos', ajustá la condición.
            // En tu schema original detalle_compra tiene idproducto (verék). Adaptá si es idproductos.

            using (MySqlConnection conn = Conexion.ObtenerConexion())
            using (MySqlDataAdapter da = new MySqlDataAdapter(query, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvProductos.DataSource = dt;

                // Cabeceras limpias
                if(dgvProductos.Columns.Contains("idproductos"))
{
                    dgvProductos.Columns["idproductos"].Visible = false;
                }
                if (dgvProductos.Columns.Contains("nombre")) dgvProductos.Columns["nombre"].HeaderText = "Nombre";
                if (dgvProductos.Columns.Contains("stock")) dgvProductos.Columns["stock"].HeaderText = "Stock";
                if (dgvProductos.Columns.Contains("categoria")) dgvProductos.Columns["categoria"].HeaderText = "Categoría";
                if (dgvProductos.Columns.Contains("proveedor")) dgvProductos.Columns["proveedor"].HeaderText = "Proveedor";
                if (dgvProductos.Columns.Contains("precio_venta_ultimo")) dgvProductos.Columns["precio_venta_ultimo"].HeaderText = "Últ. Precio Venta";
                if (dgvProductos.Columns.Contains("codigo_barra")) dgvProductos.Columns["codigo_barra"].HeaderText = "Codigo de barra";
            }
        }

        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvProductos.Rows[e.RowIndex];

            txtNombre.Text = row.Cells["nombre"].Value?.ToString() ?? "";
            txtStock.Text = row.Cells["stock"].Value?.ToString() ?? "";

            string nombreCat = row.Cells["categoria"].Value?.ToString() ?? "";
            if (!string.IsNullOrEmpty(nombreCat))
                cmbCategoria.SelectedIndex = cmbCategoria.FindStringExact(nombreCat);

            string nombreProv = row.Cells["proveedor"].Value?.ToString() ?? "";
            if (!string.IsNullOrEmpty(nombreProv))
                cmbProveedor.SelectedIndex = cmbProveedor.FindStringExact(nombreProv);

            
            txtCodBarra.Text = row.Cells["codigo_barra"].Value?.ToString() ?? "";
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!ValidarCamposBasicos()) return;
  
            string nombre = txtNombre.Text.Trim();
            string codBarra = txtCodBarra.Text.Trim();
            int stock = int.Parse(txtStock.Text.Trim());
            int idCategoria = ((ComboBoxItem)cmbCategoria.SelectedItem).Value;
            int idProveedor = ((ComboBoxItem)cmbProveedor.SelectedItem).Value;

            string query = @"INSERT INTO productos (codigo_barra, nombre, stock, idcategoria, idproveedor)
                         VALUES (@codBarra, @nombre, @stock, @idcategoria, @idproveedor)";

            using (MySqlConnection conn = Conexion.ObtenerConexion())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {

                cmd.Parameters.AddWithValue("@codBarra", codBarra);
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@stock", stock);
                cmd.Parameters.AddWithValue("@idcategoria", idCategoria);
                cmd.Parameters.AddWithValue("@idproveedor", idProveedor);
                cmd.ExecuteNonQuery();
            }

            LimpiarCampos();
            CargarProductos();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un producto.");
                return;
            }
            if (!ValidarCamposBasicos()) return;

            int idProducto = Convert.ToInt32(dgvProductos.CurrentRow.Cells["idproductos"].Value);
            string nombre = txtNombre.Text.Trim();
            string codBarra = txtCodBarra.Text.Trim();
            int stock = int.Parse(txtStock.Text.Trim());
            int idCategoria = ((ComboBoxItem)cmbCategoria.SelectedItem).Value;
            int idProveedor = ((ComboBoxItem)cmbProveedor.SelectedItem).Value;
            decimal nuevoPrecioVenta = 0;

            using (MySqlConnection conn = Conexion.ObtenerConexion())
            {
                
                MySqlTransaction trans = conn.BeginTransaction();

                try
                {
                    // 1️⃣ Actualizar datos del producto
                    string queryProducto = @"UPDATE productos
                                     SET codigo_barra=@codBarra, nombre=@nombre, stock=@stock, 
                                         idcategoria=@idcategoria, idproveedor=@idproveedor
                                     WHERE idproductos=@id";

                    using (MySqlCommand cmd = new MySqlCommand(queryProducto, conn, trans))
                    {
                        cmd.Parameters.AddWithValue("@codBarra", codBarra);
                        cmd.Parameters.AddWithValue("@nombre", nombre);
                        cmd.Parameters.AddWithValue("@stock", stock);
                        cmd.Parameters.AddWithValue("@idcategoria", idCategoria);
                        cmd.Parameters.AddWithValue("@idproveedor", idProveedor);
                        cmd.Parameters.AddWithValue("@id", idProducto);
                        cmd.ExecuteNonQuery();
                    }

                    // 2️⃣ Si se cambió el precio, actualizamos el último registro de detalle_compra
                    if (nuevoPrecioVenta > 0)
                    {
                        int idDetalle = 0;

                        // 🔹 Primero obtenemos el iddetalle_compra más reciente
                        string querySelect = @"
                    SELECT dc.iddetalle_compra
                    FROM detalle_compra dc
                    JOIN compras co ON co.idcompras = dc.idcompra
                    WHERE dc.idproducto = @idProducto
                    ORDER BY co.fecha DESC
                    LIMIT 1;";

                        using (MySqlCommand cmdSel = new MySqlCommand(querySelect, conn, trans))
                        {
                            cmdSel.Parameters.AddWithValue("@idProducto", idProducto);
                            object result = cmdSel.ExecuteScalar();
                            if (result != null)
                                idDetalle = Convert.ToInt32(result);
                        }

                        // 🔹 Luego actualizamos el precio_venta solo si existe un detalle
                        if (idDetalle > 0)
                        {
                            string queryUpdate = "UPDATE detalle_compra SET precio_venta = @nuevoPrecio WHERE iddetalle_compra = @idDetalle";
                            using (MySqlCommand cmdUpd = new MySqlCommand(queryUpdate, conn, trans))
                            {
                                cmdUpd.Parameters.AddWithValue("@nuevoPrecio", nuevoPrecioVenta);
                                cmdUpd.Parameters.AddWithValue("@idDetalle", idDetalle);
                                cmdUpd.ExecuteNonQuery();
                            }
                        }
                        // 3️⃣ Actualizar precio en ventas con cuenta corriente pendientes
                        string queryActualizarDetalleVenta = @"
                            UPDATE detalle_venta dv
                            JOIN ventas v ON dv.idventa = v.idventas
                            SET dv.precio = @nuevoPrecio
                            WHERE dv.idproducto = @idProducto
                              AND v.metodo_pago = 'Cuenta Corriente'
                              AND v.cuenta_cancelada = 0;";

                        using (MySqlCommand cmdDetalle = new MySqlCommand(queryActualizarDetalleVenta, conn, trans))
                        {
                            cmdDetalle.Parameters.AddWithValue("@nuevoPrecio", nuevoPrecioVenta);
                            cmdDetalle.Parameters.AddWithValue("@idProducto", idProducto);
                            cmdDetalle.ExecuteNonQuery();
                        }
                        // 4️⃣ Recalcular total de ventas afectadas
                        string queryActualizarTotal = @"
                            UPDATE ventas v
                            SET v.total = (
                                SELECT SUM(dv.cantidad * dv.precio)
                                FROM detalle_venta dv
                                WHERE dv.idventa = v.idventas
                            )
                            WHERE v.metodo_pago = 'Cuenta Corriente'
                              AND v.cuenta_cancelada = 0
                              AND EXISTS (
                                  SELECT 1 FROM detalle_venta d2
                                  WHERE d2.idventa = v.idventas
                                  AND d2.idproducto = @idProducto
                              );";

                        using (MySqlCommand cmdTotal = new MySqlCommand(queryActualizarTotal, conn, trans))
                        {
                            cmdTotal.Parameters.AddWithValue("@idProducto", idProducto);
                            cmdTotal.ExecuteNonQuery();
                        }

                    }

                    trans.Commit();
                    MessageBox.Show("Producto actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    MessageBox.Show("Error al actualizar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            LimpiarCampos();
            CargarProductos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un producto.");
                return;
            }

            int id = Convert.ToInt32(dgvProductos.CurrentRow.Cells["idproductos"].Value);
            var r = MessageBox.Show("¿Eliminar este producto?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;

            string query = "DELETE FROM productos WHERE idproductos=@id";

            try
            {
                using (MySqlConnection conn = Conexion.ObtenerConexion())
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                LimpiarCampos();
                CargarProductos();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("No se puede eliminar el producto porque tiene movimientos asociados.\n" + ex.Message,
                                "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private bool ValidarCamposBasicos()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese el nombre del producto.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtStock.Text) || !int.TryParse(txtStock.Text, out _))
            {
                MessageBox.Show("Ingrese un stock válido (número entero).");
                return false;
            }
            if (cmbCategoria.SelectedItem == null)
            {
                MessageBox.Show("Seleccione una categoría.");
                return false;
            }
            if (cmbProveedor.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un proveedor.");
                return false;
            }
            return true;
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtStock.Clear();
            txtCodBarra.Clear();
            if (cmbCategoria.Items.Count > 0) cmbCategoria.SelectedIndex = 0;
            if (cmbProveedor.Items.Count > 0) cmbProveedor.SelectedIndex = 0;
            dgvProductos.ClearSelection();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCodBarra_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblCodBarra_Click(object sender, EventArgs e)
        {

        }

        private void txtPrecioVenta_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
