using System;

public class Program
{
    public static void Main()
    {
        float EXCHANGE_RATE = 1.12f;

        Console.Write("Enter amount on euros:");
        float euros = float.Parse(Console.ReadLine());
        float dollar = euros * EXCHANGE_RATE;
        Console.WriteLine("Amount in dollars: {0}", dollar);
    }
}