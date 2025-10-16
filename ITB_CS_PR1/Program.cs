using System;

public class Program
{
    public static void Main()
    {
        Console.Write("Enter the width of the rectangle: ");
        float width = float.Parse(Console.ReadLine());
        Console.Write("Enter the height of the rectangle: ");
        float height = float.Parse(Console.ReadLine());
        float area = width * height;
        Console.WriteLine("The area of the rectangle is: {0}", area);
    }
}