using System;
using System.Collections.Generic;

namespace Inlämning4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random slump = new Random();

            List<int> nummer = new List<int>();

            Console.WriteLine("Hur många lotter ska dras?");
            int antal = int.Parse(Console.ReadLine());

            while (nummer.Count < antal)
            {
                int Nyttnummer = slump.Next(1, 1001);
                if (!nummer.Contains(Nyttnummer))
                {
                    nummer.Add(Nyttnummer);
                    Console.WriteLine(Nyttnummer);
                }
            }
        }
    }
}
