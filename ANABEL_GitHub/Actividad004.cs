using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad004
{
    class Program
    {
        static void Main(string[] args)
        {
            // Arreglos paralelos con los días y las ventas de la semana
            string[] dias = { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado", "Domingo" };
            double[] ventas = { 150, 200, 180, 250, 320, 450, 300 };

            double total = 0;
            double promedio = 0;
            int indiceMayor = 0;
            int indiceMenor = 0;
            int superiores = 0;

            Console.WriteLine("=== ACTIVIDAD 4: ANÁLISIS DE VENTAS SEMANALES ===");

            // Primer recorrido: calcular total y buscar índices de mayor y menor venta
            for (int i = 0; i < ventas.Length; i++)
            {
                total = total + ventas[i];

                if (ventas[i] > ventas[indiceMayor])
                {
                    indiceMayor = i;
                }

                if (ventas[i] < ventas[indiceMenor])
                {
                    indiceMenor = i;
                }
            }

            promedio = total / ventas.Length;

            // Mostrar resultados generales
            Console.WriteLine("Total vendido en la semana: Bs " + total.ToString("F2"));
            Console.WriteLine("Promedio diario: Bs " + promedio.ToString("F2"));
            Console.WriteLine("Día de mayor venta: " + dias[indiceMayor] + " (Bs " + ventas[indiceMayor].ToString("F2") + ")");
            Console.WriteLine("Día de menor venta: " + dias[indiceMenor] + " (Bs " + ventas[indiceMenor].ToString("F2") + ")");

            // Segundo recorrido: días que superan el promedio
            Console.WriteLine("\nDías con ventas superiores al promedio:");
            for (int i = 0; i < ventas.Length; i++)
            {
                if (ventas[i] > promedio)
                {
                    Console.WriteLine("- " + dias[i] + ": Bs " + ventas[i].ToString("F2"));
                    superiores = superiores + 1;
                }
            }

            if (superiores == 0)
            {
                Console.WriteLine("Ningún día superó el promedio.");
            }

            Console.ReadKey();
        }
    }
}
