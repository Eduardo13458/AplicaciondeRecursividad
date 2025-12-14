using System;
using System.Collections.Generic;
using RecursiveApp.Core;

namespace RecursiveApp.UI
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== APLICACIONES AVANZADAS DE RECURSIVIDAD ===\n");

            // --- CASO 1: Fibonacci con Memoization ---
            Console.WriteLine("1. Fibonacci (Cálculo Eficiente)");
            var fibService = new FibonacciService();
            int n = 50; // Un número que congelaría una recursión normal
            try
            {
                long result = fibService.Calculate(n);
                Console.WriteLine($"   Fibonacci de {n} es: {result:N0}");
            }
            catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }


            // --- CASO 2: Verificador de Palíndromos ---
            Console.WriteLine("\n2. Detector de Palíndromos");
            string phrase = "Anita lava la tina";
            bool isPal = PalindromeService.IsPalindrome(phrase);
            Console.WriteLine($"   Frase: '{phrase}'");
            Console.WriteLine($"   ¿Es palíndromo? -> {isPal}");


            // --- CASO 3: Torres de Hanoi ---
            Console.WriteLine("\n3. Torres de Hanoi (Algoritmo)");
            var hanoi = new HanoiSolver();
            int disks = 3;
            Console.WriteLine($"   Resolviendo para {disks} discos:");

            try
            {
                List<HanoiMove> steps = hanoi.Solve(disks);

                // Iteramos la lista de resultados (Clean Code: Separation of Concerns)
                int stepCount = 1;
                foreach (var move in steps)
                {
                    Console.WriteLine($"   Paso {stepCount++}: Mover Disco {move.DiskId} de [{move.FromPeg}] a [{move.ToPeg}]");
                }
                Console.WriteLine($"   Total de movimientos: {steps.Count}");
            }
            catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }

            Console.WriteLine("\nPresione cualquier tecla para salir.");
            Console.ReadKey();
        }
    }
}