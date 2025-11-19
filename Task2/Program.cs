﻿using System;

class Program
{
    static void Main(string[] args)
    {
        // Create an object of Calculator
        Calculator calc = new Calculator();

        // Calling PrintWelcome
        calc.PrintWelcome();

        // Calling Add method
        int sum = calc.Add(30, 20);
        Console.WriteLine("Sum: " + sum);

        // Calling Multiply method with two arguments
        int product1 = calc.Multiply(7, 4);
        Console.WriteLine("Product (7 * 4): " + product1);

        // Calling Multiply method with one argument (uses default value for second)
        int product2 = calc.Multiply(7);
        Console.WriteLine("Product (7 * default 1): " + product2);

        Console.ReadLine();
    }
}