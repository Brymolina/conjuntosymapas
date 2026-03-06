using System;
using System.Collections.Generic;

class Program
{
    static Dictionary<string, HashSet<string>> equipos = new Dictionary<string, HashSet<string>>();

    static void RegistrarEquipo()
    {
        Console.Write("Ingrese el nombre del equipo: ");
        string nombre = Console.ReadLine() ?? "";

        if (!equipos.ContainsKey(nombre))
        {
            equipos[nombre] = new HashSet<string>();
            Console.WriteLine("Equipo registrado correctamente.");
        }
        else
        {
            Console.WriteLine("El equipo ya se encuentra registrado.");
        }
    }

    static void RegistrarJugador()
    {
        Console.Write("Ingrese el nombre del equipo: ");
        string equipo = Console.ReadLine() ?? "";

        if (equipos.ContainsKey(equipo))
        {
            Console.Write("Ingrese el nombre del jugador: ");
            string jugador = Console.ReadLine() ?? "";

            equipos[equipo].Add(jugador);
            Console.WriteLine("Jugador registrado correctamente.");
        }
        else
        {
            Console.WriteLine("El equipo no existe.");
        }
    }

    static void MostrarEquipos()
    {
        Console.WriteLine("\nEquipos registrados:");

        foreach (var equipo in equipos.Keys)
        {
            Console.WriteLine(equipo);
        }
    }

    static void MostrarJugadores()
    {
        Console.Write("Ingrese el nombre del equipo: ");
        string equipo = Console.ReadLine() ?? "";

        if (equipos.ContainsKey(equipo))
        {
            Console.WriteLine("Jugadores del equipo:");

            foreach (var jugador in equipos[equipo])
            {
                Console.WriteLine(jugador);
            }
        }
        else
        {
            Console.WriteLine("Equipo no encontrado.");
        }
    }

    static void Main()
    {
        int opcion = 0;

        do
        {
            Console.WriteLine("\nMENU DEL SISTEMA");
            Console.WriteLine("1. Registrar equipo");
            Console.WriteLine("2. Registrar jugador");
            Console.WriteLine("3. Mostrar equipos");
            Console.WriteLine("4. Mostrar jugadores de un equipo");
            Console.WriteLine("5. Salir");

            Console.Write("Seleccione una opción: ");
            int.TryParse(Console.ReadLine(), out opcion);

            switch (opcion)
            {
                case 1:
                    RegistrarEquipo();
                    break;

                case 2:
                    RegistrarJugador();
                    break;

                case 3:
                    MostrarEquipos();
                    break;

                case 4:
                    MostrarJugadores();
                    break;

                case 5:
                    Console.WriteLine("Saliendo...");
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }

        } while (opcion != 5);
    }
}