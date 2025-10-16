using System;

public class Program
{
    public static void Main()
    {
        Console.Write("Enter the firts integer: ");
        int num1 = Int32.Parse(Console.ReadLine());
        Console.Write("Enter the second integer: ");
        int num2 = Int32.Parse(Console.ReadLine());
        int sum = num1 + num2;
        Console.WriteLine("The sum is: {0}", sum);
    }
}