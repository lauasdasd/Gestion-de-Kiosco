using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace kiosco
{
    public class Conexion
    {
        private static string cadenaConexion = "Server=localhost;Database=kiosco;Uid=root;Pwd=1234;";
        private static MySqlConnection conexion = new MySqlConnection(cadenaConexion);

        public static MySqlConnection ObtenerConexion()
        {
            var conexion= new MySqlConnection(cadenaConexion);
            conexion.Open();
            return conexion;
        }

        public static void CerrarConexion()
        {
            if (conexion.State == System.Data.ConnectionState.Open)
                conexion.Close();
        }
    }
}
