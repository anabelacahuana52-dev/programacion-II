using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad005
{
    class Program
    {
        // Función de búsqueda secuencial: devuelve la posición o -1 si no existe
        static int BuscarProducto(string[] codigos, string codigoBuscado)
        {
            for (int i = 0; i < codigos.Length; i++)
            {
                if (codigos[i] == codigoBuscado)
                {
                    return i;
                }
            }
            return -1;
        }

        static void Main(string[] args)
        {
            // Cuatro arreglos paralelos con los datos de la tabla
            string[] codigos = { "P001", "P002", "P003", "P004", "P005" };
            string[] productos = { "Poleras", "Pantalones", "Medias", "Chamarras", "Gorras" };
            double[] precios = { 40, 90, 10, 150, 25 };
            int[] stocks = { 20, 10, 30, 5, 15 };

            Console.WriteLine("=== ACTIVIDAD 5: BÚSQUEDA DE PRODUCTOS ===");
            Console.Write("Ingrese el código del producto a buscar (ej. P003): ");
            string codigoBuscado = Console.ReadLine().Trim().ToUpper();

            // Llamada a la función de búsqueda secuencial
            int posicion = BuscarProducto(codigos, codigoBuscado);

            if (posicion != -1)
            {
                double valorPotencial = precios[posicion] * stocks[posicion];

                Console.WriteLine("\n--- PRODUCTO ENCONTRADO (Posición " + posicion + ") ---");
                Console.WriteLine("Código: " + codigos[posicion]);
                Console.WriteLine("Producto: " + productos[posicion]);
                Console.WriteLine("Precio: Bs " + precios[posicion].ToString("F2"));
                Console.WriteLine("Stock: " + stocks[posicion] + " unidades");
                Console.WriteLine("Valor potencial de venta: Bs " + valorPotencial.ToString("F2"));
            }
            else
            {
                Console.WriteLine("\nProducto no encontrado (código inexistente).");
            }

            Console.ReadKey();
        }
    }
}