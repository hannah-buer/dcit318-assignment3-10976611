using System;
using System.Collections.Generic;
using System.IO;

namespace DCIT318Assignment3
{
    // Question 4: School Grading System

    // a. Student class
    public class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public int Score { get; set; }

        public Student(int id, string fullName, int score)
        {
            Id = id;
            FullName = fullName;
            Score = score;
        }

        public string GetGrade()
        {
            if (Score >= 80 && Score <= 100)
                return "A";
            else if (Score >= 70 && Score <= 79)
                return "B";
            else if (Score >= 60 && Score <= 69)
                return "C";
            else if (Score >= 50 && Score <= 59)
                return "D";
            else
                return "F";
        }

        public override string ToString()
        {
            return $"{FullName} (ID: {Id}): Score = {Score}, Grade = {GetGrade()}";
        }
    }

    // b. Custom exception for invalid score format
    public class InvalidScoreFormatException : Exception
    {
        public InvalidScoreFormatException(string message) : base(message) { }
    }

    // c. Custom exception for missing fields
    public class MissingFieldException : Exception
    {
        public MissingFieldException(string message) : base(message) { }
    }

    // d. StudentResultProcessor class
    public class StudentResultProcessor
    {
        public List<Student> ReadStudentsFromFile(string inputFilePath)
        {
            var students = new List<Student>();

            using (var reader = new StreamReader(inputFilePath))
            {
                string line;
                int lineNumber = 0;

                while ((line = reader.ReadLine()) != null)
                {
                    lineNumber++;
                    
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    try
                    {
                        var fields = line.Split(',');
                        
                        // Check if we have exactly 3 fields
                        if (fields.Length != 3)
                        {
                            throw new MissingFieldException($"Line {lineNumber}: Expected 3 fields but got {fields.Length}");
                        }

                        // Trim whitespace from fields
                        for (int i = 0; i < fields.Length; i++)
                        {
                            fields[i] = fields[i].Trim();
                        }

                        // Validate that fields are not empty
                        if (string.IsNullOrEmpty(fields[0]) || string.IsNullOrEmpty(fields[1]) || string.IsNullOrEmpty(fields[2]))
                        {
                            throw new MissingFieldException($"Line {lineNumber}: One or more fields are empty");
                        }

                        // Parse ID
                        if (!int.TryParse(fields[0], out int id))
                        {
                            throw new InvalidScoreFormatException($"Line {lineNumber}: Invalid ID format '{fields[0]}'");
                        }

                        string fullName = fields[1];

                        // Parse Score
                        if (!int.TryParse(fields[2], out int score))
                        {
                            throw new InvalidScoreFormatException($"Line {lineNumber}: Invalid score format '{fields[2]}'");
                        }

                        // Validate score range (optional)
                        if (score < 0 || score > 100)
                        {
                            throw new InvalidScoreFormatException($"Line {lineNumber}: Score {score} is out of valid range (0-100)");
                        }

                        students.Add(new Student(id, fullName, score));
                    }
                    catch (InvalidScoreFormatException)
                    {
                        throw; // Re-throw to be caught in Main
                    }
                    catch (MissingFieldException)
                    {
                        throw; // Re-throw to be caught in Main
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Line {lineNumber}: Unexpected error - {ex.Message}");
                    }
                }
            }

            return students;
        }

        public void WriteReportToFile(List<Student> students, string outputFilePath)
        {
            using (var writer = new StreamWriter(outputFilePath))
            {
                writer.WriteLine("STUDENT GRADE REPORT");
                writer.WriteLine("===================");
                writer.WriteLine();

                foreach (var student in students)
                {
                    writer.WriteLine(student.ToString());
                }

                writer.WriteLine();
                writer.WriteLine($"Total students processed: {students.Count}");
                writer.WriteLine($"Report generated on: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            }
        }
    }

    // Main class for School Grading System
    public class SchoolGradingProgram
    {
        public static void Main()
        {
            Console.WriteLine("=== QUESTION 4: School Grading System ===");
            Console.WriteLine();

            // Create sample input file for demonstration
            CreateSampleInputFile();

            var processor = new StudentResultProcessor();
            string inputFilePath = @"c:\Users\MILLS\Desktop\dcit318-assignment3-11074648\students_input.txt";
            string outputFilePath = @"c:\Users\MILLS\Desktop\dcit318-assignment3-11074648\grade_report.txt";

            try
            {
                Console.WriteLine("Reading students from file...");
                var students = processor.ReadStudentsFromFile(inputFilePath);
                
                Console.WriteLine($"Successfully read {students.Count} students.");
                Console.WriteLine();

                Console.WriteLine("Writing report to file...");
                processor.WriteReportToFile(students, outputFilePath);
                
                Console.WriteLine($"Grade report successfully written to: {outputFilePath}");
                Console.WriteLine();

                // Display the results on console as well
                Console.WriteLine("=== GRADE REPORT ===");
                foreach (var student in students)
                {
                    Console.WriteLine(student);
                }
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"File Error: {ex.Message}");
            }
            catch (InvalidScoreFormatException ex)
            {
                Console.WriteLine($"Score Format Error: {ex.Message}");
            }
            catch (MissingFieldException ex)
            {
                Console.WriteLine($"Missing Field Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected Error: {ex.Message}");
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        private static void CreateSampleInputFile()
        {
            string inputFilePath = @"c:\Users\MILLS\Desktop\dcit318-assignment3-11074648\students_input.txt";
            
            try
            {
                using (var writer = new StreamWriter(inputFilePath))
                {
                    writer.WriteLine("101,Alice Smith,84");
                    writer.WriteLine("102,Bob Johnson,76");
                    writer.WriteLine("103,Carol Williams,92");
                    writer.WriteLine("104,David Brown,68");
                    writer.WriteLine("105,Eva Davis,45");
                    writer.WriteLine("106,Frank Miller,88");
                    writer.WriteLine("107,Grace Wilson,73");
                }
                Console.WriteLine($"Sample input file created: {inputFilePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating sample file: {ex.Message}");
            }
        }
    }
}
