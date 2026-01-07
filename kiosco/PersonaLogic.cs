using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kiosco
{
    public class PersonaLogic
    {
        public bool ValidarDatos(string nombre, string nroDoc)
        {
            return !string.IsNullOrWhiteSpace(nombre) && !string.IsNullOrWhiteSpace(nroDoc);
        }

        public string GenerarQueryInsertar()
        {
            return @"INSERT INTO persona 
                     (nombre, email, tipo_documento, nro_documento, telefono, direccion, 
                      empleado, cliente, proveedor)
                     VALUES 
                     (@nombre, @email, @tipoDoc, @nroDoc, @tel, @dir, @empleado, @cliente, @proveedor)";
        }

        public string GenerarQueryActualizar()
        {
            return @"UPDATE persona SET 
                     nombre = @nombre, email = @email, tipo_documento = @tipoDoc, 
                     nro_documento = @nroDoc, telefono = @tel, direccion = @dir, 
                     empleado = @empleado, cliente = @cliente, proveedor = @proveedor
                     WHERE idpersona = @id";
        }

        public string GenerarQueryEliminar()
        {
            return "DELETE FROM persona WHERE idpersona = @id";
        }

        public string GenerarQuerySeleccionar()
        {
            return @"SELECT idpersona, nombre, email, tipo_documento, nro_documento,
                     telefono, direccion, empleado, cliente, proveedor
                     FROM persona ORDER BY idpersona DESC";
        }

        public bool TieneRolesMarcados(bool empleado, bool cliente, bool proveedor)
        {
            return empleado || cliente || proveedor;
        }

        public bool EsEmailValido(string email)
        {
            return string.IsNullOrEmpty(email) || email.Contains("@");
        }

        public string NormalizarTexto(string texto)
        {
            return texto?.Trim().ToUpper();
        }

        public int ConvertirBoolABit(bool valor)
        {
            return valor ? 1 : 0;
        }

        public bool ConvertirBitABool(int valor)
        {
            return valor == 1;
        }
    }
}
