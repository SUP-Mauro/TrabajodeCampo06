using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main
{
    public class Evaluacion_Estudiante
    {
        public static void Ejecutar()
        {
            // Alt + 201 ╔ /Alt+ 205 ═ / Alt +200 ╚ / Al + 186 ║ / Al + 187 ╗ / Al + 188 ╝
            Console.WriteLine("╔══════════════════╗");
            Console.WriteLine("║     EVALUACION   ║");
            Console.WriteLine("╚══════════════════╝");

            // Solicitar las notas al usuario
            double nota1 = SolicitarNota("primera");
            double nota2 = SolicitarNota("segunda");
            double nota3 = SolicitarNota("tercera");
            double nota4 = SolicitarNota("cuarta");

            double promedio = Calificador.CalcularPromedio(nota1, nota2, nota3, nota4);

            string estado = Calificador.DeterminarEstado(promedio);

            Console.WriteLine($"\nEl promedio del estudiante es: {promedio:F2}");
            Console.WriteLine("*");
            Console.WriteLine($"Estado: {estado}");
            Console.WriteLine("*");
        }

        private static double SolicitarNota(string ordinal)
        {
            double nota;
            bool entradaValida = false;

            do
            {
                Console.Write($"Ingrese la {ordinal} nota : ");
                string input = Console.ReadLine();

                if (double.TryParse(input, out nota) && nota >= 0 && nota <= 20)
                {
                    entradaValida = true;
                }
                else
                {
                    Console.WriteLine("Entrada no válida. Por favor, ingrese un número decimal entre 0 y 20.");
                }
            } while (!entradaValida);

            return nota;
        }
    }

    public static class Calificador
    {

        public static double CalcularPromedio(double n1, double n2, double n3, double n4)
        {
            return (n1 + n2 + n3 + n4) / 4.0;
        }

        public static string DeterminarEstado(double promedio)
        {
            if (promedio > 14.5)
            {
                return "APROBADO";
            }
            else if (promedio > 10) // Si no es > 14.5, entonces es <= 14.5. Aquí se evalúa > 10.
            {
                return "SUPLICATORIO";
            }
            else // Si no es > 10, entonces es <= 10
            {
                return "PERDIDO EL AÑO";
            }
        }
    }
}
