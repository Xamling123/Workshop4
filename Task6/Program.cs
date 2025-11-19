﻿using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter marks: ");
        string inputMarks = Console.ReadLine();

        Console.Write("Enter total: ");
        string inputTotal = Console.ReadLine();

        // TryParse Variables
        int marks;
        int total;

        // TryParse — converts string to int safely
        bool isMarksValid = int.TryParse(inputMarks, out marks);
        bool isTotalValid = int.TryParse(inputTotal, out total);

        if (!isMarksValid || !isTotalValid)
        {
            Console.WriteLine("Invalid input! Please enter valid integers.");
            return;
        }

        // Breakpoint 1
        double percentage = (double)marks / total * 100; //Operand marks set as double

        // Breakpoint 2
        Console.WriteLine("Percentage = " + percentage);
    }
}