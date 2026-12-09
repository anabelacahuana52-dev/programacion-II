using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad0010
{
    class Program
    {
        static void Main(string[] args)
        {
            double costoPolera = 25;
            double precioPolera = 40;
            double costoMedia = 5;
            double precioMedia = 10;

            Console.WriteLine("=== ACTIVIDAD 10: OPTIMIZACIÓN DE PRESUPUESTO ===");
            Console.Write("Ingrese el presupuesto disponible (Bs): ");
            double presupuesto = Convert.ToDouble(Console.ReadLine());

            while (presupuesto <= 0)
            {
                Console.Write("Error: el presupuesto debe ser mayor a cero. Ingrese nuevamente: ");
                presupuesto = Convert.ToDouble(Console.ReadLine());
            }

            // Mínimo obligatorio: 2 poleras y 5 pares de medias (50 + 25 = 75)
            double costoMinimo = (2 * costoPolera) + (5 * costoMedia);

            if (presupuesto < costoMinimo)
            {
                Console.WriteLine("\nPresupuesto insuficiente.");
                Console.WriteLine("Para cumplir el mínimo (2 poleras y 5 pares de medias) necesita al menos Bs " + costoMinimo.ToString("F2"));
            }
            else
            {
                int maxPoleras = (int)(presupuesto / costoPolera);
                int maxMedias = (int)(presupuesto / costoMedia);

                int mejorPoleras = 0;
                int mejorMedias = 0;
                double mejorInversion = 0;
                double mejorGanancia = -1;

                // Búsqueda exhaustiva con ciclos anidados
                for (int p = 2; p <= maxPoleras; p++)
                {
                    for (int m = 5; m <= maxMedias; m++)
                    {
                        double inversion = (p * costoPolera) + (m * costoMedia);

                        if (inversion <= presupuesto)
                        {
                            double ganancia = (p * (precioPolera - costoPolera)) + (m * (precioMedia - costoMedia));

                            if (ganancia > mejorGanancia)
                            {
                                mejorGanancia = ganancia;
                                mejorPoleras = p;
                                mejorMedias = m;
                                mejorInversion = inversion;
                            }
                        }
                    }
                }

                double saldo = presupuesto - mejorInversion;

                Console.WriteLine("\n--- COMBINACIÓN ÓPTIMA ---");
                Console.WriteLine("Poleras a comprar: " + mejorPoleras + " unidades");
                Console.WriteLine("Medias a comprar: " + mejorMedias + " pares");
                Console.WriteLine("Inversión total: Bs " + mejorInversion.ToString("F2"));
                Console.WriteLine("Saldo restante: Bs " + saldo.ToString("F2"));
                Console.WriteLine("Ganancia potencial máxima: Bs " + mejorGanancia.ToString("F2"));
            }

            Console.ReadKey();
        }
    }
}