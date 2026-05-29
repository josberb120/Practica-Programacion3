using System;
using System.Collections.Generic;

// 1. Cree una clase para agrupar los datos de cada estudiante
class Estudiante
{
    public string Nombre, Apellido, Literal;
    public double N1, N2, N3, N4, Promedio;
}

class Program
{
    static void Main()
    {
        // Ahora solo necesitamos una lista
        List<Estudiante> lista = new List<Estudiante>();
        int A = 0, B = 0, C = 0, Reprobados = 0;
        string respuesta;
        int contador = 1;

        // 2. Aqui se leen los datos
        do
        {
            Estudiante est = new Estudiante(); // Creamos una nueva "caja" para el estudiante actual

            Console.WriteLine($"\n--- INGRESE DATOS DEL ESTUDIANTE {contador} ---");
            Console.Write("Nombre: "); est.Nombre = Console.ReadLine();
            Console.Write("Apellido: "); est.Apellido = Console.ReadLine();
            Console.Write("Nota 1: "); est.N1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Nota 2: "); est.N2 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Nota 3: "); est.N3 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Nota 4: "); est.N4 = Convert.ToDouble(Console.ReadLine());

            est.Promedio = (est.N1 + est.N2 + est.N3 + est.N4) / 4;

            if (est.Promedio >= 90) { est.Literal = "A"; A++; }
            else if (est.Promedio >= 80) { est.Literal = "B"; B++; }
            else if (est.Promedio >= 70) { est.Literal = "C"; C++; }
            else { est.Literal = "D"; Reprobados++; }

            lista.Add(est); // Guardamos la caja completa en nuestra lista
            contador++;

            Console.Write("\n¿Desea agregar otro estudiante? (S/N): ");
            respuesta = Console.ReadLine().ToUpper();

        } while (respuesta == "S");

        // 3. ORDENAR POR APELLIDO (El código se reduce drásticamente)
        for (int i = 0; i < lista.Count - 1; i++)
        {
            for (int j = i + 1; j < lista.Count; j++)
            {
                if (lista[i].Apellido.CompareTo(lista[j].Apellido) > 0)
                {
                    // En lugar de mover 8 variables sueltas, solo intercambiamos las cajas completas
                    Estudiante aux = lista[i];
                    lista[i] = lista[j];
                    lista[j] = aux;
                }
            }
        }

        // 4. Aqui se muestran los resultados
        Console.Clear();
        Console.WriteLine("\n\t\tColegio Dios es bueno.");
        Console.WriteLine("\t\tCalificaciones del cuatrimestre\n");

        Console.WriteLine("=========================================================================");
        Console.WriteLine($"{"Nombre",-12} {"Apellido",-12} {"Nota1",-6} {"Nota2",-6} {"Nota3",-6} {"Nota4",-6} {"Promedio",-9} {"Literal"}");
        Console.WriteLine("=========================================================================");

        // Usamos un 'foreach' (por cada) que es la forma más fácil de leer una lista
        foreach (Estudiante e in lista)
        {
            Console.WriteLine($"{e.Nombre,-12} {e.Apellido,-12} {e.N1,-6} {e.N2,-6} {e.N3,-6} {e.N4,-6} {e.Promedio,-9} {e.Literal}");
        }


        Console.WriteLine("\n--- TOTALES ---");
        Console.WriteLine($"Estudiantes en A: {A}");
        Console.WriteLine($"Estudiantes en B: {B}");
        Console.WriteLine($"Estudiantes en C: {C}");
        Console.WriteLine($"Estudiantes Reprobados (D): {Reprobados}");

        Console.ReadKey();
    }
}