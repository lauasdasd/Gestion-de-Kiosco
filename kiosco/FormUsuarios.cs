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
    public partial class FormUsuarios : Form
    {
        public FormUsuarios()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (cmbEmpleados.SelectedItem == null || txtClave.Text.Trim() == "")
            {
                MessageBox.Show("Debe seleccionar un empleado y escribir una clave.");
                return;
            }

            ComboBoxItem item = (ComboBoxItem)cmbEmpleados.SelectedItem;
            int idpersona = item.Value;
            string clave = txtClave.Text.Trim();
            string rol = cmbRol.SelectedItem.ToString();

            string query = @"INSERT INTO usuarios (clave, idpersona, rol) 
                     VALUES (@clave, @idpersona, @rol)";

            using (MySqlConnection conn = Conexion.ObtenerConexion())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@clave", clave);
                cmd.Parameters.AddWithValue("@idpersona", idpersona);
                cmd.Parameters.AddWithValue("@rol", rol);
                cmd.ExecuteNonQuery();
            }

            txtClave.Clear();
            CargarEmpleadosDisponibles();
            CargarUsuarios();
        }

        private void FormUsuarios_Load(object sender, EventArgs e)
        {
            CargarEmpleadosDisponibles();
            CargarRoles();
            CargarUsuarios();
        }

        private void CargarEmpleadosDisponibles()
        {
            cmbEmpleados.Items.Clear();

            string query = @"
                            SELECT p.idpersona, p.nombre 
                            FROM persona p
                            WHERE p.empleado = 1 AND p.idpersona NOT IN (
                                SELECT idpersona FROM usuarios
                            )";

            using (MySqlConnection conn = Conexion.ObtenerConexion())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    // Combina id y nombre en el ComboBox
                    cmbEmpleados.Items.Add(new ComboBoxItem(
                        reader["nombre"].ToString(),
                        Convert.ToInt32(reader["idpersona"])
                    ));
                }
            }

            if (cmbEmpleados.Items.Count > 0)
                cmbEmpleados.SelectedIndex = 0;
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

        private void CargarRoles()
        {
            cmbRol.Items.Clear();
            cmbRol.Items.Add("admin");
            cmbRol.Items.Add("cajero");
            cmbRol.SelectedIndex = 0;
        }

        private void CargarUsuarios()
        {
            string query = @"
                            SELECT u.idusuarios, p.nombre, p.email, p.nro_documento, u.rol
                            FROM usuarios u
                            INNER JOIN persona p ON u.idpersona = p.idpersona
                            ORDER BY u.idusuarios DESC";

            using (MySqlConnection conn = Conexion.ObtenerConexion())
            using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn))
            {
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvUsuarios.DataSource = dt;

                dgvUsuarios.Columns["idusuarios"].Visible = false;
                dgvUsuarios.Columns["nombre"].HeaderText = "Nombre";
                dgvUsuarios.Columns["email"].HeaderText = "Email";
                dgvUsuarios.Columns["nro_documento"].HeaderText = "DNI / CUIT";
                dgvUsuarios.Columns["rol"].HeaderText = "Rol";
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.CurrentRow == null || txtClave.Text.Trim() == "")
            {
                MessageBox.Show("Seleccione un usuario y escriba la nueva clave.");
                return;
            }

            int idusuario = Convert.ToInt32(dgvUsuarios.CurrentRow.Cells["idusuarios"].Value);
            string clave = txtClave.Text.Trim();
            string rol = cmbRol.SelectedItem.ToString();

            string query = @"UPDATE usuarios SET clave = @clave, rol = @rol WHERE idusuarios = @id";

            using (MySqlConnection conn = Conexion.ObtenerConexion())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@clave", clave);
                cmd.Parameters.AddWithValue("@rol", rol);
                cmd.Parameters.AddWithValue("@id", idusuario);
                cmd.ExecuteNonQuery();
            }

            txtClave.Clear();
            CargarEmpleadosDisponibles();
            CargarUsuarios();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un usuario para eliminar.");
                return;
            }

            int idusuario = Convert.ToInt32(dgvUsuarios.CurrentRow.Cells["idusuarios"].Value);
            DialogResult r = MessageBox.Show("¿Eliminar este usuario?", "Confirmar", MessageBoxButtons.YesNo);
            if (r != DialogResult.Yes) return;

            string query = "DELETE FROM usuarios WHERE idusuarios = @id";

            using (MySqlConnection conn = Conexion.ObtenerConexion())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@id", idusuario);
                cmd.ExecuteNonQuery();
            }

            txtClave.Clear();
            CargarEmpleadosDisponibles();
            CargarUsuarios();
        }


        private void dgvUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string rol = dgvUsuarios.CurrentRow.Cells["rol"].Value.ToString();
                cmbRol.SelectedItem = rol;
                txtClave.Clear(); // por seguridad no se muestra la clave existente
            }
        }

        private void btnVolver_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
