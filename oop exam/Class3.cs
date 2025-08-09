using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPExam
{
    public class MCQQuestion : Question
    {
        public MCQQuestion() : base() { }
        public MCQQuestion(string header, string body, double mark) : base(header, body, mark) { }

        public override void DisplayQuestion()
        {
            System.Console.WriteLine(ToString());
            if (Answers.Count == 0)
            {
                System.Console.WriteLine("   No options available.");
                return;
            }
            for (int i = 0; i < Answers.Count; i++)
            {
                System.Console.WriteLine($"   {Answers[i]}");
            }
        }
    }
}
