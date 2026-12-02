using System;

class Program

{
    static void Main(string[] args)
    {
        Assignment assignment1 = new Assignment("Samuel Bennett", "Multiplication");
        Console.WriteLine(assignment1.GetSummary());

        MathAssignment math1 = new MathAssignment("Roberto Rodriguez", "Fractions", "Section 7.3", "Problem 8-19");
        Console.WriteLine(math1.GetHomeWorkList());

        WrittingAssignment writting1 = new WrittingAssignment("Mary Waters", "European History", "The Causes odf World War II by Mary Waters");
        Console.WriteLine(writting1.GetWrittingInformation());
    }
}