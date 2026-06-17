using System;

class Paciente
{
    public string Nombre;
    public string Cedula;
    public string FechaTurno;
}

class Program
{
    static void Main()
    {
        Paciente[] turnos = new Paciente[10];
        int cantidad = 0;
        int opcion;

        do
        {
            Console.WriteLine("\n* CLINICA ESTATAL AMAZONICA * ");
            Console.WriteLine("1. Registrar turno");
            Console.WriteLine("2. Ver turnos");
            Console.WriteLine("3. Salir");
            Console.Write("Seleccione una opcion: ");

            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    if (cantidad < turnos.Length)
                    {
                        Paciente p = new Paciente();

                        Console.Write("Nombre completo del paciente: ");
                        p.Nombre = Console.ReadLine();

                        Console.Write("Cedula: ");
                        p.Cedula = Console.ReadLine();

                        Console.Write("Fecha del turno: ");
                        p.FechaTurno = Console.ReadLine();

                        turnos[cantidad] = p;
                        cantidad++;

                        Console.WriteLine("Turno registrado correctamente.");
                    }
                    else
                    {
                        Console.WriteLine("No hay espacio para mas turnos.");
                    }
                    break;

                case 2:
                    Console.WriteLine("\n*** TURNOS AGENDADOS *** ");

                    for (int i = 0; i < cantidad; i++)
                    {
                        Console.WriteLine(
                            $"Paciente: {turnos[i].Nombre} | Cedula: {turnos[i].Cedula} | Fecha: {turnos[i].FechaTurno}"
                        );
                    }

                    if (cantidad == 0)
                    {
                        Console.WriteLine("No existen turnos registrados.");
                    }
                    break;

                case 3:
                    Console.WriteLine("Programa finalizado.");
                    break;

                default:
                    Console.WriteLine("Opcion no valida.");
                    break;
            }

        } while (opcion != 3);
    }
}
