using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kiosco
{
    public class CategoriaService
    {
        private readonly List<(int id, string nombre, decimal porcentaje)> categorias;

        public CategoriaService()
        {
            categorias = new List<(int, string, decimal)>();
        }

        public bool ValidarCampos(string nombre, string porcentaje)
        {
            if (string.IsNullOrWhiteSpace(nombre)) return false;
            return decimal.TryParse(porcentaje, out _);
        }

        public bool CategoriaExiste(string nombre)
        {
            return categorias.Any(c => c.nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
        }

        public string AgregarCategoria(string nombre, decimal porcentaje)
        {
            if (CategoriaExiste(nombre))
                return "Duplicado";

            int nuevoId = categorias.Count + 1;
            categorias.Add((nuevoId, nombre, porcentaje));
            return "Agregado";
        }

        public string EditarCategoria(int id, string nuevoNombre, decimal nuevoPorcentaje)
        {
            var index = categorias.FindIndex(c => c.id == id);
            if (index == -1) return "NoEncontrado";

            if (categorias.Any(c => c.nombre.Equals(nuevoNombre, StringComparison.OrdinalIgnoreCase) && c.id != id))
                return "Duplicado";

            categorias[index] = (id, nuevoNombre, nuevoPorcentaje);
            return "Editado";
        }

        public string EliminarCategoria(int id)
        {
            var categoria = categorias.FirstOrDefault(c => c.id == id);
            if (categoria.id == 0) return "NoEncontrado";
            categorias.Remove(categoria);
            return "Eliminado";
        }

        public (int id, string nombre, decimal porcentaje)? ObtenerCategoria(int id)
        {
            return categorias.FirstOrDefault(c => c.id == id);
        }

        public int ContarCategorias()
        {
            return categorias.Count;
        }

        public void LimpiarCategorias()
        {
            categorias.Clear();
        }

        public string FormatearPorcentaje(decimal porcentaje)
        {
            return $"{porcentaje:0.00}%";
        }
    }
}
