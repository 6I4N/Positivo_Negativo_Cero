/*
Pide un número y di si es:
 - positivo
 - negativo
 - cero 
*/

namespace Positivo_Negativo_Cero
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingresa un número: ");
            int numero = Convert.ToInt32(Console.ReadLine());

            if (numero > 0)
            {
                Console.WriteLine("El número es positivo");
            }
            else if (numero < 0)
            {
                Console.WriteLine("El número es negativo");
            }
            else
            {
                Console.WriteLine("El número es cero");
            }
        }
    }
}
