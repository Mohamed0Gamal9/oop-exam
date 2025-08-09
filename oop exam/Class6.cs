using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPExam
{
    public class PracticalExam : Exam
    {
        public PracticalExam() : base() { }
        public PracticalExam(TimeSpan time) : base(time) { }

        public override void ShowExam()
        {
            Console.WriteLine("\n--- Practical Exam ---\n");
            var userAnswers = new Dictionary<Question, int>();

            for (int i = 0; i < Questions.Count; i++)
            {
                var q = Questions[i];
                q.DisplayQuestion();
                Console.Write("Enter AnswerId: ");
                int aid;
                if (int.TryParse(Console.ReadLine(), out aid))
                    userAnswers[q] = aid;
                else
                    userAnswers[q] = -1;

                Console.WriteLine();
            }

            Console.WriteLine("\n--- End of Practical Exam ---");
            Console.WriteLine("Correct Answers:");
            for (int i = 0; i < Questions.Count; i++)
            {
                var q = Questions[i];
                Console.WriteLine(q);

                Answer right = null;
                for (int j = 0; j < q.Answers.Count; j++)
                {
                    if (q.Answers[j].AnswerId == q.RightAnswerId)
                    {
                        right = q.Answers[j];
                        break;
                    }
                }

                Console.WriteLine(" Right: " + (right != null ? right.ToString() : "N/A"));

                if (userAnswers.ContainsKey(q))
                {
                    Answer userAns = null;
                    for (int j = 0; j < q.Answers.Count; j++)
                    {
                        if (q.Answers[j].AnswerId == userAnswers[q])
                        {
                            userAns = q.Answers[j];
                            break;
                        }
                    }
                    Console.WriteLine(" Your Answer: " + (userAns != null ? userAns.ToString() : "No Answer / Invalid"));
                }
                Console.WriteLine();
            }
        }
    }
}
