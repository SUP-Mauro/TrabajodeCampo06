using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main
{
    internal class CompraCelular
    {
        public static void Inicio()
        {
            Console.WriteLine("\n*****************************************");
            Console.WriteLine(" Bienvenido a la compra de tu móvil");
            Console.WriteLine("*****************************************\n");
        }

        public static void Final()
        {
            Console.WriteLine("\n*****************************************");
            Console.WriteLine(" ¡Gracias por tu compra!");
            Console.WriteLine("*****************************************\n");
        }
        public static int LeerOpcion(string mensaje, int min, int max)
        {
            int opcion;
            while (true)
            {
                Console.WriteLine(mensaje);
                if (int.TryParse(Console.ReadLine(), out opcion) && opcion >= min && opcion <= max)
                    return opcion;

                Console.WriteLine($"Ingresa un número válido entre {min} y {max}\n");
            }
        }

        public static void Compra()
        {
            int opcion = LeerOpcion("¿Quieres un celular?\n1 - Android\n2 - Apple\n", 1, 2);

            switch (opcion)
            {
                case 1: //Android
                    Console.WriteLine("\nEscogiste un celular Android");
                    int plata = LeerOpcion("¿Tienes dinero?\n1 - Sí\n2 - No", 1, 2);

                    if (plata == 1)
                    {
                        int camara = LeerOpcion("¿Te importa la cámara?\n1 - Sí\n2 - No", 1, 2);
                        if (camara == 1)
                            Console.WriteLine("Compra el Google Pixel Supercámara");
                        else
                            Console.WriteLine("Compra un Android calidad-precio");
                    }
                    else
                    {
                        Console.WriteLine("Cómprate un celular chinito");
                    }
                    break;

                case 2: //Apple
                    Console.WriteLine("\nEscogiste un celular Apple");
                    int plata2 = LeerOpcion("¿Tienes dinero?\n1 - Sí\n2 - No", 1, 2);

                    if (plata2 == 1)
                        Console.WriteLine("Compra el iPhone 17 Pro Max");
                    else
                        Console.WriteLine("Compra un iPhone de segunda mano");
                    break;
            }
        }
    }
}
