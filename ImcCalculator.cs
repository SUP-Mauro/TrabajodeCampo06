using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main
{
    public static class ImcCalculator
    {
        public static void Cabecera()
        {
            Console.WriteLine("╔════════════════════════════════════╗");
            Console.WriteLine("║ Cálculo de índice de masa corporal ║");
            Console.WriteLine("╚════════════════════════════════════╝");
        }

        public static void TextoFormula()
        {
            Console.WriteLine("╔══════════════════════════════════════╗");
            Console.WriteLine("║    IMC = peso [kg] / altura² [m]     ║");
            Console.WriteLine("╚══════════════════════════════════════╝");
        }

        public static decimal Calculo(decimal peso, decimal estatura)
        {
            decimal estaturacuadrado = (decimal)Math.Pow((double)estatura, 2);
            decimal resultado = peso / estaturacuadrado;
            return resultado;
        }

        public static void EvaluarResultado(decimal imc)
        {
            Console.WriteLine($"\nEl resultado es: {imc:F2} ");

            if (imc < 16)
                Console.WriteLine("\nCriterio de ingreso en hospital");
            else if (imc < 18)
                Console.WriteLine("\nInfrapeso");
            else if (imc < 19)
                Console.WriteLine("\nBajo Peso");
            else if (imc < 26)
                Console.WriteLine("\nPeso normal (saludable)");
            else if (imc < 31)
                Console.WriteLine("\nSobrepeso (obesidad de grado I)");
            else if (imc < 36)
                Console.WriteLine("\nSobrepeso crónico (obesidad de grado II)");
            else if (imc < 41)
                Console.WriteLine("\nObesidad premórbida (obesidad de grado III)");
            else
                Console.WriteLine("\nObesidad mórbida (obesidad de grado IV)");
        }

        public static void Fin()
        {
            Console.WriteLine("╔════════════════════════════════════╗");
            Console.WriteLine("║           Fin del programa         ║");
            Console.WriteLine("╚════════════════════════════════════╝");
        }

        // Método principal que se llamará desde el menú
        public static void Ejecutar()
        {
            Cabecera();
            TextoFormula();

            decimal peso;
            Console.WriteLine("\nIngrese el peso (kg): ");
            while (!decimal.TryParse(Console.ReadLine(), out peso) || peso <= 0)
            {
                Console.WriteLine("Error: Debe ingresar un número válido y mayor a 0.");
            }

            decimal altura;
            Console.WriteLine("\nIngrese la altura (m): ");
            while (!decimal.TryParse(Console.ReadLine(), out altura) || altura <= 0)
            {
                Console.WriteLine("Error: Debe ingresar un número válido y mayor a 0.");
            }

            decimal imc = Calculo(peso, altura);

            EvaluarResultado(imc);

            Fin();
        }
    }
}
