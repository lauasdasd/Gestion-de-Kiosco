using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace kiosco
{
    public partial class formGestionPrecio : Form
    {
        public formGestionPrecio()
        {
            InitializeComponent();
            CargarCategorias();
            CargarProveedores();
            CargarProductos();
            ConfigurarComboBoxes();
        }

        private void ConfigurarComboBoxes()
        {
            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDown;
            cmbProveedor.DropDownStyle = ComboBoxStyle.DropDown;
            cmbProducto.DropDownStyle = ComboBoxStyle.DropDown;

            cmbCategoria.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbCategoria.AutoCompleteSource = AutoCompleteSource.ListItems;

            cmbProveedor.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbProveedor.AutoCompleteSource = AutoCompleteSource.ListItems;

            cmbProducto.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbProducto.AutoCompleteSource = AutoCompleteSource.ListItems;
        }

        private void CargarCategorias()
        {
            using (var conexion = Conexion.ObtenerConexion())
            {
                MySqlCommand cmd = new MySqlCommand("SELECT idcategoria, nombre FROM categoria", conexion);
                MySqlDataReader dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(dr);

                cmbCategoria.DataSource = dt;
                cmbCategoria.DisplayMember = "nombre";
                cmbCategoria.ValueMember = "idcategoria";
                cmbCategoria.SelectedIndex = -1;
            }
        }

        private void CargarProveedores()
        {
            using (var conexion = Conexion.ObtenerConexion())
            {
                MySqlCommand cmd = new MySqlCommand("SELECT idpersona, nombre FROM persona WHERE proveedor = 1", conexion);
                MySqlDataReader dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(dr);

                cmbProveedor.DataSource = dt;
                cmbProveedor.DisplayMember = "nombre";
                cmbProveedor.ValueMember = "idpersona";
                cmbProveedor.SelectedIndex = -1;
            }
        }

        private void CargarProductos()
        {
            using (var conexion = Conexion.ObtenerConexion())
            {
                MySqlCommand cmd = new MySqlCommand("SELECT idproductos, nombre FROM productos", conexion);
                MySqlDataReader dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(dr);

                cmbProducto.DataSource = dt;
                cmbProducto.DisplayMember = "nombre";
                cmbProducto.ValueMember = "idproductos";
                cmbProducto.SelectedIndex = -1;
            }
        }

        private void btnBuscar_Click_1(object sender, EventArgs e)
        {
            CargarProductosFiltrados();
        }

        private void CargarProductosFiltrados()
        {
            string query = @"
        SELECT 
          p.idproductos AS ID,
          p.nombre       AS Nombre,
          c.nombre       AS Categoria,
          per.nombre     AS Proveedor,
          (
            SELECT dc.precio_venta
            FROM detalle_compra dc
            JOIN compras co ON co.idcompras = dc.idcompra
            WHERE dc.idproducto = p.idproductos
            ORDER BY co.fecha DESC
            LIMIT 1
          ) AS `Precio Actual`
        FROM productos p
        INNER JOIN categoria c ON p.idcategoria = c.idcategoria
        LEFT JOIN persona per ON p.idproveedor = per.idpersona
        WHERE 1=1
    ";

            // 🔹 Agregamos los filtros dinámicamente
            if (cmbCategoria.SelectedIndex != -1)
                query += " AND p.idcategoria = @idcategoria";

            if (cmbProveedor.SelectedIndex != -1)
                query += " AND p.idproveedor = @idproveedor";

            if (cmbProducto.SelectedIndex != -1)
                query += " AND p.idproductos = @idproducto";

            using (var conexion = Conexion.ObtenerConexion())
            {
                MySqlCommand cmd = new MySqlCommand(query, conexion);

                if (cmbCategoria.SelectedIndex != -1)
                    cmd.Parameters.AddWithValue("@idcategoria", cmbCategoria.SelectedValue);

                if (cmbProveedor.SelectedIndex != -1)
                    cmd.Parameters.AddWithValue("@idproveedor", cmbProveedor.SelectedValue);

                if (cmbProducto.SelectedIndex != -1)
                    cmd.Parameters.AddWithValue("@idproducto", cmbProducto.SelectedValue);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvProductos.DataSource = dt;
            }
        }


        private void btnAplicarCambios_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPorcentaje.Text))
            {
                MessageBox.Show("Debe ingresar un porcentaje.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvProductos.Rows.Count == 0)
            {
                MessageBox.Show("No hay productos cargados para actualizar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPorcentaje.Text, out decimal porcentaje))
            {
                MessageBox.Show("El porcentaje ingresado no es válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            porcentaje = porcentaje / 100; // Convertimos a decimal (ej: 10% = 0.10)

            using (var conexion = Conexion.ObtenerConexion())
            {
                foreach (DataGridViewRow row in dgvProductos.Rows)
                {
                    int idProducto = Convert.ToInt32(row.Cells["ID"].Value);
                    decimal precioActual = Convert.ToDecimal(row.Cells["Precio Actual"].Value);
                    decimal nuevoPrecio = precioActual + (precioActual * porcentaje);

                    string query = @"UPDATE detalle_compra 
                                     SET precio_venta = @nuevoPrecio
                                     WHERE idproducto = @idproducto";

                    MySqlCommand cmd = new MySqlCommand(query, conexion);
                    cmd.Parameters.AddWithValue("@nuevoPrecio", nuevoPrecio);
                    cmd.Parameters.AddWithValue("@idproducto", idProducto);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Los precios fueron actualizados correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            CargarProductosFiltrados();
        }

        private void btnVolver_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLimpiarFiltros_Click(object sender, EventArgs e)
        {
            // Limpiar selección de los ComboBox
            cmbCategoria.SelectedIndex = -1;
            cmbProveedor.SelectedIndex = -1;
            cmbProducto.SelectedIndex = -1;

            // Limpiar texto ingresado (si el usuario había escrito algo)
            cmbCategoria.Text = string.Empty;
            cmbProveedor.Text = string.Empty;
            cmbProducto.Text = string.Empty;

            // Limpiar el TextBox de porcentaje
            txtPorcentaje.Text = string.Empty;

            // Limpiar el DataGridView
            dgvProductos.DataSource = null;
            dgvProductos.Rows.Clear();

            // Opcional: mostrar un mensaje o simplemente resetear en silencio
        }

    }
}
