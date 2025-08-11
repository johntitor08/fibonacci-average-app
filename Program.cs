using System;
using System.Collections.Generic;

namespace FibonacciAverageApp
{
    class Program
    {
        static void Main(string[] args)
        {
            int depth = GetDepthFromUser();

            var sequence = GenerateFibonacciSequence(depth);

            double average = CalculateAverage(sequence);

            Console.WriteLine($"\nFibonacci serisi ({depth} eleman): {string.Join(", ", sequence)}");
            Console.WriteLine($"Ortalama: {average}");
        }

        static int GetDepthFromUser()
        {
            int depth;
            while (true)
            {
                Console.Write("Fibonacci serisi derinliğini giriniz (pozitif tam sayı): ");
                if (int.TryParse(Console.ReadLine(), out depth) && depth > 0)
                    return depth;
                Console.WriteLine("Geçersiz giriş, lütfen pozitif tam sayı giriniz.");
            }
        }

        static List<long> GenerateFibonacciSequence(int length)
        {
            var sequence = new List<long>();

            if (length >= 1) sequence.Add(0);
            if (length >= 2) sequence.Add(1);

            for (int i = 2; i < length; i++)
                sequence.Add(sequence[i - 1] + sequence[i - 2]);

            return sequence;
        }

        static double CalculateAverage(List<long> numbers)
        {
            long sum = 0;
            foreach (var num in numbers)
                sum += num;
            return (double)sum / numbers.Count;
        }
    }
}
