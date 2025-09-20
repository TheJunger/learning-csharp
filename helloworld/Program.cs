using System;

namespace holaMundo
{
    internal class Programa
    {
        static void Main(string[] _)
        {
            //string? si la variable PUEDE ser nula
            //string seco si la variable NO DEBE ser nula
            string? nombre;
            DateTime fecha = DateTime.Now;
            Console.WriteLine("Ingresa tu Nombre: ");
            nombre = Console.ReadLine();
            //Validar datos para evitar el warning.
            Console.WriteLine($"Tu nombre es: {nombre}, la fecha de hoy es {fecha}");
        }
    }
}