using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menú
{
    internal class Libreria
    {

        public static string[] nombres = new string[0];
        public static decimal[] precios = new decimal[0];


        public static void Registrar()
        {
            Console.Write("Ingrese nombre del libro: ");
            string nombre = Console.ReadLine();

            if (nombre == "")
            {
                Console.WriteLine(" Nombre vacío.");
                return;
            }


            int i = 0;
            while (i < nombres.Length)
            {
                if (nombres[i].ToUpper() == nombre.ToUpper())
                {
                    Console.WriteLine(" Ya existe un libro con ese nombre.");
                    return;
                }
                i++;
            }

            Console.Write("Ingrese precio: ");
            string precioTexto = Console.ReadLine();

            decimal precio;

            if (!decimal.TryParse(precioTexto, out precio))
            {
                Console.WriteLine(" El precio debe ser numérico.");
                return;
            }

            if (precio < 0)
            {
                Console.WriteLine(" No se aceptan precios negativos.");
                return;
            }

            if (precio > 1000)
            {
                Console.WriteLine(" Máximo permitido: 1000.");
                return;
            }

            Array.Resize(ref nombres, nombres.Length + 1);
            Array.Resize(ref precios, precios.Length + 1);

            nombres[nombres.Length - 1] = nombre;
            precios[precios.Length - 1] = precio;

            Console.WriteLine(" Libro registrado.");
        }

        public static void Mostrar()
        {
            if (nombres.Length == 0)
            {
                Console.WriteLine(" No hay libros.");
                return;
            }

            Console.BackgroundColor = ConsoleColor.Yellow;
            Console.ForegroundColor = ConsoleColor.Black;

            int i = 0;
            while (i < nombres.Length)
            {
                Console.Write(nombres[i] + " - S/" + precios[i] + " | ");
                i++;
            }

            Console.ResetColor();
            Console.WriteLine();
        }

        public static void Modificar()
        {
            Console.Write("Ingrese libro a modificar: ");
            string buscar = Console.ReadLine();

            int pos = -1;
            int i = 0;

            while (i < nombres.Length)
            {
                if (nombres[i].ToUpper() == buscar.ToUpper())
                {
                    pos = i;
                    break;
                }
                i++;
            }
            if (pos == -1)
            {
                Console.WriteLine(" Libro no encontrado.");
                return;
            }
            Console.Write("Nuevo nombre: ");
            string nuevoNombre = Console.ReadLine();

            if (nuevoNombre == "")
            {
                Console.WriteLine("Nombre no válido.");
                return;
            }

            int j = 0;
            while (j < nombres.Length)
            {
                if (j != pos && nombres[j].ToUpper() == nuevoNombre.ToUpper())
                {
                    Console.WriteLine(" Ya existe un libro con ese nombre.");
                    return;
                }
                j++;
            }
            Console.Write("Nuevo precio: ");
            string precioTexto = Console.ReadLine();

            decimal nuevoPrecio;

            if (!decimal.TryParse(precioTexto, out nuevoPrecio))
            {
                Console.WriteLine(" Precio inválido.");
                return;
            }

            if (nuevoPrecio < 0)
            {
                Console.WriteLine("Precio negativo no permitido.");
                return;
            }

            if (nuevoPrecio > 1000)
            {
                Console.WriteLine(" Máximo permitido: 1000.");
                return;
            }
            nombres[pos] = nuevoNombre;
            precios[pos] = nuevoPrecio;
            Console.WriteLine(" Libro modificado.");
        }
        public static void Eliminar()
        {
            Console.Write("Ingrese libro a eliminar: ");
            string buscar = Console.ReadLine();
            int pos = -1;
            int i = 0;
            while (i < nombres.Length)
            {
                if (nombres[i].ToUpper() == buscar.ToUpper())
                {
                    pos = i;
                    break;
                }
                i++;
            }
            if (pos == -1)
            {
                Console.WriteLine(" Libro no encontrado.");
                return;
            }
            string[] nuevosN = new string[nombres.Length - 1];
            decimal[] nuevosP = new decimal[precios.Length - 1];

            int a = 0, b = 0;
            while (a < nombres.Length)
            {
                if (a != pos)
                {
                    nuevosN[b] = nombres[a];
                    nuevosP[b] = precios[a];
                    b++;
                }
                a++;
            }

            nombres = nuevosN;
            precios = nuevosP;

            Console.WriteLine(" Eliminado.");
        }

    }
}
