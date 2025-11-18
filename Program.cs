using System;

namespace CalcularPromedio
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Escriba su nombre y apellido ");
            string nombre = Console.ReadLine();

            Console.WriteLine("Escriba su matricula ");
            string matricula = Console.ReadLine();

            Console.WriteLine("Escriba sus calificaciones finales de las siguinetes asignaturas ");

            Console.WriteLine("Matematicas cuantica ");
            float c1 = float.Parse(Console.ReadLine());

            Console.WriteLine("Ciclo de vida de las papas ");
            float c2 = float.Parse(Console.ReadLine());

            Console.WriteLine("Sociedades reptilianas ");
            float c3 = float.Parse(Console.ReadLine());

            Console.WriteLine("Idiomas intergalacticos ");
            float c4 = float.Parse(Console.ReadLine());

            Console.WriteLine("Fisica termonuclear");
            float c5 = float.Parse(Console.ReadLine());

            float Prom = (c1 + c2 + c3 + c4 + c5) / 5;

            Console.WriteLine($"Su nombre es: {nombre}");
            Console.WriteLine($"Su matricula es: {matricula}");
            Console.WriteLine($"Su promedio total es: {Prom}");

            Console.ReadKey();


        }

    }
}