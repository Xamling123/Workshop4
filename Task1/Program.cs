﻿class Program
{
    static void Main(string[] args)
    {
        Student student1 = new Student { Name = "ALon", Age = 25, Course = "BIT" };
        Student student2 = new Student { Name = "Rakesh", Age = 25, Course = "BBA" };

        Console.WriteLine("Student 1: " + student1.Name + ", Age: " + student1.Age + ", Course: " + student1.Course);
        Console.WriteLine("Student 2: " + student2.Name + ", Age: " + student2.Age + ", Course: " + student2.Course);

        Console.WriteLine("School: " + Student.School);

        Console.ReadLine();
    }
}