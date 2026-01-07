using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace kiosco
{
    public partial class FormPersonas : Form
    {
        public event Action ClienteGuardado;
        public event Action cerrarPanelNuevoCliente;

        public FormPersonas(bool marcarCliente = false)
        {
            InitializeComponent();
            InicializarTipoDocumento();
            InicializarFiltros();
            CargarPersonas();

            if (marcarCliente)
            {
                chkCliente.Checked = true;
            }
        }

        // ========================================================
        // 🔹 Inicializar ComboBox de tipo de documento
        // ========================================================
        private void InicializarTipoDocumento()
        {
            cmbTipoDoc.Items.Clear();
            cmbTipoDoc.Items.Add("DNI");
            cmbTipoDoc.Items.Add("CUIL");
            cmbTipoDoc.Items.Add("CUIT");
            cmbTipoDoc.Items.Add("Pasaporte");
            cmbTipoDoc.SelectedIndex = 0;
        }

        // ========================================================
        // 🔹 Inicializar ComboBox de filtro (Cliente / Proveedor / Empleado)
        // ========================================================
        private void InicializarFiltros()
        {
            cmbFiltroTipo.Items.Clear();
            cmbFiltroTipo.Items.Add("Todos");
            cmbFiltroTipo.Items.Add("Cliente");
            cmbFiltroTipo.Items.Add("Proveedor");
            cmbFiltroTipo.Items.Add("Empleado");
            cmbFiltroTipo.SelectedIndex = 0;

            // Evento para actualizar resultados al cambiar el filtro
            cmbFiltroTipo.SelectedIndexChanged += (s, e) => AplicarFiltros();
            txtBuscarNombre.TextChanged += (s, e) => AplicarFiltros();
        }

        // ========================================================
        // 🔹 Cargar todas las personas o filtradas
        // ========================================================
        private void CargarPersonas(string filtroTipo = "Todos", string nombre = "")
        {
            string queryBase = @"SELECT idpersona, nombre, email, tipo_documento, nro_documento,
                                telefono, direccion, empleado, cliente, proveedor
                                FROM persona WHERE 1=1";

            // Filtro por tipo
            if (filtroTipo == "Cliente")
                queryBase += " AND cliente = 1";
            else if (filtroTipo == "Proveedor")
                queryBase += " AND proveedor = 1";
            else if (filtroTipo == "Empleado")
                queryBase += " AND empleado = 1";

            // Filtro por nombre
            if (!string.IsNullOrWhiteSpace(nombre))
                queryBase += " AND nombre LIKE @nombre";

            queryBase += " ORDER BY idpersona DESC";

            using (MySqlConnection conexion = Conexion.ObtenerConexion())
            using (MySqlCommand cmd = new MySqlCommand(queryBase, conexion))
            {
                if (!string.IsNullOrWhiteSpace(nombre))
                    cmd.Parameters.AddWithValue("@nombre", "%" + nombre + "%");

                using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvPersonas.DataSource = dt;

                    dgvPersonas.Columns["idpersona"].Visible = false;
                    dgvPersonas.Columns["nombre"].HeaderText = "Nombre";
                    dgvPersonas.Columns["email"].HeaderText = "Email";
                    dgvPersonas.Columns["tipo_documento"].HeaderText = "Tipo Doc";
                    dgvPersonas.Columns["nro_documento"].HeaderText = "N° Doc";
                    dgvPersonas.Columns["telefono"].HeaderText = "Teléfono";
                    dgvPersonas.Columns["direccion"].HeaderText = "Dirección";
                    // 🔹 Ocultar las columnas booleanas (1 o 0)
                    dgvPersonas.Columns["empleado"].Visible = false;
                    dgvPersonas.Columns["cliente"].Visible = false;
                    dgvPersonas.Columns["proveedor"].Visible = false;
                }
            }
        }

        // ========================================================
        // 🔹 Aplica los filtros activos (tipo + nombre)
        // ========================================================
        private void AplicarFiltros()
        {
            string tipo = cmbFiltroTipo.SelectedItem?.ToString() ?? "Todos";
            string nombre = txtBuscarNombre.Text.Trim();
            CargarPersonas(tipo, nombre);
        }

        // ========================================================
        // 🔹 CRUD (Agregar, Editar, Eliminar)
        // ========================================================

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string email = txtEmail.Text.Trim();
            string tipoDoc = cmbTipoDoc.SelectedItem.ToString();
            string nroDoc = txtDocumento.Text.Trim();
            string tel = txtTelefono.Text.Trim();
            string dir = txtDireccion.Text.Trim();

            int esEmpleado = chkEmpleado.Checked ? 1 : 0;
            int esCliente = chkCliente.Checked ? 1 : 0;
            int esProveedor = chkProveedor.Checked ? 1 : 0;

            if (nombre == "" || nroDoc == "")
            {
                MessageBox.Show("Nombre y documento son obligatorios.");
                return;
            }

            string query = @"INSERT INTO persona 
                            (nombre, email, tipo_documento, nro_documento, telefono, direccion, 
                             empleado, cliente, proveedor)
                             VALUES 
                            (@nombre, @email, @tipoDoc, @nroDoc, @tel, @dir, @empleado, @cliente, @proveedor)";

            using (MySqlConnection conn = Conexion.ObtenerConexion())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@tipoDoc", tipoDoc);
                cmd.Parameters.AddWithValue("@nroDoc", nroDoc);
                cmd.Parameters.AddWithValue("@tel", tel);
                cmd.Parameters.AddWithValue("@dir", dir);
                cmd.Parameters.AddWithValue("@empleado", esEmpleado);
                cmd.Parameters.AddWithValue("@cliente", esCliente);
                cmd.Parameters.AddWithValue("@proveedor", esProveedor);
                cmd.ExecuteNonQuery();
            }

            ClienteGuardado?.Invoke();
            LimpiarCampos();
            AplicarFiltros();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvPersonas.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvPersonas.CurrentRow.Cells["idpersona"].Value);
            string nombre = txtNombre.Text.Trim();
            string email = txtEmail.Text.Trim();
            string tipoDoc = cmbTipoDoc.SelectedItem.ToString();
            string nroDoc = txtDocumento.Text.Trim();
            string tel = txtTelefono.Text.Trim();
            string dir = txtDireccion.Text.Trim();

            int esEmpleado = chkEmpleado.Checked ? 1 : 0;
            int esCliente = chkCliente.Checked ? 1 : 0;
            int esProveedor = chkProveedor.Checked ? 1 : 0;

            string query = @"UPDATE persona SET 
                             nombre = @nombre, email = @email, tipo_documento = @tipoDoc, 
                             nro_documento = @nroDoc, telefono = @tel, direccion = @dir, 
                             empleado = @empleado, cliente = @cliente, proveedor = @proveedor
                             WHERE idpersona = @id";

            using (MySqlConnection conn = Conexion.ObtenerConexion())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@tipoDoc", tipoDoc);
                cmd.Parameters.AddWithValue("@nroDoc", nroDoc);
                cmd.Parameters.AddWithValue("@tel", tel);
                cmd.Parameters.AddWithValue("@dir", dir);
                cmd.Parameters.AddWithValue("@empleado", esEmpleado);
                cmd.Parameters.AddWithValue("@cliente", esCliente);
                cmd.Parameters.AddWithValue("@proveedor", esProveedor);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            LimpiarCampos();
            AplicarFiltros();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvPersonas.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvPersonas.CurrentRow.Cells["idpersona"].Value);
            DialogResult r = MessageBox.Show("¿Eliminar esta persona?", "Confirmar", MessageBoxButtons.YesNo);
            if (r != DialogResult.Yes) return;

            string query = "DELETE FROM persona WHERE idpersona = @id";

            using (MySqlConnection conn = Conexion.ObtenerConexion())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            LimpiarCampos();
            AplicarFiltros();
        }

        private void dgvPersonas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvPersonas.Rows[e.RowIndex];

                txtNombre.Text = fila.Cells["nombre"].Value.ToString();
                txtEmail.Text = fila.Cells["email"].Value.ToString();
                cmbTipoDoc.SelectedItem = fila.Cells["tipo_documento"].Value.ToString();
                txtDocumento.Text = fila.Cells["nro_documento"].Value.ToString();
                txtTelefono.Text = fila.Cells["telefono"].Value.ToString();
                txtDireccion.Text = fila.Cells["direccion"].Value.ToString();

                chkEmpleado.Checked = Convert.ToBoolean(fila.Cells["empleado"].Value);
                chkCliente.Checked = Convert.ToBoolean(fila.Cells["cliente"].Value);
                chkProveedor.Checked = Convert.ToBoolean(fila.Cells["proveedor"].Value);
            }
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtEmail.Clear();
            cmbTipoDoc.SelectedIndex = 0;
            txtDocumento.Clear();
            txtTelefono.Clear();
            txtDireccion.Clear();
            chkEmpleado.Checked = false;
            chkCliente.Checked = false;
            chkProveedor.Checked = false;
        }

        private void btnVolver_Click_1(object sender, EventArgs e)
        {
            this.Close();
            cerrarPanelNuevoCliente?.Invoke();
        }
    }
}
