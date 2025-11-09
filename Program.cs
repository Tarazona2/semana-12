using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicioSemana12Funal
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string continuar;
            Libreria biblioteca = new Libreria();

            do
            {
                Console.Clear();
                Console.WriteLine("==== REGISTRO DE LIBROS ====\n");
                Console.WriteLine("Menú Principal");
                Console.WriteLine("1. Agregar libro");
                Console.WriteLine("2. Ver lista de libros");
                Console.WriteLine("3. Actualizar datos de libro");
                Console.WriteLine("4. Quitar libro");
                Console.WriteLine("0. Salir");
                Console.WriteLine("============================");

                int opcion;
                do
                {
                    Console.Write("\nSeleccione una opción (0-4): ");
                } while (!int.TryParse(Console.ReadLine(), out opcion) || opcion < 0 || opcion > 4);

                switch (opcion)
                {
                    case 0:
                        Console.WriteLine("\nSaliendo del sistema...");
                        return;
                    case 1:
                        biblioteca.Agregar();
                        break;
                    case 2:
                        biblioteca.Listar();
                        break;
                    case 3:
                        biblioteca.Actualizar();
                        break;
                    case 4:
                        biblioteca.Quitar();
                        break;
                }

                Console.Write("\n¿Desea realizar otra operación? (s/n): ");
                continuar = Console.ReadLine().Trim().ToLower();

            } while (continuar == "s");

            Console.WriteLine("\nGracias por usar el sistema de libros. Hasta pronto!");
        }
    }
}