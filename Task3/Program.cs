﻿using System;

class Program
{
    static void Main(string[] args)
    {
        // Create an object of ParameterDemo
        ParameterDemo demo = new ParameterDemo();

        // Using ref parameter
        int myNumber = 5;
        Console.WriteLine("Original Number: " + myNumber);
        demo.Increase(ref myNumber); // pass using ref
        Console.WriteLine("After Increase: " + myNumber);

        // Using out parameter
        demo.GetFullName(out string fullName); // pass using out
        Console.WriteLine("Full Name: " + fullName);

        // Using params parameter
        int total = demo.SumAll(1, 2, 3, 4, 5); // pass multiple numbers
        Console.WriteLine("Sum of all numbers: " + total);

        Console.ReadLine();
    }
}