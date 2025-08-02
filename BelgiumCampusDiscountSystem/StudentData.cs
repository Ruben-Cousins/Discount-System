using System;
using System.Collections.Generic;
using System.Linq;

namespace BelgiumCampusDiscountSystem
{
    public static class StudentManager
    {
        public static Student CreateStudent()
        {
            Console.Clear();
            Console.WriteLine("=== CAPTURE STUDENT DETAILS ===");

            string fname = GetNonEmptyInput("Enter First Name: ");
            string lname = GetNonEmptyInput("Enter Last Name: ");
            bool isResidenceStudent = GetYesNoInput("Is the student a residence student? (Y/N): ");
            int yearsOnCampus = GetIntInput("Enter number of years on campus: ", 0, 20);
            decimal monthlyAllowance = GetDecimalInput("Enter monthly allowance (R): ", 0, 10000);
            double averageMark = GetDoubleInput("Enter average mark (%): ", 0, 100);

            return new Student(fname, lname, isResidenceStudent, yearsOnCampus, monthlyAllowance, averageMark);
        }

        public static void CheckDiscount(List<Student> students)
        {
            foreach (var s in students)
                s.CheckDiscount();

            Console.WriteLine("Discount qualifications updated.");
        }

        public static void ShowStudents(List<Student> students)
        {
            Console.Clear();
            Console.WriteLine("=== STUDENT QUALIFICATION STATUS ===");
            foreach (var s in students)
            {
                Console.WriteLine(s);
                Console.WriteLine("----------------------------------");
            }
        }

        public static void ShowStats(List<Student> students)
        {
            Console.Clear();
            int qualified = students.Count(s => s.QualifiesForDiscount);
            int notQualified = students.Count - qualified;

            Console.WriteLine("=== DISCOUNT STATS ===");
            Console.WriteLine($"Qualified: {qualified}");
            Console.WriteLine($"Not Qualified: {notQualified}");
        }

        // Helper input methods
        private static string GetNonEmptyInput(string prompt)
        {
            string input;
            do
            {
                Console.Write(prompt);
                input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                    Console.WriteLine("Input cannot be empty.");
            } while (string.IsNullOrWhiteSpace(input));
            return input;
        }

        private static bool GetYesNoInput(string prompt)
        {
            string input;
            do
            {
                Console.Write(prompt);
                input = Console.ReadLine().Trim().ToUpper();
            } while (input != "Y" && input != "N");

            return input == "Y";
        }

        private static int GetIntInput(string prompt, int min, int max)
        {
            int value;
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out value) && value >= min && value <= max)
                    break;
                Console.WriteLine($"Please enter a valid number between {min} and {max}.");
            }
            return value;
        }

        private static decimal GetDecimalInput(string prompt, decimal min, decimal max)
        {
            decimal value;
            while (true)
            {
                Console.Write(prompt);
                if (decimal.TryParse(Console.ReadLine(), out value) && value >= min && value <= max)
                    break;
                Console.WriteLine($"Enter a value between {min} and {max}.");
            }
            return value;
        }

        private static double GetDoubleInput(string prompt, double min, double max)
        {
            double value;
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse(Console.ReadLine(), out value) && value >= min && value <= max)
                    break;
                Console.WriteLine($"Enter a percentage between {min} and {max}.");
            }
            return value;
        }
    }
}
