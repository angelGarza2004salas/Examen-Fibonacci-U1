using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen_Fibonacci
{
    internal class Program
    {
        // ---- Función recursiva ----
        static int Fibonacci(int n)
        {
            //Instancia base cuando n es 1 o 2 se regresa 1
            if (n == 1 || n == 2) return 1;

            //la llamada recursiva suma los dos anteriores
            return Fibonacci(n - 1) + Fibonacci(n - 2);
            //instanicia final cuando n llega a 1 o 2
        }
        static void Main(string[] args)
        {
            Console.Write("Ingresa el valor de N: ");
            int n = int.Parse(Console.ReadLine());

            int resultado = Fibonacci(n);

            Console.WriteLine($"El {n}° número de la serie Fibonacci es: {resultado}");
        }
    }
}
