using System;
namespace OOPExam
{
    class Program
    {
        static void Main()
        {
            try
            {
                Console.Write("Enter Subject Id: ");
                int sid = ReadPositiveInt(1);

                Console.Write("Enter Subject Name: ");
                string sname = ReadNonEmptyString("Untitled Subject");

                var subject = new Subject(sid, sname);

                Console.WriteLine("Please Enter the type of Exam (1 for Practical | 2 for Final):");
                int examType = ReadIntChoice(new int[] { 1, 2 }, 1);

                Console.Write("Enter exam duration in minutes (e.g. 60): ");
                int minutes = ReadPositiveInt(60);

                subject.CreateExam(examType, TimeSpan.FromMinutes(minutes));

                Console.Write("How many questions do you want to add? ");
                int qCount = ReadPositiveInt(1);

                for (int i = 0; i < qCount; i++)
                {
                    Console.WriteLine($"\nAdding Question #{i + 1}");
                    int qType;
                    if (examType == 1) 
                    {
                        Console.WriteLine("Practical Exam: Only MCQ questions allowed.");
                        qType = 1;
                    }
                    else 
                    {
                        Console.WriteLine("Please Enter the Type of Question (1 for MCQ | 2 For True | False):");
                        qType = ReadIntChoice(new int[] { 1, 2 }, 1);
                    }


                    Console.Write("Header: ");
                    string header = ReadNonEmptyString($"Q{i + 1}");

                    Console.Write("Body: ");
                    string body = ReadNonEmptyString("No description");

                    Console.Write("Mark for this question (e.g. 1): ");
                    double mark = ReadPositiveDouble(1.0);

                    Question q = qType == 1
                        ? new MCQQuestion(header, body, mark)
                        : new TrueFalseQuestion(header, body, mark);

                    if (qType == 1)
                    {
                        Console.Write("Number of options: ");
                        int count = Math.Max(2, ReadPositiveInt(4));

                        for (int a = 0; a < count; a++)
                        {
                            Console.Write($"Option {a + 1} text: ");
                            string atxt = ReadNonEmptyString($"Option{a + 1}");
                            q.Answers.Add(new Answer(a + 1, atxt));
                        }

                        Console.Write($"Enter Right AnswerId (1 to {count}): ");
                        q.RightAnswerId = ReadIntInRange(1, count, 1);
                    }
                    else
                    {
                        q.Answers.Add(new Answer(1, "True"));
                        q.Answers.Add(new Answer(2, "False"));
                        Console.Write("Enter Right AnswerId (1 for True, 2 for False): ");
                        q.RightAnswerId = ReadIntChoice(new int[] { 1, 2 }, 1);
                    }

                    subject.ExamOfSubject.AddQuestion(q);
                }


                subject.ExamOfSubject.ShowExam();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }

            Console.WriteLine("\nPress Enter to exit...");
            Console.ReadLine();
        }

        
        private static int ReadPositiveInt(int defaultValue)
        {
            while (true)
            {
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input)) return defaultValue;
                int val;
                if (int.TryParse(input, out val) && val > 0) return val;
                Console.Write("Invalid input, enter a positive integer: ");
            }
        }

        private static double ReadPositiveDouble(double defaultValue)
        {
            while (true)
            {
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input)) return defaultValue;
                double val;
                if (double.TryParse(input, out val) && val > 0) return val;
                Console.Write("Invalid input, enter a positive number: ");
            }
        }

        private static string ReadNonEmptyString(string defaultValue)
        {
            string input = Console.ReadLine();
            return string.IsNullOrWhiteSpace(input) ? defaultValue : input.Trim();
        }

        private static int ReadIntChoice(int[] allowed, int defaultValue)
        {
            while (true)
            {
                string s = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(s)) return defaultValue;
                int v;
                if (int.TryParse(s, out v))
                {
                    for (int i = 0; i < allowed.Length; i++)
                    {
                        if (allowed[i] == v) return v;
                    }
                }
                Console.Write("Invalid choice - try again: ");
            }
        }

        private static int ReadIntInRange(int min, int max, int defaultValue)
        {
            while (true)
            {
                string s = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(s)) return defaultValue;
                int v;
                if (int.TryParse(s, out v) && v >= min && v <= max) return v;
                Console.Write($"Invalid choice - enter between {min} and {max}: ");
            }
        }
    }
}