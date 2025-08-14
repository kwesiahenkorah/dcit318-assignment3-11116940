
using System;
using System.Collections.Generic;
using System.IO;

namespace Question4GradingSystem
{
    // (a) Student class
    public class Student
    {
        public int Id;
        public string FullName = string.Empty;
        public int Score;

        public string GetGrade()
        {
            if (Score >= 80 && Score <= 100) return "A";
            if (Score >= 70 && Score <= 79)  return "B";
            if (Score >= 60 && Score <= 69)  return "C";
            if (Score >= 50 && Score <= 59)  return "D";
            return "F";
        }
    }

    // (b) InvalidScoreFormatException
    public class InvalidScoreFormatException : Exception
    {
        public InvalidScoreFormatException(string message) : base(message) { }
    }

    // (c) MissingFieldException
    public class MissingFieldException : Exception
    {
        public MissingFieldException(string message) : base(message) { }
    }

    // (d) Processor
    public class StudentResultProcessor
    {
        public List<Student> ReadStudentsFromFile(string inputFilePath)
        {
            var students = new List<Student>();

            using var sr = new StreamReader(inputFilePath);
            string? line;
            int lineNo = 0;

            while ((line = sr.ReadLine()) is not null)
            {
                lineNo++;
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Split(',');
                if (parts.Length < 3)
                    throw new MissingFieldException($"Line {lineNo}: expected 3 fields (Id, FullName, Score). Got {parts.Length}.");

                // Trim parts
                var idStr = parts[0].Trim();
                var nameStr = parts[1].Trim();
                var scoreStr = parts[2].Trim();

                if (!int.TryParse(idStr, out var id))
                    throw new InvalidScoreFormatException($"Line {lineNo}: invalid Id format '{idStr}'.");

                if (!int.TryParse(scoreStr, out var score))
                    throw new InvalidScoreFormatException($"Line {lineNo}: invalid Score format '{scoreStr}'.");

                var student = new Student { Id = id, FullName = nameStr, Score = score };
                students.Add(student);
            }

            return students;
        }

        public void WriteReportToFile(List<Student> students, string outputFilePath)
        {
            using var sw = new StreamWriter(outputFilePath, false);
            foreach (var s in students)
            {
                sw.WriteLine($"{s.FullName} (ID: {s.Id}): Score = {s.Score}, Grade = {s.GetGrade()}");
            }
        }
    }

    public static class Program
    {
        public static void Main()
        {
            // We'll place sample input next to the executable working dir; for demo we use project folder
            var inputPath = "input.txt";
            var outputPath = "report.txt";

            try
            {
                var proc = new StudentResultProcessor();
                var students = proc.ReadStudentsFromFile(inputPath);
                proc.WriteReportToFile(students, outputPath);
                Console.WriteLine($"Report written to {outputPath}");
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Error: input file not found.");
            }
            catch (InvalidScoreFormatException ex)
            {
                Console.WriteLine($"Invalid score format: {ex.Message}");
            }
            catch (MissingFieldException ex)
            {
                Console.WriteLine($"Missing field: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
        }
    }
}
