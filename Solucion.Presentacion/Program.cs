using System;
using Solucion.negocio; 

namespace Solucion.Presentacion
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.Write("Ingrese el Código del Producto: ");
            string codigo = Console.ReadLine();

            ProductoNegocio negocio = new ProductoNegocio();
            Producto producto = negocio.ObtenerProducto(codigo);

            if (producto != null)
            {
                Console.WriteLine($"Producto: {producto.Nombre}");
                Console.WriteLine($"Precio: ${producto.Precio}");
            }
            else
            {
                Console.WriteLine("El código ingresado es inválido o el producto no existe.");
            }
            Console.ReadKey();
        }
    }
}