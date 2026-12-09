using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad002
{
    class Program
    {
        static void Main(string[] args)
        {
            // Declaración de variables
            string nombre;
            double costo;
            double precioVenta;
            double rentabilidad;
            string clasificacion;

            Console.WriteLine("=== ACTIVIDAD 2: CLASIFICACIÓN DE PRODUCTOS ===");

            // Entrada y validación del nombre
            Console.Write("Ingrese el nombre del producto: ");
            nombre = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(nombre))
            {
                Console.Write("Error: el nombre no puede estar vacío. Ingrese nuevamente: ");
                nombre = Console.ReadLine();
            }

            // Entrada y validación del costo (> 0)
            Console.Write("Ingrese el costo del producto (Bs): ");
            costo = Convert.ToDouble(Console.ReadLine());
            while (costo <= 0)
            {
                Console.Write("Error: el costo debe ser mayor a cero. Ingrese nuevamente: ");
                costo = Convert.ToDouble(Console.ReadLine());
            }

            // Entrada y validación del precio de venta (>= 0)
            Console.Write("Ingrese el precio de venta (Bs): ");
            precioVenta = Convert.ToDouble(Console.ReadLine());
            while (precioVenta < 0)
            {
                Console.Write("Error: el precio de venta no puede ser negativo. Ingrese nuevamente: ");
                precioVenta = Convert.ToDouble(Console.ReadLine());
            }

            // Cálculo de la rentabilidad sobre el costo
            rentabilidad = ((precioVenta - costo) / costo) * 100;

            // Clasificación mediante estructura de decisión
            if (rentabilidad < 0)
            {
                clasificacion = "Pérdida";
            }
            else if (rentabilidad < 15)
            {
                clasificacion = "Baja";
            }
            else if (rentabilidad < 30)
            {
                clasificacion = "Media";
            }
            else
            {
                clasificacion = "Alta";
            }

            // Salida de resultados
            Console.WriteLine("\n--- RESULTADOS ---");
            Console.WriteLine("Producto: " + nombre);
            Console.WriteLine("Rentabilidad: " + rentabilidad.ToString("F2") + "%");
            Console.WriteLine("Clasificación: Rentabilidad " + clasificacion);

            Console.ReadKey();

        }
    }
}
