using System;

public class Program
{
    public static void Main()
    {
        Console.Write("Enter the first number: ");
        float num1 = float.Parse(Console.ReadLine());
        Console.Write("Enter the second number: ");
        float num2 = float.Parse(Console.ReadLine());
        Console.Write("Enter the third number: ");
        float num3 = float.Parse(Console.ReadLine());
        float average = (num1 + num2 + num3) / 3;
        Console.WriteLine("The average is: {0}", average);

    }
}