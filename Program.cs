using System;

namespace StudentResultsProcessingSystem
{
    class Program
    {
        // Constants
        const int NUM_STUDENTS = 3;
        const int NUM_COURSES = 5;

        // Course names
        static string[] courseNames = new string[NUM_COURSES]
        {
            "Programming with C#",
            "Database Systems",
            "Computer Networks",
            "Web Development",
            "Mathematics for Computing"
        };

        // Student data arrays
        static string[] studentNames    = new string[NUM_STUDENTS];
        static string[] studentIDs      = new string[NUM_STUDENTS];
        static string[] programmes      = new string[NUM_STUDENTS];
        static string[] levels          = new string[NUM_STUDENTS];
        static double[,] scores         = new double[NUM_STUDENTS, NUM_COURSES];

        // Tracks whether student data has been entered
        static bool dataEntered = false;

        static void Main(string[] args)
        {
            int choice;

            do
            {
                Console.Clear();
                DisplayMenu();
                Console.Write("\nChoose an option: ");

                bool validChoice = int.TryParse(Console.ReadLine(), out choice);

                if (!validChoice || choice < 1 || choice > 3)
                {
                    Console.WriteLine("\nInvalid option. Please enter 1, 2, or 3.");
                    Console.WriteLine("Press Enter to continue...");
                    Console.ReadLine();
                    continue;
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

        // ─────────────────────────────────────────
        //  DISPLAY MENU
        // ─────────────────────────────────────────
        static void DisplayMenu()
        {
            Console.WriteLine("╔══════════════════════════════════════════════╗");
            Console.WriteLine("║    STUDENT RESULTS PROCESSING SYSTEM         ║");
            Console.WriteLine("╚══════════════════════════════════════════════╝");
            Console.WriteLine();
            Console.WriteLine("  1. Enter Student Results");
            Console.WriteLine("  2. View Student Report");
            Console.WriteLine("  3. Exit");
        }

        // ─────────────────────────────────────────
        //  OPTION 1: ENTER STUDENT RESULTS
        // ─────────────────────────────────────────
        static void EnterStudentResults()
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════════════╗");
            Console.WriteLine("║           ENTER STUDENT RESULTS              ║");
            Console.WriteLine("╚══════════════════════════════════════════════╝");

            for (int i = 0; i < NUM_STUDENTS; i++)
            {
                Console.WriteLine();
                Console.WriteLine($"  ── Enter details for Student {i + 1} ──");
                Console.WriteLine();

                Console.Write("  Enter full name     : ");
                studentNames[i] = Console.ReadLine();

                Console.Write("  Enter student ID    : ");
                studentIDs[i] = Console.ReadLine();

                Console.Write("  Enter programme     : ");
                programmes[i] = Console.ReadLine();

                Console.Write("  Enter level         : ");
                levels[i] = Console.ReadLine();

                Console.WriteLine();

                // Collect scores for each course
                for (int j = 0; j < NUM_COURSES; j++)
                {
                    scores[i, j] = GetValidScore($"  Enter score for {courseNames[j]}: ");
                }

                Console.WriteLine();
                Console.WriteLine($"  ✔  Details for Student {i + 1} saved successfully.");
            }

            dataEntered = true;

            Console.WriteLine();
            Console.WriteLine("  All student details entered. Press Enter to return to menu...");
            Console.ReadLine();
        }

        // ─────────────────────────────────────────
        //  SCORE VALIDATION HELPER
        // ─────────────────────────────────────────
        static double GetValidScore(string prompt)
        {
            double score;

            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                bool isNumber = double.TryParse(input, out score);

                if (!isNumber || score < 0 || score > 100)
                {
                    Console.WriteLine("  ⚠  Invalid score. Score must be between 0 and 100.");
                }
                else
                {
                    return score;
                }
            }
        }

        // ─────────────────────────────────────────
        //  OPTION 2: VIEW STUDENT REPORT
        // ─────────────────────────────────────────
        static void ViewStudentReport()
        {
            Console.Clear();

            if (!dataEntered)
            {
                Console.WriteLine("\n  ⚠  No data found. Please enter student results first (Option 1).");
                Console.WriteLine("\n  Press Enter to return to menu...");
                Console.ReadLine();
                return;
            }

            Console.WriteLine("╔══════════════════════════════════════════════╗");
            Console.WriteLine("║           STUDENT RESULTS REPORT             ║");
            Console.WriteLine("╚══════════════════════════════════════════════╝");

            int    bestStudentIndex   = 0;
            int    lowestStudentIndex = 0;
            double classTotal         = 0;

            for (int i = 0; i < NUM_STUDENTS; i++)
            {
                // ── Calculate totals ──
                double total = 0;
                for (int j = 0; j < NUM_COURSES; j++)
                {
                    total += scores[i, j];
                }

                double average = total / NUM_COURSES;
                string grade   = GetGrade(average);
                string status  = average >= 50 ? "Passed" : "Failed";

                classTotal += average;

                // Track best and lowest
                double bestAvg   = GetAverage(bestStudentIndex);
                double lowestAvg = GetAverage(lowestStudentIndex);

                if (average > bestAvg)   bestStudentIndex   = i;
                if (average < lowestAvg) lowestStudentIndex = i;

                // ── Print individual report ──
                Console.WriteLine();
                Console.WriteLine($"  Student Name : {studentNames[i]}");
                Console.WriteLine($"  Student ID   : {studentIDs[i]}");
                Console.WriteLine($"  Programme    : {programmes[i]}");
                Console.WriteLine($"  Level        : {levels[i]}");
                Console.WriteLine();

                for (int j = 0; j < NUM_COURSES; j++)
                {
                    Console.WriteLine($"  {courseNames[j],-35}: {scores[i, j],5:F1}");
                }

                Console.WriteLine();
                Console.WriteLine($"  {"Total Score",-35}: {total,5:F1}");
                Console.WriteLine($"  {"Average Score",-35}: {average,5:F1}");
                Console.WriteLine($"  {"Grade",-35}: {grade}");
                Console.WriteLine($"  {"Status",-35}: {status}");
                Console.WriteLine();
                Console.WriteLine("  ──────────────────────────────────────────────");
            }

            // ── Summary ──
            double classAverage = classTotal / NUM_STUDENTS;

            Console.WriteLine();
            Console.WriteLine("  ══════════════ CLASS SUMMARY ══════════════");
            Console.WriteLine($"  Class Average        : {classAverage:F2}");
            Console.WriteLine($"  Best Student         : {studentNames[bestStudentIndex]} ({GetAverage(bestStudentIndex):F2})");
            Console.WriteLine($"  Lowest Average       : {studentNames[lowestStudentIndex]} ({GetAverage(lowestStudentIndex):F2})");
            Console.WriteLine("  ════════════════════════════════════════════");

            Console.WriteLine();
            Console.WriteLine("  Press Enter to return to menu...");
            Console.ReadLine();
        }

        // ─────────────────────────────────────────
        //  GRADE HELPER
        // ─────────────────────────────────────────
        static string GetGrade(double average)
        {
            if (average >= 80) return "A";
            if (average >= 70) return "B";
            if (average >= 60) return "C";
            if (average >= 50) return "D";
            return "F";
        }

        // ─────────────────────────────────────────
        //  AVERAGE HELPER (for a given student index)
        // ─────────────────────────────────────────
        static double GetAverage(int studentIndex)
        {
            double total = 0;
            for (int j = 0; j < NUM_COURSES; j++)
            {
                total += scores[studentIndex, j];
            }
            return total / NUM_COURSES;
        }
    }
}