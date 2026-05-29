// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

using System;
using System.Collections.Generic;
using System.Linq;

class Info_Estudiante
{
    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public string Nota { get; set; }
    public int Promedio { get; set; }

    // Lista para guardar las notas individuales
    public List<int> Notas { get; set; } = new List<int>();
}

class Program
{
    static void Main()
    {
        List<Info_Estudiante> Estudiantes = new List<Info_Estudiante>();

        Console.Write("¿Cuántos estudiantes deseas agregar?: ");
        int Ne = int.Parse(Console.ReadLine());

        Console.Write("¿Cuántas notas tendrá cada estudiante?: ");
        int Nts = int.Parse(Console.ReadLine());

        for (int i = 0; i < Ne; i++)
        {
            Console.WriteLine($"\nEstudiante #{i + 1}");

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Apellido: ");
            string apellido = Console.ReadLine();

            int suma = 0;

            // Lista temporal de notas
            List<int> notasEstudiante = new List<int>();

            for (int j = 0; j < Nts; j++)
            {
                Console.Write($"Ingrese la nota {j + 1}: ");
                int nota = int.Parse(Console.ReadLine());

                suma += nota;

                // Guardar cada nota
                notasEstudiante.Add(nota);
            }

            int promedio = suma / Nts;

            string Nota;

            if (promedio >= 90 && promedio <= 100)
            {
                Nota = "A";
            }
            else if (promedio >= 80)
            {
                Nota = "B";
            }
            else if (promedio >= 70)
            {
                Nota = "C";
            }
            else
            {
                Nota = "F";
            }

            // Guardar estudiante por completo junto a sus notas. Segunda ver.
            Estudiantes.Add(new Info_Estudiante
            {
                Nombre = nombre,
                Apellido = apellido,
                Promedio = promedio,
                Nota = Nota,
                Notas = notasEstudiante
            });
        }
        // Ordenar por apellido 
        var orden = Estudiantes.OrderBy(e => e.Apellido).ToList();
        //Ya con todos los valores dados y guardados en esta versión si limpio la pantalla antes de mostrar lo pedido.
        Console.Clear();

        Console.WriteLine("\t\tColegio Dios es bueno.");
        Console.WriteLine("\t\tCalificaciones del cuatrimestre\n");

        Console.WriteLine("======================================================================================");

        // Encabezados
        Console.Write($"{"Nombre",-15}{"Apellido",-15}");

        for (int i = 0; i < Nts; i++)
        {
            Console.Write($"{"Nota " + (i + 1),-10}");
        }

        Console.Write($"{"Promedio",-12}{"Literal",-10}");
        Console.WriteLine();

        Console.WriteLine("======================================================================================");

        // Imprimir estudiantes
        foreach (var e in orden)
        {
            Console.Write($"{e.Nombre,-15}");
            Console.Write($"{e.Apellido,-15}");

            // Imprimir notas individuales
            for (int j = 0; j < e.Notas.Count; j++)
            {
                Console.Write($"{e.Notas[j],-10}");
            }

            Console.Write($"{e.Promedio,-12}");
            Console.Write($"{e.Nota,-10}");

            Console.WriteLine();
        }

        // Mostrar los grupos estudiantes por Nota.
        var Nots_A = Estudiantes.Where(e => e.Nota == "A");
        var Nots_B = Estudiantes.Where(e => e.Nota == "B");
        var Nots_C = Estudiantes.Where(e => e.Nota == "C");
        var Nots_F = Estudiantes.Where(e => e.Nota == "F");

        // Contadores
        int Cant_A = Nots_A.Count();
        int Cant_B = Nots_B.Count();
        int Cant_C = Nots_C.Count();
        int Cant_F = Nots_F.Count();

        Console.WriteLine("\n============== Resumen de notas y resultados ==============\n");

        Console.WriteLine($"Estudiantes aprobados en A: {Cant_A}");
        Console.WriteLine($"Estudiantes aprobados en B: {Cant_B}");
        Console.WriteLine($"Estudiantes aprobados en C: {Cant_C}");
        Console.WriteLine($"Estudiantes reprobados: {Cant_F}");

        //if (Nots_.Any()) es una condicion adicional que pense en agregar en caso de que no tengamos estudiantes en esas letras/promedios, digase que en lugar de ver los espacion vacios solo veremos los que si pasen o reprueben en sus respectivas letras.
        //no le pongo un else, ya que para que le agrego un mensaje aparte si mi idea era que no mostrara lo que no es necesario.
        // Como usted dijo que los grupos no eran lo que pidio o necesatios, simplemente dejase esa parte del codigo como un comentatio.
        // if (Nots_A.Any())
        //{
        //  Console.WriteLine("\n=== Estudiantes aprobados en A ===");

        //  foreach (var e in Nots_A)
        //  {
        //    Console.WriteLine($"{e.Nombre} {e.Apellido} -> {e.Promedio}");
        // }
        //}

        //  if (Nots_B.Any())
        //   {
        //  Console.WriteLine("\n=== Estuduantes aprobados en B ===");

        //  foreach (var e in Nots_B)
        // {
        // Console.WriteLine($"{e.Nombre} {e.Apellido} -> {e.Promedio}");
        // }
        // }

        //   if (Nots_C.Any())
        //   {
        //   Console.WriteLine("\n=== Estudiantes aprobados en C ===");

        //   foreach (var e in Nots_C)
        //    {
        //    Console.WriteLine($"{e.Nombre} {e.Apellido} -> {e.Promedio}");
        //  }
        //  }

        //  if (Nots_F.Any())
        //  {
        //  Console.WriteLine("\n=== Reprobados (promediados en F) ===");

        //  foreach (var e in Nots_F)
        //   {
        //   Console.WriteLine($"{e.Nombre} {e.Apellido} -> {e.Promedio}");
        //   }
        //  }

        Console.WriteLine("\nMuchas gracias por consultar, favor intenter nuevamente en otro momento.");
    }
}
