using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace kiosco
{
    public partial class FormCategorias : Form
    {
        public FormCategorias()
        {
            InitializeComponent();
            CargarCategorias();
            ConfigurarAutoCompletar();
            dgvCategorias.CellClick += dgvCategorias_CellClick;
        }

        // ========================================================
        // 🔹 Cargar categorías al DataGridView
        // ========================================================
        private void CargarCategorias()
        {
            try
            {
                string query = "SELECT idcategoria, nombre, porcentaje_ganancia FROM categoria ORDER BY idcategoria DESC";
                using (MySqlConnection conn = Conexion.ObtenerConexion())
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvCategorias.DataSource = dt;

                    dgvCategorias.Columns["idcategoria"].Visible = false;
                    dgvCategorias.Columns["nombre"].HeaderText = "Nombre de categoría";
                    dgvCategorias.Columns["porcentaje_ganancia"].HeaderText = "Porcentaje de ganancia (%)";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar categorías: " + ex.Message);
            }
        }

        // ========================================================
        // 🔹 Configurar autocompletado del TextBox con los nombres existentes
        // ========================================================
        private void ConfigurarAutoCompletar()
        {
            try
            {
                using (MySqlConnection conn = Conexion.ObtenerConexion())
                using (MySqlCommand cmd = new MySqlCommand("SELECT nombre FROM categoria", conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    AutoCompleteStringCollection lista = new AutoCompleteStringCollection();

                    while (reader.Read())
                    {
                        lista.Add(reader.GetString("nombre"));
                    }

                    txtNombre.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                    txtNombre.AutoCompleteSource = AutoCompleteSource.CustomSource;
                    txtNombre.AutoCompleteCustomSource = lista;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al configurar autocompletado: " + ex.Message);
            }
        }

        // ========================================================
        // 🔹 Verificar si ya existe una categoría con ese nombre
        // ========================================================
        private bool CategoriaExiste(string nombre)
        {
            using (MySqlConnection conn = Conexion.ObtenerConexion())
            {
                string query = "SELECT COUNT(*) FROM categoria WHERE nombre = @nombre";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        // ========================================================
        // 🔹 Botón AGREGAR
        // ========================================================
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            decimal porcentaje;

            if (nombre == "" || !decimal.TryParse(txtGanancia.Text.Trim(), out porcentaje))
            {
                MessageBox.Show("Complete todos los campos correctamente (el porcentaje debe ser un número).");
                return;
            }

            // Verificar duplicado
            if (CategoriaExiste(nombre))
            {
                MessageBox.Show("Ya existe una categoría con ese nombre.", "Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "INSERT INTO categoria (nombre, porcentaje_ganancia) VALUES (@nombre, @porcentaje)";
            using (MySqlConnection conn = Conexion.ObtenerConexion())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@porcentaje", porcentaje);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Categoría agregada correctamente.");
            txtNombre.Clear();
            txtGanancia.Clear();
            CargarCategorias();
            ConfigurarAutoCompletar(); // 🔁 actualizar autocompletado
        }

        // ========================================================
        // 🔹 Botón EDITAR
        // ========================================================
        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una categoría para editar.");
                return;
            }

            int id = Convert.ToInt32(dgvCategorias.CurrentRow.Cells["idcategoria"].Value);
            string nombre = txtNombre.Text.Trim();
            decimal porcentaje;

            if (nombre == "" || !decimal.TryParse(txtGanancia.Text.Trim(), out porcentaje))
            {
                MessageBox.Show("Complete todos los campos correctamente (el porcentaje debe ser un número).");
                return;
            }

            // Evitar duplicado en otra categoría
            using (MySqlConnection conn = Conexion.ObtenerConexion())
            {
                string checkQuery = "SELECT COUNT(*) FROM categoria WHERE nombre=@nombre AND idcategoria<>@id";
                using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@nombre", nombre);
                    checkCmd.Parameters.AddWithValue("@id", id);
                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (count > 0)
                    {
                        MessageBox.Show("Ya existe otra categoría con ese nombre.", "Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }

            string query = "UPDATE categoria SET nombre=@nombre, porcentaje_ganancia=@porcentaje WHERE idcategoria=@id";
            using (MySqlConnection conn = Conexion.ObtenerConexion())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@porcentaje", porcentaje);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Categoría actualizada correctamente.");
            txtNombre.Clear();
            txtGanancia.Clear();
            CargarCategorias();
            ConfigurarAutoCompletar();
        }

        // ========================================================
        // 🔹 Botón ELIMINAR
        // ========================================================
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una categoría para eliminar.");
                return;
            }

            int id = Convert.ToInt32(dgvCategorias.CurrentRow.Cells["idcategoria"].Value);
            DialogResult confirm = MessageBox.Show("¿Seguro que desea eliminar esta categoría?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            string query = "DELETE FROM categoria WHERE idcategoria=@id";
            using (MySqlConnection conn = Conexion.ObtenerConexion())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Categoría eliminada correctamente.");
            txtNombre.Clear();
            txtGanancia.Clear();
            CargarCategorias();
            ConfigurarAutoCompletar();
        }

        // ========================================================
        // 🔹 Autocompletar los textbox al hacer clic en una fila
        // ========================================================
        private void dgvCategorias_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvCategorias.CurrentRow != null)
            {
                txtNombre.Text = dgvCategorias.CurrentRow.Cells["nombre"].Value.ToString();
                txtGanancia.Text = dgvCategorias.CurrentRow.Cells["porcentaje_ganancia"].Value.ToString();
            }
        }
        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
