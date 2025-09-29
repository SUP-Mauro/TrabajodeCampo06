using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Main
{
    internal class ConversorMonedasEuros
    {
        // Tasas de conversión
        public static double dolar_euro = 0.86;
        public static double libra_euro = 1.14;
        public static double sol_euro = 0.24;
        public static double euro_dolar = 1.17;
        public static double euro_libra = 0.87;
        public static double euro_sol = 4.09;
        public static void SaludoInicial()
        {
            Console.WriteLine("**********************************");
            Console.WriteLine("Bienvenido al conversor de monedas");
            Console.WriteLine("**********************************");
        }

        public static void SaludoFin()
        {
            Console.WriteLine("***************************************");
            Console.WriteLine("Fin del programa, gracias por su visita");
            Console.WriteLine("***************************************");
        }

        public static void Convertir()
        {
            Console.WriteLine("Escoge una opcion para el cambio de divisa:\n");
            Console.WriteLine("Opcion 1 - De Dolares a Euro");
            Console.WriteLine("Opcion 2 - De Libras a Euro");
            Console.WriteLine("Opcion 3 - De Soles a Euro");
            Console.WriteLine("Opcion 4 - De Euro a Dolares");
            Console.WriteLine("Opcion 5 - De Euro a Libras");
            Console.WriteLine("Opcion 6 - De Euro a Soles");

            int opcion;
            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Entrada inválida. Debe ingresar un número del 1 al 6.");
                return;
            }

            Console.Write("Ingrese la cantidad de dinero que piensa convertir: ");
            double cantidad;
            if (!double.TryParse(Console.ReadLine(), out cantidad))
            {
                Console.WriteLine("Entrada inválida. Debe ingresar un número válido.");
                return;
            }

            switch (opcion)
            {
                case 1:
                    Console.WriteLine("Usted escogió cambiar de Dólares a Euros");
                    Console.WriteLine($"La cantidad de dólares es {cantidad} y el total que va a recibir en euros es {Math.Round(dolar_euro * cantidad, 2)}");
                    break;

                case 2:
                    Console.WriteLine("Usted escogió cambiar de Libras a Euros");
                    Console.WriteLine($"La cantidad de libras es {cantidad} y el total que va a recibir en euros es {Math.Round(libra_euro * cantidad, 2)}");
                    break;

                case 3:
                    Console.WriteLine("Usted escogió cambiar de Soles a Euros");
                    Console.WriteLine($"La cantidad de soles es {cantidad} y el total que va a recibir en euros es {Math.Round(sol_euro * cantidad, 2)}");
                    break;

                case 4:
                    Console.WriteLine("Usted escogió cambiar de Euros a Dólares");
                    Console.WriteLine($"La cantidad de euros es {cantidad} y el total que va a recibir en Dólares es {Math.Round(euro_dolar * cantidad, 2)}");
                    break;

                case 5:
                    Console.WriteLine("Usted escogió cambiar de Euros a Libras");
                    Console.WriteLine($"La cantidad de euros es {cantidad} y el total que va a recibir en Libras es {Math.Round(euro_libra * cantidad, 2)}");
                    break;

                case 6:
                    Console.WriteLine("Usted escogió cambiar de Euros a Soles");
                    Console.WriteLine($"La cantidad de Euros es {cantidad} y el total que va a recibir en Soles es {Math.Round(euro_sol * cantidad, 2)}");
                    break;

                default:
                    Console.WriteLine("¿No sabe leer? Escoja una opción del 1 al 6.");
                    break;
            }
        }
    }
}