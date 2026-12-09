using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad001
{
    class Program
    {
        static void Main(string[] args)
        {
            // Variables
            string nombre;
            int cantidad;
            double costo;
            double precio;

            double inversion;
            double ingreso;
            double ganancia;
            double rentabilidad;

            // Solicitar datos
            Console.WriteLine("===== CALCULO DE GANANCIAS =====");

            Console.Write("Ingrese el nombre del producto: ");
            nombre = Console.ReadLine();

            Console.Write("Ingrese la cantidad adquirida: ");
            cantidad = Convert.ToInt32(Console.ReadLine());

            while (cantidad <= 0)
            {
                Console.Write("La cantidad debe ser mayor a cero. Ingrese nuevamente: ");
                cantidad = Convert.ToInt32(Console.ReadLine());
            }

            Console.Write("Ingrese el costo unitario: ");
            costo = Convert.ToDouble(Console.ReadLine());

            while (costo <= 0)
            {
                Console.Write("El costo debe ser mayor a cero. Ingrese nuevamente: ");
                costo = Convert.ToDouble(Console.ReadLine());
            }

            Console.Write("Ingrese el precio de venta: ");
            precio = Convert.ToDouble(Console.ReadLine());

            while (precio < 0)
            {
                Console.Write("El precio no puede ser negativo. Ingrese nuevamente: ");
                precio = Convert.ToDouble(Console.ReadLine());
            }

            // Realizar calculos
            inversion = cantidad * costo;
            ingreso = cantidad * precio;
            ganancia = ingreso - inversion;
            rentabilidad = (ganancia / inversion) * 100;

            // Mostrar resultados
            Console.WriteLine("\n===== RESULTADOS =====");

            Console.WriteLine("Producto: " + nombre);
            Console.WriteLine("Inversion: Bs " + inversion);
            Console.WriteLine("Ingreso potencial: Bs " + ingreso);
            Console.WriteLine("Ganancia bruta: Bs " + ganancia);
            Console.WriteLine("Rentabilidad: " + rentabilidad + "%");

            Console.ReadKey();
        }
    }
}
