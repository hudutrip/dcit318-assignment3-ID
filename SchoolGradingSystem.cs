using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

// a. Create a Student Class
public class Student
{
    public int Id { get; }
    public string FullName { get; }
    public int Score { get; }

    public Student(int id, string fullName, int score)
    {
        Id = id;
        FullName = fullName;
        Score = score;
    }

    public string GetGrade()
    {
        if (Score >= 80 && Score <= 100) return "A";
        if (Score >= 70 && Score <= 79) return "B";
        if (Score >= 60 && Score <= 69) return "C";
        if (Score >= 50 && Score <= 59) return "D";
        return "F"; // Below 50
    }

    public override string ToString()
    {
        return $"ID: {Id}, Name: {FullName}, Score: {Score}, Grade: {GetGrade()}";
    }
}

// b. Define Two Custom Exception Classes
public class InvalidScoreFormatException : Exception
{
    public InvalidScoreFormatException(string message) : base(message) { }
}

public class MissingFieldException : Exception
{
    public MissingFieldException(string message) : base(message) { }
}

// d. Create a StudentResultProcessor Class
public class StudentResultProcessor
{
    public List<Student> ReadStudentsFromFile(string inputFilePath)
    {
        List<Student> students = new List<Student>();
        int lineNumber = 0;

        using (StreamReader sr = new StreamReader(inputFilePath))
        {
            string? line;
            while ((line = sr.ReadLine()) != null)
            {
                lineNumber++;
                try
                {
                    string[] parts = line.Split(',');

                    // Validate the number of fields
                    if (parts.Length != 3)
                    {
                        throw new MissingFieldException($"Line {lineNumber}: Expected 3 fields (ID, Name, Score), but found {parts.Length}. Line: '{line}'");
                    }

                    // Trim whitespace from each part
                    string idStr = parts[0].Trim();
                    string fullName = parts[1].Trim();
                    string scoreStr = parts[2].Trim();

                    // Try converting the score to an integer.
                    if (!int.TryParse(idStr, out int id))
                    {
                        throw new InvalidCastException($"Line {lineNumber}: Could not parse Student ID '{idStr}' as an integer.");
                    }

                    if (!int.TryParse(scoreStr, out int score))
                    {
                        // If parsing fails, throw InvalidScoreFormatException.
                        throw new InvalidScoreFormatException($"Line {lineNumber}: Could not parse score '{scoreStr}' as an integer.");
                    }

                    // Basic validation for score range (optional, but good practice)
                    if (score < 0 || score > 100)
                    {
                        Console.WriteLine($"Warning: Line {lineNumber}: Score {score} is out of typical range (0-100). Processing anyway.");
                    }

                    // Store each valid student
                    students.Add(new Student(id, fullName, score));
                }
                catch (InvalidScoreFormatException ex)
                {
                    Console.WriteLine($"Data Error: {ex.Message}");
                }
                catch (MissingFieldException ex)
                {
                    Console.WriteLine($"Data Error: {ex.Message}");
                }
                catch (InvalidCastException ex) // Catch for ID parsing error
                {
                    Console.WriteLine($"Data Error: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Unexpected Error on Line {lineNumber}: {ex.Message}. Line: '{line}'");
                }
            }
        }
        return students;
    }

    public void WriteReportToFile(List<Student> students, string outputFilePath)
    {
        using (StreamWriter sw = new StreamWriter(outputFilePath))
        {
            sw.WriteLine("--- Student Grade Report ---");
            sw.WriteLine("----------------------------");
            foreach (var student in students.OrderBy(s => s.Id)) // Order by ID for neatness
            {
                // Write a formatted summary
                sw.WriteLine($"{student.FullName} (ID: {student.Id}): Score = {student.Score}, Grade = {student.GetGrade()}");
            }
            sw.WriteLine("----------------------------");
            sw.WriteLine($"Report generated on: {DateTime.Now}");
        }
        Console.WriteLine($"Report successfully written to: {outputFilePath}");
    }
}

// Main application entry point
public class Question4
{
    public static void Main(string[] args)
    {
        Console.WriteLine("--- Running School Grading System (Question 4) ---");

        string inputFileName = "student_data.txt";
        string outputFileName = "grade_report.txt";

        // Create a dummy input file for testing
        CreateDummyInputFile(inputFileName);

        StudentResultProcessor processor = new StudentResultProcessor();
        List<Student> students = new List<Student>();

        // Wrap the entire process in a try-catch block.
        try
        {
            // Call ReadStudentsFromFile(...)
            students = processor.ReadStudentsFromFile(inputFileName);
            Console.WriteLine($"\nSuccessfully read {students.Count} valid student records from '{inputFileName}'.");

            if (students.Any())
            {
                // Call WriteReportToFile(...)
                processor.WriteReportToFile(students, outputFileName);
            }
            else
            {
                Console.WriteLine("No valid student records to write to report.");
            }
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine($"Error: Input file not found. {ex.Message}");
        }
        catch (InvalidScoreFormatException ex) // This specific catch might be redundant if caught in ReadStudentsFromFile
        {
            Console.WriteLine($"Application Error: {ex.Message}");
        }
        catch (MissingFieldException ex) // This specific catch might be redundant if caught in ReadStudentsFromFile
        {
            Console.WriteLine($"Application Error: {ex.Message}");
        }
        catch (Exception ex) // For any other unforeseen errors
        {
            Console.WriteLine($"An unexpected application error occurred: {ex.Message}");
        }

        Console.WriteLine("--- End of School Grading System (Question 4) ---\n");
    }

    // Helper method to create a dummy input file for testing
    private static void CreateDummyInputFile(string fileName)
    {
        Console.WriteLine($"Creating dummy input file: {fileName}");
        string[] lines = new string[]
        {
            "101,Hudu Suleman,85",
            "102,Suleman Huda,72",
            "103,Ali Suleman,68",
            "104,Saida Sully,49",
            "105,Ben Yaw,91",
            "106,IVY Blue,abc", // Invalid score format
            "107,Hanifa Samide",    // Missing field
            "108,Sahada Ishaq,55",
            "109,Invalid Score,105", // Score out of range
            "110,Another Missing" // Missing field
        };

        try
        {
            File.WriteAllLines(fileName, lines);
            Console.WriteLine("Dummy input file created successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating dummy input file: {ex.Message}");
        }
    }
}