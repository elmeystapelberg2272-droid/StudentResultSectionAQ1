using System;
//Elmey Nicolene Stapelberg
// Software Design & Testing with C# 
//SDT621
//Formative Assessment 1 
// Section A 
//Question 1
namespace StudentResultSectionAQ1
{
    class Program
    {
        static void Main(string[] args)
        {
            // Application Header
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("   STUDENT RESULT MANAGEMENT SYSTEM     ");
            Console.WriteLine("========================================");
            Console.ResetColor();

            // Capture Students Details
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write("Enter Student Full Name: ");
            Console.ResetColor();
            string studentsName = Console.ReadLine();

            double totalMarks = 0;
            int numberOfSubjects = 3;

            // Loop to capture 3 marks as required 
            for (int i = 1; i <= numberOfSubjects; i++)
            {
                bool isValid = false;
                while (!isValid)
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.Write($"Enter Mark for Subject {i} (0-100): ");
                    Console.ResetColor();

                    string input = Console.ReadLine();

                    if (double.TryParse(input, out double mark) && mark >= 0 && mark <= 100)
                    {
                        totalMarks += mark;
                        isValid = true;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid input. Please enter a numeric value between 0 and 100.");
                        Console.ResetColor();
                    }
                }
            }

            // Calculations
            double averageMark = totalMarks / numberOfSubjects;
            string passStatus = (averageMark >= 50) ? "PASS" : "FAIL";

            // Final Report Output Result
            Console.WriteLine("\n----------------------------------------");
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("           OFFICIAL REPORT             ");
            Console.ResetColor();
            Console.WriteLine("----------------------------------------");

            Console.WriteLine($"Student Name:   {studentsName}");
            Console.WriteLine($"Total Marks:    {totalMarks}");
            Console.WriteLine($"Average:        {averageMark:F2}%");

            // Logic to apply Red or Blue based on performance
            if (passStatus == "PASS")
            {
                Console.ForegroundColor = ConsoleColor.Blue;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
            }
            Console.WriteLine($"Status:         {passStatus}");
            Console.ResetColor();

            Console.WriteLine($"Date Issued:    {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            Console.WriteLine("----------------------------------------");

            Console.WriteLine("\nPress any key to close the application...");
            Console.ReadKey();
        }
    }
}