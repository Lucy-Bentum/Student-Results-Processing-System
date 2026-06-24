using System;

class StudentResultsProcessingSystem
{
    // Student data arrays
    static string[] names = new string[3];
    static string[] studentIDs = new string[3];
    static string[] programmes = new string[3];
    static string[] levels = new string[3];
    static double[,] scores = new double[3, 5];
    static bool dataEntered = false;

    static string[] courses = {
        "Programming with C#",
        "Database Systems",
        "Computer Networks",
        "Web Development",
        "Mathematics for Computing"
    };

    static void Main(string[] args)
    {
        int choice;

        do
        {
            Console.WriteLine("\n===== STUDENT RESULTS PROCESSING SYSTEM =====");
            Console.WriteLine("1. Enter Student Results");
            Console.WriteLine("2. View Student Report");
            Console.WriteLine("3. Exit");
            Console.Write("\nChoose an option: ");

            while (!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > 3)
            {
                Console.Write("Invalid option. Please enter 1, 2, or 3: ");
            }

            switch (choice)
            {
                case 1:
                    EnterStudentResults();
                    break;
                case 2:
                    ViewStudentReport();
                    break;
                case 3:
                    Console.WriteLine("\nThank you for using the Student Results Processing System.");
                    break;
            }

        } while (choice != 3);
    }

    static void EnterStudentResults()
    {
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"\n--- Enter details for Student {i + 1} ---");

            Console.Write("Enter full name: ");
            names[i] = Console.ReadLine() ?? "";

            Console.Write("Enter student ID: ");
            studentIDs[i] = Console.ReadLine() ?? "";

            Console.Write("Enter programme: ");
            programmes[i] = Console.ReadLine() ?? "";

            Console.Write("Enter level: ");
            levels[i] = Console.ReadLine() ?? "";

            Console.WriteLine();
            for (int j = 0; j < 5; j++)
            {
                double score;
                bool valid = false;

                do
                {
                    Console.Write($"Enter score for {courses[j]}: ");
                    if (double.TryParse(Console.ReadLine(), out score) && score >= 0 && score <= 100)
                    {
                        scores[i, j] = score;
                        valid = true;
                    }
                    else
                    {
                        Console.WriteLine("Invalid score. Score must be between 0 and 100.");
                    }
                } while (!valid);
            }
        }

        dataEntered = true;
        Console.WriteLine("\nAll student results entered successfully!");
    }

    static void ViewStudentReport()
    {
        if (!dataEntered)
        {
            Console.WriteLine("\nNo data found. Please enter student results first (Option 1).");
            return;
        }

        Console.WriteLine("\n===== STUDENT RESULTS REPORT =====");

        for (int i = 0; i < 3; i++)
        {
            double total = 0;

            for (int j = 0; j < 5; j++)
                total += scores[i, j];

            double average = total / 5;
            string grade = GetGrade(average);
            string status = average >= 50 ? "Passed" : "Failed";

            Console.WriteLine("\n------------------------------------------");
            Console.WriteLine($"Student Name : {names[i]}");
            Console.WriteLine($"Student ID   : {studentIDs[i]}");
            Console.WriteLine($"Programme    : {programmes[i]}");
            Console.WriteLine($"Level        : {levels[i]}");
            Console.WriteLine();

            for (int j = 0; j < 5; j++)
                Console.WriteLine($"  {courses[j],-35}: {scores[i, j]}");

            Console.WriteLine();
            Console.WriteLine($"  Total Score  : {total}");
            Console.WriteLine($"  Average Score: {average:F1}");
            Console.WriteLine($"  Grade        : {grade}");
            Console.WriteLine($"  Status       : {status}");
        }

        Console.WriteLine("\n------------------------------------------");
    }

    static string GetGrade(double average)
    {
        if (average >= 80) return "A";
        else if (average >= 70) return "B";
        else if (average >= 60) return "C";
        else if (average >= 50) return "D";
        else return "F";
    }
}