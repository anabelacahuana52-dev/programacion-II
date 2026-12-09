using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad003
{
    class Program
    {
        static void Main(string[] args)
        {
            // Declaración e inicialización de variables
            double venta;
            int cantidad = 0;
            double total = 0;
            double promedio = 0;
            double mayor = 0;
            double menor = 0;

            Console.WriteLine("=== ACTIVIDAD 3: REGISTRO DIARIO DE VENTAS ===");
            Console.WriteLine("Ingrese los importes de las ventas (0 para terminar).");

            // Primera lectura antes del ciclo
            Console.Write("Ingrese importe de venta (Bs): ");
            venta = Convert.ToDouble(Console.ReadLine());

            while (venta != 0)
            {
                if (venta < 0)
                {
                    Console.WriteLine("Error: no se permiten importes negativos.");
                }
                else
                {
                    cantidad = cantidad + 1;
                    total = total + venta;

                    // La primera venta válida se toma como mayor y menor inicial
                    if (cantidad == 1)
                    {
                        mayor = venta;
                        menor = venta;
                    }
                    else
                    {
                        if (venta > mayor)
                        {
                            mayor = venta;
                        }
                        if (venta < menor)
                        {
                            menor = venta;
                        }
                    }
                }

                // Siguiente lectura
                Console.Write("Ingrese importe de venta (Bs): ");
                venta = Convert.ToDouble(Console.ReadLine());
            }

            // Salida de resultados
            Console.WriteLine("\n--- RESUMEN DEL DÍA ---");
            if (cantidad == 0)
            {
                Console.WriteLine("No se registraron ventas en el día.");
            }
            else
            {
                promedio = total / cantidad;
                Console.WriteLine("Cantidad de ventas: " + cantidad);
                Console.WriteLine("Total vendido: Bs " + total.ToString("F2"));
                Console.WriteLine("Promedio de venta: Bs " + promedio.ToString("F2"));
                Console.WriteLine("Mayor venta: Bs " + mayor.ToString("F2"));
                Console.WriteLine("Menor venta: Bs " + menor.ToString("F2"));
            }

            Console.ReadKey();
        }
    }
}

