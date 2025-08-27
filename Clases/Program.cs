using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Acciones acciones = new Acciones();
            do while (true)
            {
                switch (Menu())
                {
                    case 1:
                        Console.WriteLine("Dame dos Numeros:");
                        int a = int.Parse(Console.ReadLine());
                        int b = int.Parse(Console.ReadLine());
                        Console.WriteLine("El resultado es: " + acciones.Sumar(a, b));
                        break;
                    case 2:
                        Console.WriteLine("Dame dos Numeros:");
                        a = int.Parse(Console.ReadLine());
                        b = int.Parse(Console.ReadLine());
                        Console.WriteLine("El resultado es: " + acciones.Restar(a, b));
                        break;
                    case 3:
                        Console.WriteLine("Dame dos Numeros:");
                        a = int.Parse(Console.ReadLine());
                        b = int.Parse(Console.ReadLine());
                        Console.WriteLine("El resultado es: " + acciones.Multiplicar(a, b));
                        break;
                    case 4:
                        Console.WriteLine("Dame dos Numeros:");
                        a = int.Parse(Console.ReadLine());
                        b = int.Parse(Console.ReadLine());
                        Console.WriteLine("El resultado es: " + acciones.Dividir(a, b));
                        break;
                    case 5:
                        Environment.Exit(0);
                            break;
                        default:

                        break;
                }
            }while (true);

        }
        static int Menu()
        {
            Console.WriteLine("------------------");
            Console.WriteLine("1)Sumar");
            Console.WriteLine("2Restar)");
            Console.WriteLine("3)Multiplicar");
            Console.WriteLine("4)Dividir");
            Console.WriteLine("5)Salir");
            Console.WriteLine("------------------");
            int opciones;
            opciones =int.Parse(Console.ReadLine());
            return opciones;
        }

    }
}
