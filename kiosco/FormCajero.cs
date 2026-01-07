using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace kiosco
{
    public partial class FormCajero : Form
    {
        private bool menuAbierto = false;
        private Form formPadre;
        private string nombreUsuario;
        private Form1 loginForm;

        // ✅ Constructor con nombre y formulario padre (compatible con Form1)
        public FormCajero(string nombre, Form padre)
        {
            InitializeComponent();
            this.FormClosed += FormCajero_FormClosed;
            this.FormClosing += FormCajero_FormClosing;
            formPadre = padre;
            nombreUsuario = nombre;
        }

        private void FormCajero_Load(object sender, EventArgs e)
        {
            // Muestra el nombre del usuario logueado
            lblBienvenida.Text = $"Bienvenido {nombreUsuario}";
            lblBienvenida.Visible = true;
            using (var conexion = Conexion.ObtenerConexion())
            {
                string query = "SELECT COUNT(*) FROM caja WHERE idusuario=@idusuario AND estado='Abierta'";
                MySqlCommand cmd = new MySqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@idusuario", Sesion.IdUsuario);
                int abierta = Convert.ToInt32(cmd.ExecuteScalar());

                if (abierta == 0)
                {
                    // No hay caja abierta → abrir formulario modal
                    FormAbrirCaja abrir = new FormAbrirCaja();
                    abrir.ShowDialog();

                    // Si el usuario canceló, cerramos el programa
                    if (abrir.DialogResult != DialogResult.OK)
                    {
                        MessageBox.Show("Debe abrir la caja para continuar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        Application.Exit();
                        return;
                    }
                }
            }
        }
        private void FormCajero_FormClosing(object sender, FormClosingEventArgs e)
        {
            using (var conexion = Conexion.ObtenerConexion())
            {
                string query = "SELECT COUNT(*) FROM caja WHERE idusuario=@idusuario AND estado='Abierta'";
                MySqlCommand cmd = new MySqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@idusuario", Sesion.IdUsuario);
                int abierta = Convert.ToInt32(cmd.ExecuteScalar());

                if (abierta > 0)
                {
                    MessageBox.Show("No puede salir sin realizar el cierre de caja.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.Cancel = true;
                }
            }
        }
        // Cuando el formulario se cierra, vuelve al login
        private void FormCajero_FormClosed(object sender, FormClosedEventArgs e)
        {
            formPadre.Show();
        }

        // Botón para cerrar sesión
        private void btnCerrarSesion_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        // Método para abrir subformularios dentro del panel principal
        private void AbrirFormulario(Form formHijo)
        {
            panelContenido.Controls.Clear();
            formHijo.TopLevel = false;
            formHijo.Dock = DockStyle.Fill;
            panelContenido.Controls.Add(formHijo);
            formHijo.Show();

            pictureBox1.BringToFront();
            panelMenu.BringToFront();
        }

        private void btnVentas_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FormVentas());
        }

        private void btnRetiroEfec_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FormRetiros());
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            panelMenu.BringToFront();
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            int paso = 20;

            if (!menuAbierto) // abrir
            {
                panelMenu.Left += paso;
                if (panelMenu.Left >= 0)
                {
                    panelMenu.Left = 0;
                    timer1.Stop();
                    menuAbierto = true;
                }
            }
            else // cerrar
            {
                panelMenu.Left -= paso;
                if (panelMenu.Left <= -panelMenu.Width)
                {
                    panelMenu.Left = -panelMenu.Width;
                    timer1.Stop();
                    menuAbierto = false;
                }
            }
        }

        private void btnCuentaCorr_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FormCuentaCorriente());
        }

        private void btnCierreCaja_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FormCierreCaja());
        }
    }
}
