using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kiosco
{
    public partial class FormAdmin : Form
    {
        private bool menuAbierto = false;
        private string nombreUsuario;
        private Form1 loginForm;

        public FormAdmin(string nombre, Form1 login)
        {
            InitializeComponent();
            this.FormClosed += FormAdmin_FormClosed;
            nombreUsuario = nombre;
            loginForm = login;
        }

        private void FormAdmin_Load(object sender, EventArgs e)
        {
            lblBienvenida.Text = $"Bienvenido {nombreUsuario}";

        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormAdmin_FormClosed(object sender, FormClosedEventArgs e)
        {
            loginForm.Show(); // volvemos a mostrar el Form1 oculto
        }

        private void btnCategorias_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FormCategorias());
        }

        // Método para cargar formularios en el panel central
        private void AbrirFormulario(Form formHijo)
        {
            panelContenido.Controls.Clear();
            formHijo.TopLevel = false;
            formHijo.Dock = DockStyle.Fill;
            panelContenido.Controls.Add(formHijo);
            formHijo.Show();
        }

        private void btnPersonas_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FormPersonas());
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FormUsuarios());
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FormProductos());
        }

        private void btnCompras_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FormCompras());
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FormReporteCompras());
        }
        private void reportesVentas_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FormReporteVentas());
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Aseguramos que el panel del menú esté en la capa superior
            panelMenu.BringToFront();
            // Inicia el Timer para que el menú se deslice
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

        private void btnGestionarPrecios_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new formGestionPrecio());
        }
    }
}
