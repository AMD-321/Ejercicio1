using System.Collections.Generic;
using System.Linq;

namespace Solucion.datos
{
    public class ProductoDatos
    {

        private List<(string Codigo, string Nombre, decimal Precio)> _tablaProductos = new List<(string, string, decimal)>
        {
            ("PROD-101", "Teclado Mecánico", 45000.50m),
            ("PROD-102", "Mouse Gamer", 25000.00m),
            ("PROD-103", "Monitor 24 Pulgadas", 180000.00m)
        };

        public (string Codigo, string Nombre, decimal Precio)? BuscarPorCodigo(string codigo)
        {
            var resultado = _tablaProductos.FirstOrDefault(p => p.Codigo == codigo);
            if (resultado.Codigo == null) return null;
            return resultado;
        }
    }
}