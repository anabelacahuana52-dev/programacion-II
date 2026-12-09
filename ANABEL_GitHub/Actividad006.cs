using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad006
{
    class Program
    {
        static void Main(string[] args)
        {
            // Cuatro arreglos paralelos de la Actividad 5
            string[] codigos = { "P001", "P002", "P003", "P004", "P005" };
            string[] productos = { "Poleras", "Pantalones", "Medias", "Chamarras", "Gorras" };
            double[] precios = { 40, 90, 10, 150, 25 };
            int[] stocks = { 20, 10, 30, 5, 15 };

            int n = precios.Length;

            Console.WriteLine("=== ACTIVIDAD 6: ORDENAMIENTO DE PRODUCTOS ===");
            Console.WriteLine("\n--- LISTA ORIGINAL ---");
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine(codigos[i] + " | " + productos[i] + " | Bs " + precios[i] + " | Stock: " + stocks[i]);
            }

            // Método burbuja de menor a mayor precio (sin Array.Sort ni OrderBy)
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - 1 - i; j++)
                {
                    if (precios[j] > precios[j + 1])
                    {
                        // Intercambio de precios
                        double auxPrecio = precios[j];
                        precios[j] = precios[j + 1];
                        precios[j + 1] = auxPrecio;

                        // Intercambio de códigos para mantener correspondencia
                        string auxCodigo = codigos[j];
                        codigos[j] = codigos[j + 1];
                        codigos[j + 1] = auxCodigo;

                        // Intercambio de nombres de productos
                        string auxProducto = productos[j];
                        productos[j] = productos[j + 1];
                        productos[j + 1] = auxProducto;

                        // Intercambio de stocks
                        int auxStock = stocks[j];
                        stocks[j] = stocks[j + 1];
                        stocks[j + 1] = auxStock;
                    }
                }
            }

            Console.WriteLine("\n--- LISTA ORDENADA POR PRECIO (MENOR A MAYOR) ---");
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine(codigos[i] + " | " + productos[i] + " | Bs " + precios[i] + " | Stock: " + stocks[i]);
            }

            Console.ReadKey();
        }
    }
}
