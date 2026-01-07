using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace kiosco
{
    public partial class FormAbrirCaja : Form
    {
        public FormAbrirCaja()
        {
            InitializeComponent();

            // Asociar eventos al textbox
            txtMontoApertura.KeyPress += TxtMontoApertura_KeyPress;
            txtMontoApertura.TextChanged += TxtMontoApertura_TextChanged;
        }

        // 🔒 Permite solo números (bloquea letras, signos, puntos, etc.)
        private void TxtMontoApertura_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // bloquea el carácter
                System.Media.SystemSounds.Beep.Play();
            }
        }

        // 💅 Formatea automáticamente con separadores de miles
        private void TxtMontoApertura_TextChanged(object sender, EventArgs e)
        {
            if (txtMontoApertura.Text == "") return;

            // Quitar todo lo que no sea número
            string textoLimpio = Regex.Replace(txtMontoApertura.Text, @"[^0-9]", "");

            // Evita errores si queda vacío
            if (textoLimpio == "")
            {
                txtMontoApertura.Text = "";
                return;
            }

            // Parsear a número y volver a formatear
            if (decimal.TryParse(textoLimpio, out decimal valor))
            {
                int cursor = txtMontoApertura.SelectionStart;
                txtMontoApertura.TextChanged -= TxtMontoApertura_TextChanged; // prevenir bucle
                txtMontoApertura.Text = string.Format(CultureInfo.GetCultureInfo("es-AR"), "{0:N0}", valor);
                txtMontoApertura.SelectionStart = Math.Min(cursor + 1, txtMontoApertura.Text.Length);
                txtMontoApertura.TextChanged += TxtMontoApertura_TextChanged;
            }
        }

        private void btnAbrirCaja_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMontoApertura.Text))
                {
                    MessageBox.Show("Debe ingresar un monto de apertura.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Quitar puntos o separadores antes de parsear
                string textoLimpio = txtMontoApertura.Text.Replace(".", "").Replace(",", "");
                if (!int.TryParse(textoLimpio, out int monto) || monto < 0)
                {
                    MessageBox.Show("Ingrese un monto válido (solo números enteros positivos).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var conexion = Conexion.ObtenerConexion())
                {
                    string query = @"INSERT INTO caja (idusuario, fecha_apertura, monto_apertura, estado)
                                     VALUES (@idusuario, NOW(), @monto, 'Abierta')";
                    MySqlCommand cmd = new MySqlCommand(query, conexion);
                    cmd.Parameters.AddWithValue("@idusuario", Sesion.IdUsuario);
                    cmd.Parameters.AddWithValue("@monto", monto);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Caja abierta correctamente ✅", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir caja: " + ex.Message);
            }
        }
    }
}