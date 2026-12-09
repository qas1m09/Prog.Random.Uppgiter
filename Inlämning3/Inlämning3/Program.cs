using System;

class Program
{
    static void Main()
    {
        Random slump = new Random();

        Console.Write("Hur många dagar?");
        int antal = int.Parse(Console.ReadLine());

        double summa = 0;

        for (int i = 1; i <= antal; i++)
        {
            int temperatur = slump.Next(-20, 41);

            Console.WriteLine("Dag " + i + ": " + temperatur + " grader celsius");

            summa = summa + temperatur;
        }

        Console.WriteLine("Medeltemperaturen är: " + (summa / antal));
    }
}