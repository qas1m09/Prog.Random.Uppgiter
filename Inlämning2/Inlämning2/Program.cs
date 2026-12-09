using System;

class Program
{
    static void Main()
    {
        Random slump = new Random();

        string[] färger = { "Röd", "Blå", "Grön", "Gul",
        "Svart", "Vit", "Rosa", "Lila", "Orange", "Brun" };

        Console.Write("Hur många färger vill du slumpa? Du får max välja 10: ");
        int antal = int.Parse(Console.ReadLine());

        for (int i = 0; i < antal; i++)
        {
            int nummer = slump.Next(0, 10);

            Console.WriteLine(färger[nummer]);
        }
    }
}