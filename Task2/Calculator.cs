using System;

public class Calculator
{
    // Void method that prints welcome message
    public void PrintWelcome()
    {
        Console.WriteLine("Welcome to the Calculator");
    }

    // Method that adds two numbers
    public int Add(int num1, int num2)
    {
        return num1 + num2;
    }

    // Method that multiplies two numbers, with second as optional (default = 1)
    public int Multiply(int num1, int num2 = 1)
    {
        return num1 * num2;
    }
}