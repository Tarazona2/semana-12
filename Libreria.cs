using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicioSemana12Funal
{
    internal class Libreria
    {
        string[] titulos = new string[0];
        decimal[] costos = new decimal[0];
        int cantidad = 0;

        public void Agregar()
        {
            string titulo;
            decimal costo;

            do
            {
                Console.Write("\nTítulo del libro: ");
                titulo = Console.ReadLine().Trim();

                if (string.IsNullOrEmpty(titulo))
                {
                    Console.WriteLine("El título no puede estar vacío.");
                    continue;
                }

                bool duplicado = false;
                foreach (var t in titulos)
                {
                    if (t != null && t.Equals(titulo, StringComparison.OrdinalIgnoreCase))
                    {
                        duplicado = true;
                        break;
                    }
                }

                if (duplicado)
                    Console.WriteLine(" Ya existe un libro con ese título.");
                else
                    break;

            } while (true);

            while (true)
            {
                Console.Write("Precio del libro: S/ ");
                if (decimal.TryParse(Console.ReadLine(), out costo) && costo > 0 && costo <= 1000)
                    break;
                else
                    Console.WriteLine(" Ingrese un precio válido (0 < precio ≤ 1000).");
            }

            Array.Resize(ref titulos, titulos.Length + 1);
            Array.Resize(ref costos, costos.Length + 1);
            titulos[cantidad] = titulo;
            costos[cantidad] = costo;
            cantidad++;

            Console.WriteLine("\n Libro agregado correctamente.");
        }

        public void Listar()
        {
            if (cantidad == 0)
            {
                Console.WriteLine("\nNo hay libros registrados.");
                return;
            }

            Console.WriteLine("\n#\tTÍTULO\t\tPRECIO");
            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine($"{i + 1}\t{titulos[i]}\t\tS/ {costos[i]:0.00}");
            }
        }

        public void Actualizar()
        {
            if (cantidad == 0)
            {
                Console.WriteLine("\nNo hay libros para actualizar.");
                return;
            }

            Console.Write("\nIngrese el título del libro a actualizar: ");
            string buscado = Console.ReadLine().Trim();
            int indice = Array.FindIndex(titulos, t => t.Equals(buscado, StringComparison.OrdinalIgnoreCase));

            if (indice == -1)
            {
                Console.WriteLine("\n Libro no encontrado.");
                return;
            }

            Console.Write("\nNuevo título: ");
            string nuevoTitulo = Console.ReadLine().Trim();

            if (string.IsNullOrEmpty(nuevoTitulo))
            {
                Console.WriteLine(" El nuevo título no puede estar vacío.");
                return;
            }

            if (Array.Exists(titulos, t => t.Equals(nuevoTitulo, StringComparison.OrdinalIgnoreCase) && t != titulos[indice]))
            {
                Console.WriteLine(" Ya existe otro libro con ese título.");
                return;
            }

            decimal nuevoCosto;
            while (true)
            {
                Console.Write("Nuevo precio: S/ ");
                if (decimal.TryParse(Console.ReadLine(), out nuevoCosto) && nuevoCosto > 0 && nuevoCosto <= 1000)
                    break;
                else
                    Console.WriteLine(" Ingrese un precio válido (0 < precio ≤ 1000).");
            }

            titulos[indice] = nuevoTitulo;
            costos[indice] = nuevoCosto;

            Console.WriteLine("\n Libro actualizado correctamente.");
        }

        public void Quitar()
        {
            if (cantidad == 0)
            {
                Console.WriteLine("\nNo hay libros para eliminar.");
                return;
            }

            Console.Write("\nIngrese el título del libro a eliminar: ");
            string eliminar = Console.ReadLine().Trim();

            int posEliminar = Array.FindIndex(titulos, t => t.Equals(eliminar, StringComparison.OrdinalIgnoreCase));

            if (posEliminar == -1)
            {
                Console.WriteLine("\n Libro no encontrado.");
                return;
            }

            for (int i = posEliminar; i < cantidad - 1; i++)
            {
                titulos[i] = titulos[i + 1];
                costos[i] = costos[i + 1];
            }

            Array.Resize(ref titulos, titulos.Length - 1);
            Array.Resize(ref costos, costos.Length - 1);
            cantidad--;

            Console.WriteLine("\n Libro eliminado correctamente.");
        }
    }
}
