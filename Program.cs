using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Main;


namespace Main
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcion;
            do
            {
                Console.WriteLine("╔════════════════════════════════════╗");
                Console.WriteLine("║        MENÚ PRINCIPAL              ║");
                Console.WriteLine("╠════════════════════════════════════╣");
                Console.WriteLine("║ 1. Conversor de Monedas            ║"); //Mauro Pimentel
                Console.WriteLine("║ 2. Ayudante de Compra de Celular   ║"); //Erick Minaya
                Console.WriteLine("║ 3. Juego: Número Ganador           ║"); //Alex Carrillo
                Console.WriteLine("║ 4. Evaluación de Estudiante        ║"); //Alessandra Igreda
                Console.WriteLine("║ 5. Calculadora de Imc              ║"); //Mayumi Ostos (Delegada)
                Console.WriteLine("║ 0. Salir                           ║");
                Console.WriteLine("╚════════════════════════════════════╝");
                Console.Write("\nOpción: ");


                int.TryParse(Console.ReadLine(), out opcion);

                Console.Clear();

                switch (opcion)
                {
                    case 1:
                        ConversorMonedasEuros.SaludoInicial();
                        ConversorMonedasEuros.Convertir();
                        ConversorMonedasEuros.SaludoFin();
                        break;

                    case 2:
                        CompraCelular.Inicio();
                        CompraCelular.Compra();
                        CompraCelular.Final();
                        break;

                    case 3:
                        NumeroGanador.Jugar();
                        break;

                    case 4:
                        Evaluacion_Estudiante.Ejecutar();
                        break;

                    case 5:
                        ImcCalculator.Ejecutar();
                        break;

                    case 0:
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

                if (opcion != 0)
                {
                    Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
                    Console.ReadKey();
                }
                //Console.WriteLine("\nPresione cualquier tecla para salir...");
                //Console.ReadKey();
            } while (opcion != 0);
        }
    }
}
