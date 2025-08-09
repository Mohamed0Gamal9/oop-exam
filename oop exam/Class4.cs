using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPExam
{
    public class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion() : base() { }
        public TrueFalseQuestion(string header, string body, double mark) : base(header, body, mark) { }

        public override void DisplayQuestion()
        {
            System.Console.WriteLine(ToString());
            for (int i = 0; i < Answers.Count; i++)
            {
                System.Console.WriteLine($"   {Answers[i]}");
            }
        }
    }
}
