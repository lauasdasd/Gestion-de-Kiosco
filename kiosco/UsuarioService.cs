using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace kiosco
{
    public class UsuarioService
    {
        public bool ValidarDatos(string clave, object empleadoSeleccionado, string rol)
        {
            return !(string.IsNullOrWhiteSpace(clave) || empleadoSeleccionado == null || string.IsNullOrEmpty(rol));
        }

        public int AgregarUsuario(string clave, int idpersona, string rol)
        {
            string query = @"INSERT INTO usuarios (clave, idpersona, rol) VALUES (@clave, @idpersona, @rol)";
            using (MySqlConnection conn = Conexion.ObtenerConexion())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@clave", clave);
                cmd.Parameters.AddWithValue("@idpersona", idpersona);
                cmd.Parameters.AddWithValue("@rol", rol);
                return cmd.ExecuteNonQuery(); // devuelve cuántas filas fueron afectadas
            }
        }

        public int EditarUsuario(int idusuario, string clave, string rol)
        {
            string query = @"UPDATE usuarios SET clave = @clave, rol = @rol WHERE idusuarios = @id";
            using (MySqlConnection conn = Conexion.ObtenerConexion())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@clave", clave);
                cmd.Parameters.AddWithValue("@rol", rol);
                cmd.Parameters.AddWithValue("@id", idusuario);
                return cmd.ExecuteNonQuery();
            }
        }

        public int EliminarUsuario(int idusuario)
        {
            string query = @"DELETE FROM usuarios WHERE idusuarios = @id";
            using (MySqlConnection conn = Conexion.ObtenerConexion())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@id", idusuario);
                return cmd.ExecuteNonQuery();
            }
        }

        public DataTable ObtenerUsuarios()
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
                return dt;
            }
        }
    }
}
