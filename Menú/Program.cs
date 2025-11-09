using System;

namespace Menú
{
    internal class Menú
    {
        public static int OpcionMenú()
        {
            string[] opciones = { "REGISTRAR", "MOSTRAR", "MODIFICAR", "ELIMINAR", "SALIR" };
            int index = 0;
            ConsoleKey tecla;

            do
            {
                Console.Clear();
                Console.WriteLine();
                Console.WriteLine("===============================================");
                Console.WriteLine("       BIENVENIDO A TU LIBRERIA VIRTUAL       ");
                Console.WriteLine("===============================================\n");
                Console.WriteLine("Use las flechas <-  ->  y presione ENTER para seleccionar\n");

                for (int i = 0; i < opciones.Length; i++)
                {
                    if (i == index)
                    {
                        Console.BackgroundColor = ConsoleColor.Magenta;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.Write("  " + opciones[i] + "  ");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.Write("   " + opciones[i] + "   ");
                    }
                    Console.Write("    ");
                }

                ConsoleKeyInfo info = Console.ReadKey(true);
                tecla = info.Key;

                if (tecla == ConsoleKey.RightArrow)
                {
                    index++;
                    if (index > opciones.Length - 1)
                        index = 0;
                }
                else if (tecla == ConsoleKey.LeftArrow)
                {
                    index--;
                    if (index < 0)
                        index = opciones.Length - 1;
                }

            } while (tecla != ConsoleKey.Enter);

            return index;
        }

        static void Main(string[] args)
        {
            int opcion;
            do
            {
                opcion = OpcionMenú();
                Console.Clear();

                switch (opcion)
                {
                    case 0: // REGISTRAR
                        Libreria.Registrar();
                        break;

                    case 1: // MOSTRAR
                        Libreria.Mostrar();
                        break;

                    case 2: // MODIFICAR
                        Libreria.Modificar();
                        break;

                    case 3: // ELIMINAR
                        Libreria.Eliminar();
                        break;

                    case 4: // SALIR
                        Console.WriteLine("Saliendo del programa...");
                        break;
                }

                if (opcion != 4)
                {
                    Console.WriteLine("\nPresione una tecla ENTER para volver al menú...");
                    Console.ReadKey();
                }

            } while (opcion != 4);
        }
    }
}
