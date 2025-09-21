using System;

namespace tryParse
{
    internal class Programa
    {
        static void Main(string[] _)
        {
            string? input;
            int num1;
            int num2;
            int num3;
            int sum;
            float prom;
            Console.WriteLine("Ingresa el numero 1");
            input = Console.ReadLine();
            if (input != null)
            {
                //out indica donde se guarda si la conversion es exitosa.
                if (int.TryParse(input, out num1))
                {
                    Console.WriteLine("Ingresa el numero 2");
                    input = Console.ReadLine();
                    if (input != null)
                    {
                        if (int.TryParse(input, out num2))
                        {
                            Console.WriteLine("Ingresa el numero 3");
                            input = Console.ReadLine();
                            if (int.TryParse(input, out num3))
                            {
                                sum = num1 + num2 + num3;
                                prom = (float)sum / 3; //3 maximo de numeros
                                                       //averiguar casteo.
                                                       //mejor usar double
                                                       //puedo mejorarlo con un while
                                                       //tryparse ya maneja el != null
                                                        
                                Console.WriteLine($"Suma: {sum}");
                                Console.WriteLine($"Promedio: {prom}");
                            }
                            else
                            {
                                Console.WriteLine("Caracter no valido.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Caracter no valido");
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Caracter no valido");
                }
            }
        }
    }
}