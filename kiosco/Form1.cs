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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string identificador = txtIdentificador.Text.Trim();
            string clave = txtClave.Text.Trim();

            if (identificador == "" || clave == "")
            {
                MessageBox.Show("Por favor, completá todos los campos.");
                return;
            }

            try
            {
                MySqlConnection conn = Conexion.ObtenerConexion();

                // Detectamos si es email (contiene @) o DNI (sólo números)
                bool esEmail = identificador.Contains("@");

                string query = esEmail ?
                    @"SELECT u.idusuarios, p.nombre, u.rol
              FROM usuarios u
              INNER JOIN persona p ON u.idpersona = p.idpersona
              WHERE p.email = @Identificador AND u.clave = @Clave
              LIMIT 1;" :
                    @"SELECT u.idusuarios, p.nombre, u.rol
              FROM usuarios u
              INNER JOIN persona p ON u.idpersona = p.idpersona
              WHERE p.nro_documento = @Identificador AND u.clave = @Clave
              LIMIT 1;";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Identificador", identificador);
                    cmd.Parameters.AddWithValue("@Clave", clave);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
{
    if (reader.Read())
    {
        // 🌟 ¡SOLUCIÓN! ASIGNAR DATOS DEL USUARIO A LA SESIÓN 🌟
        
        int idUsuario = reader.GetInt32("idusuarios"); // Obtener el ID del usuario
        string nombre = reader.GetString("nombre");
        string rol = reader.GetString("rol");

        Sesion.IdUsuario = idUsuario; // <--- Línea clave 1: Asigna el ID.
        Sesion.NombreUsuario = nombre;
        Sesion.Rol = rol;            // <--- Línea clave 2: Asigna el Rol.

        // Ahora el resto de tu lógica:
        // Redirige según el rol
        if (rol == "admin")
        {
            FormAdmin admin = new FormAdmin(nombre, this);
            admin.Show();
            this.Hide();
        }
        else if (rol == "cajero")
        {
            FormCajero cajero = new FormCajero(nombre, this);
            cajero.Show();
            this.Hide();
        }
    }
                        else
                        {
                            MessageBox.Show("❌ Datos incorrectos. Reintente.");
                        }
                    }
                }

                Conexion.CerrarConexion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error de conexión: " + ex.Message);
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void txtIdentificador_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
