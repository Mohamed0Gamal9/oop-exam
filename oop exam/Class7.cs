using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPExam
{
    public class FinalExam : Exam
    {
        public FinalExam() : base() { }
        public FinalExam(TimeSpan time) : base(time) { }

        public override void ShowExam()
        {
            Console.Clear();
            Console.WriteLine("--- Starting Final Exam ---\n");

            double totalMarks = 0;
            for (int i = 0; i < Questions.Count; i++)
                totalMarks += Questions[i].Mark;

            double obtained = 0.0;
            Stopwatch sw = Stopwatch.StartNew();

            for (int i = 0; i < Questions.Count; i++)
            {
                var q = Questions[i];
                q.DisplayQuestion();

                Console.Write("Enter AnswerId: ");
                int aid;
                if (int.TryParse(Console.ReadLine(), out aid))
                {
                    if (aid == q.RightAnswerId)
                    {
                        Console.WriteLine(" Correct!");
                        obtained += q.Mark;
                    }
                    else
                    {
                        Console.WriteLine(" Wrong!");
                        
                        Answer correct = null;
                        for (int j = 0; j < q.Answers.Count; j++)
                        {
                            if (q.Answers[j].AnswerId == q.RightAnswerId)
                            {
                                correct = q.Answers[j];
                                break;
                            }
                        }
                        Console.WriteLine("Right Answer: " + (correct != null ? correct.ToString() : "N/A"));
                    }
                }
                else
                {
                    Console.WriteLine(" Invalid input!");
                }
                Console.WriteLine();
            }

            sw.Stop();
            Console.WriteLine($"Grade: {obtained} from {totalMarks}");
            Console.WriteLine($"Time Taken: {sw.Elapsed.Minutes} min {sw.Elapsed.Seconds} sec");
        }
    }
}
