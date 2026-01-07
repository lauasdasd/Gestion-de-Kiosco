using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using kiosco;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Data;
using MySql.Data.MySqlClient;

namespace Kiosco_Pruebas
{
    [TestClass]
    public class UsuarioServiceTests
    {
        private UsuarioService service;

        [TestInitialize]
        public void Setup()
        {
            service = new UsuarioService();
        }

        // 🔹 Validaciones básicas (sin tocar DB)
        [TestMethod]
        public void ValidarDatos_DeberiaDevolverFalse_SiFaltanCampos()
        {
            bool resultado = service.ValidarDatos("", null, "");
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void ValidarDatos_DeberiaDevolverTrue_SiTodoCorrecto()
        {
            bool resultado = service.ValidarDatos("1234", new object(), "admin");
            Assert.IsTrue(resultado);
        }

        [TestMethod]
        public void ValidarDatos_SinRol_DeberiaFallar()
        {
            bool resultado = service.ValidarDatos("1234", new object(), "");
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void ValidarDatos_SinClave_DeberiaFallar()
        {
            bool resultado = service.ValidarDatos("", new object(), "admin");
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void ValidarDatos_SinEmpleado_DeberiaFallar()
        {
            bool resultado = service.ValidarDatos("1234", null, "admin");
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void ValidarDatos_TodoOk_DeberiaPasar()
        {
            bool resultado = service.ValidarDatos("claveOK", new object(), "cajero");
            Assert.IsTrue(resultado);
        }

        // 🔹 Pruebas con base de datos (CRUD)

        [TestMethod]
        public void AgregarUsuario_DeberiaRetornar1FilaAfectada()
        {
            int idpersona;

            // Crear persona válida
            using (var conn = Conexion.ObtenerConexion())
            {
                string sqlPersona = @"INSERT INTO persona (nombre, email, tipo_documento, nro_documento, telefono, direccion, empleado, cliente, proveedor)
                                       VALUES ('Test Persona', 'test@correo.com', 'DNI', '99999999', '123456789', 'Calle Falsa 123', 1, 0, 0)";
                using (var cmd = new MySqlCommand(sqlPersona, conn))
                {
                    cmd.ExecuteNonQuery();
                    idpersona = (int)cmd.LastInsertedId;
                }
            }

            // Insertar usuario asociado
            int filas = service.AgregarUsuario("clave123", idpersona, "admin");
            Assert.AreEqual(1, filas);

            // Limpiar
            using (var conn = Conexion.ObtenerConexion())
            {
                new MySqlCommand($"DELETE FROM usuarios WHERE idpersona = {idpersona}", conn).ExecuteNonQuery();
                new MySqlCommand($"DELETE FROM persona WHERE idpersona = {idpersona}", conn).ExecuteNonQuery();
            }
        }

        [TestMethod]
        public void EditarUsuario_DeberiaRetornar1FilaAfectada()
        {
            int idpersona, idusuario;

            using (var conn = Conexion.ObtenerConexion())
            {
                // Crear persona
                string sqlPersona = @"INSERT INTO persona (nombre, email, tipo_documento, nro_documento, telefono, direccion, empleado, cliente, proveedor)
                                       VALUES ('Edit Persona', 'edit@test.com', 'DNI', '11111111', '123456789', 'Calle 456', 1, 0, 0)";
                var cmdP = new MySqlCommand(sqlPersona, conn);
                cmdP.ExecuteNonQuery();
                idpersona = (int)cmdP.LastInsertedId;

                // Crear usuario
                var cmdU = new MySqlCommand($"INSERT INTO usuarios (clave, idpersona, rol) VALUES ('oldpass', {idpersona}, 'admin')", conn);
                cmdU.ExecuteNonQuery();
                idusuario = (int)cmdU.LastInsertedId;
            }

            // Editar
            int filas = service.EditarUsuario(idusuario, "nuevaClave", "cajero");
            Assert.AreEqual(1, filas);

            // Limpiar
            using (var conn = Conexion.ObtenerConexion())
            {
                new MySqlCommand($"DELETE FROM usuarios WHERE idusuarios = {idusuario}", conn).ExecuteNonQuery();
                new MySqlCommand($"DELETE FROM persona WHERE idpersona = {idpersona}", conn).ExecuteNonQuery();
            }
        }

        [TestMethod]
        public void EliminarUsuario_DeberiaRetornar1FilaAfectada()
        {
            int idpersona, idusuario;

            using (var conn = Conexion.ObtenerConexion())
            {
                // Crear persona
                string sqlPersona = @"INSERT INTO persona (nombre, email, tipo_documento, nro_documento, telefono, direccion, empleado, cliente, proveedor)
                                       VALUES ('Del Persona', 'del@test.com', 'DNI', '22222222', '123456789', 'Calle 789', 1, 0, 0)";
                var cmdP = new MySqlCommand(sqlPersona, conn);
                cmdP.ExecuteNonQuery();
                idpersona = (int)cmdP.LastInsertedId;

                // Crear usuario
                var cmdU = new MySqlCommand($"INSERT INTO usuarios (clave, idpersona, rol) VALUES ('pass', {idpersona}, 'admin')", conn);
                cmdU.ExecuteNonQuery();
                idusuario = (int)cmdU.LastInsertedId;
            }

            // Eliminar
            int filas = service.EliminarUsuario(idusuario);
            Assert.AreEqual(1, filas);

            // Limpiar persona
            using (var conn = Conexion.ObtenerConexion())
            {
                new MySqlCommand($"DELETE FROM persona WHERE idpersona = {idpersona}", conn).ExecuteNonQuery();
            }
        }

        [TestMethod]
        public void ObtenerUsuarios_DeberiaRetornarTabla()
        {
            DataTable tabla = service.ObtenerUsuarios();
            Assert.IsNotNull(tabla);
            Assert.IsInstanceOfType(tabla, typeof(DataTable));
        }
    }
}
