using System;

namespace DCIT318Assignment3
{
    /// <summary>
    /// Main program to run all DCIT 318 Assignment 3 questions
    /// </summary>
    public class MainProgram
    {
        public static void Main()
        {
            Console.WriteLine("╔══════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    DCIT 318 - PROGRAMMING II                        ║");
            Console.WriteLine("║                       ASSIGNMENT 3                                  ║");
            Console.WriteLine("║                    Student ID: 11074648                             ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════════════╝");
            Console.WriteLine();

            while (true)
            {
                ShowMenu();
                string choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1":
                        RunQuestion1();
                        break;
                    case "2":
                        RunQuestion2();
                        break;
                    case "3":
                        RunQuestion3();
                        break;
                    case "4":
                        RunQuestion4();
                        break;
                    case "5":
                        RunQuestion5();
                        break;
                    case "6":
                        RunAllQuestions();
                        break;
                    case "0":
                        Console.WriteLine("Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }

                Console.WriteLine("\nPress any key to return to menu...");
                Console.ReadKey();
                Console.Clear();
            }
        }

        private static void ShowMenu()
        {
            Console.WriteLine("╔══════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                           MAIN MENU                                 ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════════════════╣");
            Console.WriteLine("║  1. Question 1 - Finance Management System                          ║");
            Console.WriteLine("║  2. Question 2 - Healthcare System                                  ║");
            Console.WriteLine("║  3. Question 3 - Warehouse Inventory Management System             ║");
            Console.WriteLine("║  4. Question 4 - School Grading System                             ║");
            Console.WriteLine("║  5. Question 5 - Inventory Records System                          ║");
            Console.WriteLine("║  6. Run All Questions                                               ║");
            Console.WriteLine("║  0. Exit                                                            ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════════════╝");
            Console.Write("\nEnter your choice (0-6): ");
        }

        private static void RunQuestion1()
        {
            Console.Clear();
            FinanceManagementProgram.Main();
        }

        private static void RunQuestion2()
        {
            Console.Clear();
            HealthcareProgram.Main();
        }

        private static void RunQuestion3()
        {
            Console.Clear();
            WarehouseInventoryProgram.Main();
        }

        private static void RunQuestion4()
        {
            Console.Clear();
            SchoolGradingProgram.Main();
        }

        private static void RunQuestion5()
        {
            Console.Clear();
            InventoryRecordsProgram.Main();
        }

        private static void RunAllQuestions()
        {
            Console.Clear();
            Console.WriteLine("Running all questions in sequence...\n");

            Console.WriteLine("Starting Question 1...");
            RunQuestion1();
            Console.WriteLine("\n" + new string('=', 80) + "\n");

            Console.WriteLine("Starting Question 2...");
            RunQuestion2();
            Console.WriteLine("\n" + new string('=', 80) + "\n");

            Console.WriteLine("Starting Question 3...");
            RunQuestion3();
            Console.WriteLine("\n" + new string('=', 80) + "\n");

            Console.WriteLine("Starting Question 4...");
            RunQuestion4();
            Console.WriteLine("\n" + new string('=', 80) + "\n");

            Console.WriteLine("Starting Question 5...");
            RunQuestion5();

            Console.WriteLine("\n" + new string('=', 80));
            Console.WriteLine("All questions completed!");
        }
    }
}
