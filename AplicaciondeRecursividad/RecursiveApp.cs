using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace RecursiveApp.Core
{
    // ==========================================
    // 1. SERVICIO DE FIBONACCI (Optimizado)
    // ==========================================
    public class FibonacciService
    {
        // Cache para almacenar resultados previos (Memoization)
        // Evita re-calcular ramas del árbol recursivo.
        private readonly Dictionary<int, long> _memoizationCache;

        public FibonacciService()
        {
            _memoizationCache = new Dictionary<int, long>();
        }

        public long Calculate(int n)
        {
            if (n < 0) throw new ArgumentException("Fibonacci undefined for negative numbers.");
            return CalculateRecursive(n);
        }

        private long CalculateRecursive(int n)
        {
            // 1. Caso Base
            if (n == 0) return 0;
            if (n == 1) return 1;

            // 2. Verificación de Caché (Optimización)
            if (_memoizationCache.ContainsKey(n))
            {
                return _memoizationCache[n];
            }

            // 3. Paso Recursivo
            long result = CalculateRecursive(n - 1) + CalculateRecursive(n - 2);

            // Guardamos en caché antes de retornar
            _memoizationCache[n] = result;

            return result;
        }
    }

    // ==========================================
    // 2. SERVICIO DE PALÍNDROMOS
    // ==========================================
    public static class PalindromeService
    {
        public static bool IsPalindrome(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return false;

            // Limpieza: quitamos espacios y símbolos, dejamos solo letras minúsculas
            string cleanText = Regex.Replace(text.ToLower(), "[^a-z0-9]", "");

            return CheckRecursive(cleanText, 0, cleanText.Length - 1);
        }

        private static bool CheckRecursive(string text, int leftIndex, int rightIndex)
        {
            // 1. Caso Base: Si los punteros se cruzan, hemos verificado todo.
            if (leftIndex >= rightIndex)
            {
                return true;
            }

            // 2. Caso Base de Fallo: Si los caracteres no coinciden, no es palíndromo.
            if (text[leftIndex] != text[rightIndex])
            {
                return false;
            }

            // 3. Paso Recursivo: Cerrar el cerco (avanzar izquierda, retroceder derecha)
            return CheckRecursive(text, leftIndex + 1, rightIndex - 1);
        }
    }

    // ==========================================
    // 3. SOLUCIONADOR TORRES DE HANOI
    // ==========================================

    // Objeto de datos (DTO) para representar un movimiento
    public struct HanoiMove
    {
        public int DiskId { get; }
        public string FromPeg { get; }
        public string ToPeg { get; }

        public HanoiMove(int disk, string from, string to)
        {
            DiskId = disk;
            FromPeg = from;
            ToPeg = to;
        }
    }

    public class HanoiSolver
    {
        public List<HanoiMove> Solve(int numberOfDisks)
        {
            if (numberOfDisks < 1) throw new ArgumentException("Minimum 1 disk required.");

            var moves = new List<HanoiMove>();
            MoveRecursive(numberOfDisks, "Origen", "Destino", "Auxiliar", moves);
            return moves;
        }

        private void MoveRecursive(int n, string source, string target, string auxiliary, List<HanoiMove> moves)
        {
            // 1. Caso Base: Mover el disco 1 (el más pequeño)
            if (n == 1)
            {
                moves.Add(new HanoiMove(1, source, target));
                return;
            }

            // 2. Paso Recursivo A: Mover n-1 discos de Origen a Auxiliar
            MoveRecursive(n - 1, source, auxiliary, target, moves);

            // 3. Mover el disco n (el más grande actual) de Origen a Destino
            moves.Add(new HanoiMove(n, source, target));

            // 4. Paso Recursivo B: Mover los n-1 discos de Auxiliar a Destino
            MoveRecursive(n - 1, auxiliary, target, source, moves);
        }
    }
}