using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad008
{
    class Program
    {
        static double CalcularPrecioConDescuento(double precio, double porcentaje)
        {
            return precio * (1 - porcentaje / 100.0);
        }

        static double CalcularGananciaUnitaria(double precioFinal, double costo)
        {
            return precioFinal - costo;
        }

        static double CalcularDescuentoMaximo(double precio, double costo)
        {
            return ((precio - costo) / precio) * 100.0;
        }

        static void Main(string[] args)
        {
            string[] productos = { "Poleras", "Pantalones", "Medias", "Chamarras", "Gorras" };
            double[] costos = { 25, 60, 5, 100, 15 };
            double[] precios = { 40, 90, 10, 150, 25 };
            double[] descuentos = { 5, 10, 20, 30, 40 };

            int numProductos = productos.Length;
            int numDescuentos = descuentos.Length;
            double[,] matrizGanancias = new double[numProductos, numDescuentos];

            Console.WriteLine("=== ACTIVIDAD 8: SIMULADOR DE DESCUENTOS ===");

            // 1. Mostrar descuento máximo sin pérdida y llenar la matriz
            Console.WriteLine("\n--- DESCUENTO MÁXIMO SIN PÉRDIDA ---");
            for (int i = 0; i < numProductos; i++)
            {
                double descMax = CalcularDescuentoMaximo(precios[i], costos[i]);
                Console.WriteLine(productos[i] + ": hasta " + descMax.ToString("F2") + "%");

                for (int j = 0; j < numDescuentos; j++)
                {
                    double precioDesc = CalcularPrecioConDescuento(precios[i], descuentos[j]);
                    matrizGanancias[i, j] = CalcularGananciaUnitaria(precioDesc, costos[i]);
                }
            }

            // 2. Mostrar la matriz de ganancias unitarias
            Console.WriteLine("\n--- MATRIZ DE GANANCIAS UNITARIAS (Bs) ---");
            Console.WriteLine("Producto\t5%\t10%\t20%\t30%\t40%");
            for (int i = 0; i < numProductos; i++)
            {
                Console.Write(productos[i].PadRight(12) + "\t");
                for (int j = 0; j < numDescuentos; j++)
                {
                    Console.Write(matrizGanancias[i, j].ToString("F2") + "\t");
                }
                Console.WriteLine();
            }

            // 3. Identificar productos con pérdida en cada escenario
            Console.WriteLine("\n--- PRODUCTOS QUE GENERAN PÉRDIDA POR ESCENARIO ---");
            for (int j = 0; j < numDescuentos; j++)
            {
                Console.Write("Descuento " + descuentos[j] + "%: ");
                int contPerdidas = 0;

                for (int i = 0; i < numProductos; i++)
                {
                    if (matrizGanancias[i, j] < 0)
                    {
                        double perdida = matrizGanancias[i, j] * -1;
                        Console.Write(productos[i] + " (pérdida Bs " + perdida.ToString("F2") + ")  ");
                        contPerdidas++;
                    }
                }

                if (contPerdidas == 0)
                {
                    Console.Write("Ninguno genera pérdida.");
                }
                Console.WriteLine();
            }

            Console.ReadKey();
        }
    }
}
