using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad007
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] productos = { "Poleras", "Pantalones", "Medias", "Gorras" };
            string[] dias = { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes" };

            // Matriz de 4 filas (productos) x 5 columnas (días)
            int[,] ventas = {
                { 5, 3, 8, 4, 6 },
                { 2, 4, 1, 3, 5 },
                { 10, 8, 12, 9, 15 },
                { 3, 2, 5, 4, 6 }
            };

            int filas = ventas.GetLength(0);
            int columnas = ventas.GetLength(1);

            int[] totalesProducto = new int[filas];
            int[] totalesDia = new int[columnas];
            int totalGeneral = 0;

            Console.WriteLine("=== ACTIVIDAD 7: MATRIZ DE VENTAS ===");

            // 1. Totales por producto (recorrido por filas) y total general
            for (int i = 0; i < filas; i++)
            {
                int sumaFila = 0;
                for (int j = 0; j < columnas; j++)
                {
                    sumaFila = sumaFila + ventas[i, j];
                }
                totalesProducto[i] = sumaFila;
                totalGeneral = totalGeneral + sumaFila;
            }

            // 2. Totales por día (recorrido por columnas)
            for (int j = 0; j < columnas; j++)
            {
                int sumaColumna = 0;
                for (int i = 0; i < filas; i++)
                {
                    sumaColumna = sumaColumna + ventas[i, j];
                }
                totalesDia[j] = sumaColumna;
            }

            // 3. Producto más vendido
            int indiceProdMayor = 0;
            for (int i = 1; i < filas; i++)
            {
                if (totalesProducto[i] > totalesProducto[indiceProdMayor])
                {
                    indiceProdMayor = i;
                }
            }

            // 4. Día de mayor venta
            int indiceDiaMayor = 0;
            for (int j = 1; j < columnas; j++)
            {
                if (totalesDia[j] > totalesDia[indiceDiaMayor])
                {
                    indiceDiaMayor = j;
                }
            }

            // Mostrar resultados
            Console.WriteLine("\n--- TOTALES POR PRODUCTO ---");
            for (int i = 0; i < filas; i++)
            {
                Console.WriteLine(productos[i] + ": " + totalesProducto[i] + " unidades");
            }

            Console.WriteLine("\n--- TOTALES POR DÍA ---");
            for (int j = 0; j < columnas; j++)
            {
                Console.WriteLine(dias[j] + ": " + totalesDia[j] + " unidades");
            }

            Console.WriteLine("\n--- RESUMEN GENERAL ---");
            Console.WriteLine("Producto más vendido: " + productos[indiceProdMayor] + " (" + totalesProducto[indiceProdMayor] + " unidades)");
            Console.WriteLine("Día de mayor venta: " + dias[indiceDiaMayor] + " (" + totalesDia[indiceDiaMayor] + " unidades)");
            Console.WriteLine("Total general vendido: " + totalGeneral + " unidades");

            Console.ReadKey();
        }
    }
}
