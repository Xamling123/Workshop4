﻿using System;

class Program
{
    static void Main(string[] args)
    {
        //DAY TYPE LOGIC 
        Console.Write("Enter a day: ");
        string inputDay = Console.ReadLine();

        // Convert to lower for comparison
        string day = inputDay.ToLower();

        DayType dayType;

        if (day == "friday" || day == "saturday")
        {
            dayType = DayType.Weekend;
        }
        else
        {
            dayType = DayType.Weekday;
        }

        Console.WriteLine($"It is: {dayType}");



        //BOOK RECORD LOGIC 

        // First book object
        Book book1 = new Book("C# Basics", "Nikesh Shakya", 599.99);

        // Using 'with' expression to create a new object with changes
        Book book2 = book1 with { Title = "Advanced C#", Price = 899.99 };

        // Print first book object
        Console.WriteLine("\nFirst Book:");
        Console.WriteLine($"Title: {book1.Title}, Author: {book1.Author}, Price: {book1.Price}");

        // Deconstruct second book
        var (title2, author2, price2) = book2;

        Console.WriteLine("\nSecond Book (Deconstructed):");
        Console.WriteLine($"Title: {title2}");
        Console.WriteLine($"Author: {author2}");
        Console.WriteLine($"Price: {price2}");
    }
}