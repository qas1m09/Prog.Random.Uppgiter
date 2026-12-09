using System;

namespace InlämningRandom
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random slump = new Random();

            Console.WriteLine("Hur många spelare deltar?");
            int antal = int.Parse(Console.ReadLine());

            int högstaTal = -1;
            int vinnare = 0;

            for (int i = 1; i <= antal; i++)
            {
                int poäng = slump.Next(1, 101);
                Console.WriteLine("Spelare " + i + " fick " + poäng);

                if (poäng > högstaTal)
                {
                    högstaTal = poäng;
                    vinnare = i;
                }
            }
            Console.WriteLine("Vinnare är spelare " + vinnare);
        }
    }
}
