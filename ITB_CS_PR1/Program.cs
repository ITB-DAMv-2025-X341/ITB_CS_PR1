using System;

public class Program
{
    public static void Main()
    {
        Console.Write("Enter temperature in Celsius: ");
        float celsius = float.Parse(Console.ReadLine());
        float kelvin = celsius + 273.15f;
        Console.WriteLine("Temperature on Kelvin: {0}",kelvin); 
    }
}