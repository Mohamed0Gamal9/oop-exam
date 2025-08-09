using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPExam
{
    public class Answer : ICloneable
    {
        private int _answerId;
        private string _answerText;

        public int AnswerId
        {
            get => _answerId;
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(AnswerId), "AnswerId must be positive.");
                _answerId = value;
            }
        }

        public string AnswerText
        {
            get => _answerText;
            set => _answerText = string.IsNullOrWhiteSpace(value) ? "N/A" : value.Trim();
        }

        public Answer() : this(1, "N/A") { }

        public Answer(int id, string text)
        {
            AnswerId = id;
            AnswerText = text;
        }

        public object Clone()
        {
            return new Answer(AnswerId, string.Copy(AnswerText));
        }

        public override string ToString() => $"{AnswerId}. {AnswerText}";
    }
}
