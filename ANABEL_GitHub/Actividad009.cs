using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad009
{
    class Program
    {
        static int BuscarIndice(List<string> codigos, string codigoBuscado)
        {
            for (int i = 0; i < codigos.Count; i++)
            {
                if (codigos[i] == codigoBuscado)
                {
                    return i;
                }
            }
            return -1;
        }

        static void RegistrarProducto(List<string> codigos, List<string> nombres, List<int> stocks, List<double> costos, List<double> precios)
        {
            Console.Write("Código del producto: ");
            string codigo = Console.ReadLine().Trim().ToUpper();
            if (string.IsNullOrWhiteSpace(codigo))
            {
                Console.WriteLine("Error: el código no puede estar vacío.");
                return;
            }
            if (BuscarIndice(codigos, codigo) != -1)
            {
                Console.WriteLine("Error: ya existe un producto con ese código.");
                return;
            }

            Console.Write("Nombre del producto: ");
            string nombre = Console.ReadLine().Trim();
            while (string.IsNullOrWhiteSpace(nombre))
            {
                Console.Write("Error: el nombre no puede estar vacío. Ingrese nuevamente: ");
                nombre = Console.ReadLine().Trim();
            }

            Console.Write("Stock inicial: ");
            int stock = Convert.ToInt32(Console.ReadLine());
            while (stock < 0)
            {
                Console.Write("Error: el stock no puede ser negativo. Ingrese nuevamente: ");
                stock = Convert.ToInt32(Console.ReadLine());
            }

            Console.Write("Costo unitario (Bs): ");
            double costo = Convert.ToDouble(Console.ReadLine());
            while (costo < 0)
            {
                Console.Write("Error: el costo no puede ser negativo. Ingrese nuevamente: ");
                costo = Convert.ToDouble(Console.ReadLine());
            }

            Console.Write("Precio de venta (Bs): ");
            double precio = Convert.ToDouble(Console.ReadLine());
            while (precio < 0)
            {
                Console.Write("Error: el precio no puede ser negativo. Ingrese nuevamente: ");
                precio = Convert.ToDouble(Console.ReadLine());
            }

            codigos.Add(codigo);
            nombres.Add(nombre);
            stocks.Add(stock);
            costos.Add(costo);
            precios.Add(precio);

            Console.WriteLine("Producto registrado correctamente.");
        }

        static void ListarProductos(List<string> codigos, List<string> nombres, List<int> stocks, List<double> costos, List<double> precios)
        {
            if (codigos.Count == 0)
            {
                Console.WriteLine("El inventario está vacío.");
                return;
            }

            Console.WriteLine("\n--- LISTA DE PRODUCTOS ---");
            for (int i = 0; i < codigos.Count; i++)
            {
                Console.WriteLine(codigos[i] + " | " + nombres[i] + " | Stock: " + stocks[i] +
                                  " | Costo: Bs " + costos[i].ToString("F2") +
                                  " | Precio: Bs " + precios[i].ToString("F2"));
            }
        }

        static void BuscarProducto(List<string> codigos, List<string> nombres, List<int> stocks, List<double> costos, List<double> precios)
        {
            Console.Write("Ingrese el código a buscar: ");
            string codigo = Console.ReadLine().Trim().ToUpper();
            int pos = BuscarIndice(codigos, codigo);

            if (pos == -1)
            {
                Console.WriteLine("Producto no encontrado.");
            }
            else
            {
                Console.WriteLine("Encontrado -> " + codigos[pos] + " | " + nombres[pos] +
                                  " | Stock: " + stocks[pos] +
                                  " | Costo: Bs " + costos[pos].ToString("F2") +
                                  " | Precio: Bs " + precios[pos].ToString("F2"));
            }
        }

        static void ModificarProducto(List<string> codigos, List<string> nombres, List<int> stocks, List<double> costos, List<double> precios)
        {
            Console.Write("Ingrese el código del producto a modificar: ");
            string codigo = Console.ReadLine().Trim().ToUpper();
            int pos = BuscarIndice(codigos, codigo);

            if (pos == -1)
            {
                Console.WriteLine("Error: el producto no existe.");
                return;
            }

            Console.Write("Nuevo nombre: ");
            string nombre = Console.ReadLine().Trim();
            while (string.IsNullOrWhiteSpace(nombre))
            {
                Console.Write("Error: el nombre no puede estar vacío. Ingrese nuevamente: ");
                nombre = Console.ReadLine().Trim();
            }

            Console.Write("Nuevo stock: ");
            int stock = Convert.ToInt32(Console.ReadLine());
            while (stock < 0)
            {
                Console.Write("Error: no puede ser negativo. Ingrese nuevamente: ");
                stock = Convert.ToInt32(Console.ReadLine());
            }

            Console.Write("Nuevo costo unitario (Bs): ");
            double costo = Convert.ToDouble(Console.ReadLine());
            while (costo < 0)
            {
                Console.Write("Error: no puede ser negativo. Ingrese nuevamente: ");
                costo = Convert.ToDouble(Console.ReadLine());
            }

            Console.Write("Nuevo precio de venta (Bs): ");
            double precio = Convert.ToDouble(Console.ReadLine());
            while (precio < 0)
            {
                Console.Write("Error: no puede ser negativo. Ingrese nuevamente: ");
                precio = Convert.ToDouble(Console.ReadLine());
            }

            nombres[pos] = nombre;
            stocks[pos] = stock;
            costos[pos] = costo;
            precios[pos] = precio;

            Console.WriteLine("Producto modificado correctamente.");
        }

        static void EliminarProducto(List<string> codigos, List<string> nombres, List<int> stocks, List<double> costos, List<double> precios)
        {
            Console.Write("Ingrese el código del producto a eliminar: ");
            string codigo = Console.ReadLine().Trim().ToUpper();
            int pos = BuscarIndice(codigos, codigo);

            if (pos == -1)
            {
                Console.WriteLine("Error: el producto no existe.");
                return;
            }

            codigos.RemoveAt(pos);
            nombres.RemoveAt(pos);
            stocks.RemoveAt(pos);
            costos.RemoveAt(pos);
            precios.RemoveAt(pos);

            Console.WriteLine("Producto eliminado correctamente.");
        }

        static void MostrarStockBajo(List<string> codigos, List<string> nombres, List<int> stocks)
        {
            Console.WriteLine("\n--- PRODUCTOS CON STOCK BAJO (menor a 5) ---");
            int contador = 0;
            for (int i = 0; i < codigos.Count; i++)
            {
                if (stocks[i] < 5)
                {
                    Console.WriteLine(codigos[i] + " | " + nombres[i] + " | Stock: " + stocks[i]);
                    contador++;
                }
            }

            if (contador == 0)
            {
                Console.WriteLine("No hay productos con stock bajo.");
            }
        }

        static void MostrarValorInventario(List<int> stocks, List<double> costos)
        {
            double valorTotal = 0;
            for (int i = 0; i < stocks.Count; i++)
            {
                valorTotal = valorTotal + (stocks[i] * costos[i]);
            }
            Console.WriteLine("\nValor total del inventario (al costo): Bs " + valorTotal.ToString("F2"));
        }

        static void Main(string[] args)
        {
            List<string> codigos = new List<string>();
            List<string> nombres = new List<string>();
            List<int> stocks = new List<int>();
            List<double> costos = new List<double>();
            List<double> precios = new List<double>();

            int opcion = 0;

            while (opcion != 8)
            {
                Console.WriteLine("\n=== MENÚ GESTIÓN DE INVENTARIO ===");
                Console.WriteLine("1. Registrar producto");
                Console.WriteLine("2. Listar productos");
                Console.WriteLine("3. Buscar producto");
                Console.WriteLine("4. Modificar producto");
                Console.WriteLine("5. Eliminar producto");
                Console.WriteLine("6. Mostrar productos con stock bajo");
                Console.WriteLine("7. Mostrar valor del inventario");
                Console.WriteLine("8. Salir");
                Console.Write("Elija una opción: ");
                opcion = Convert.ToInt32(Console.ReadLine());

                if (opcion == 1) RegistrarProducto(codigos, nombres, stocks, costos, precios);
                else if (opcion == 2) ListarProductos(codigos, nombres, stocks, costos, precios);
                else if (opcion == 3) BuscarProducto(codigos, nombres, stocks, costos, precios);
                else if (opcion == 4) ModificarProducto(codigos, nombres, stocks, costos, precios);
                else if (opcion == 5) EliminarProducto(codigos, nombres, stocks, costos, precios);
                else if (opcion == 6) MostrarStockBajo(codigos, nombres, stocks);
                else if (opcion == 7) MostrarValorInventario(stocks, costos);
                else if (opcion == 8) Console.WriteLine("Saliendo del sistema...");
                else Console.WriteLine("Opción no válida.");
            }
        }
    }
}
