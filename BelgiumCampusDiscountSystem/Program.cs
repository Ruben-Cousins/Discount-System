using System;
using System.Collections.Generic;

namespace BelgiumCampusDiscountSystem
{
    class Program
    {
        enum Menu
        {
            Capture_Details = 1,
            Check_Discount_Qualification,
            Show_Qualification_Status,
            Show_Qualification_Stats,
            Exit
        }

        static void Main(string[] args)
        {
            List<Student> students = new List<Student>();
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("==== BELGIUM CAMPUS DISCOUNT SYSTEM ====");
                foreach (Menu option in Enum.GetValues(typeof(Menu)))
                {
                    Console.WriteLine($"{(int)option}. {option.ToString().Replace('_', ' ')}");
                }

                Console.Write("\nChoose an option: ");
                if (int.TryParse(Console.ReadLine(), out int choice) && Enum.IsDefined(typeof(Menu), choice))
                {
                    Menu selected = (Menu)choice;
                    switch (selected)
                    {
                        case Menu.Capture_Details:
                            bool addMore = true;

                            while (addMore)
                            {
                                try
                                {
                                    students.Add(StudentManager.CreateStudent());
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"Error: {ex.Message}");
                                }

                                Console.Write("Would you like to add another student? (Y/N): ");
                                string response = Console.ReadLine().Trim().ToUpper();

                                addMore = (response == "Y" || response == "Yes");
                            }
                            break;

                        case Menu.Check_Discount_Qualification:
                            StudentManager.CheckDiscount(students);
                            break;

                        case Menu.Show_Qualification_Status:
                            StudentManager.ShowStudents(students);
                            break;

                        case Menu.Show_Qualification_Stats:
                            StudentManager.ShowStats(students);
                            break;

                        case Menu.Exit:
                            running = false;
                            break;
                    }

                    Console.WriteLine("\nPress any key to return to menu...");
                    Console.ReadKey();
                }
                else
                {
                    Console.WriteLine("Invalid selection. Try again.");
                    Console.ReadKey();
                }
            }
        }
    }
}
