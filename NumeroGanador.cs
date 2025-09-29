using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main
{
    internal class NumeroGanador
    {

        
         public static void Jugar()
         {
             Console.WriteLine("Número aleatorio");
             Console.WriteLine("Adivina el número del 1 al 10");

             // Generamos un número aleatorio entre 1 y 10
             Random rnd = new Random();
             int numeroGanador = rnd.Next(1, 11); // 11 es exclusivo, por eso llega hasta 10

             // Pedimos al usuario su número
             Console.Write("Ingrese un número del 1 al 10: ");
             int numeroElegido;

             // Validamos que sea número
             if (!int.TryParse(Console.ReadLine(), out numeroElegido))
             {
                 Console.WriteLine("Entrada inválida. Debes ingresar un número.");
                 return;
             }

             // Verificamos si ganó
             if (numeroElegido == numeroGanador)
             {
                Console.WriteLine($"¡Has ganado! Le atinaste al número {numeroGanador}.");
             }
             else
             {
                Console.WriteLine($"Lo siento, el número correcto era {numeroGanador}.");
                Environment.Exit(0); // Se cierra el programa si falla
             }

             // Mensajes adicionales
             if (numeroElegido > 10)
             {
                Console.WriteLine("Has pasado un poco... Era entre 1 y 10.");
             }

             if (numeroElegido < 1)
             {
                Console.WriteLine("Te has quedado corto.");
             }

             if (numeroElegido == 666)
             {
                Console.WriteLine("Has elegido el número de la bestia.");
             }

             if (numeroElegido == -666)
             {
                Console.WriteLine("Has elegido el número de la bestia, pero además en negativo.");
             }
         }
        
    }
}
