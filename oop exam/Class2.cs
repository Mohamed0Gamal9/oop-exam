using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPExam
{
    public abstract class Question : ICloneable, IComparable<Question>
    {
        private string _header;
        private string _body;
        private double _mark;

        public string Header
        {
            get => _header;
            set => _header = string.IsNullOrWhiteSpace(value) ? "Untitled Question" : value.Trim();
        }

        public string Body
        {
            get => _body;
            set => _body = string.IsNullOrWhiteSpace(value) ? "No description" : value.Trim();
        }

        public double Mark
        {
            get => _mark;
            set
            {
                if (value <= 0) throw new ArgumentOutOfRangeException(nameof(Mark), "Mark must be positive.");
                _mark = value;
            }
        }

        public List<Answer> Answers { get; private set; }
        public int RightAnswerId { get; set; }

        protected Question() : this("Untitled Question", "No description", 1.0) { }

        protected Question(string header, string body, double mark)
        {
            Header = header;
            Body = body;
            Mark = mark;
            Answers = new List<Answer>();
        }

        public abstract void DisplayQuestion();

        public object Clone()
        {
            var clone = (Question)MemberwiseClone();
            clone.Answers = new List<Answer>();
            for (int i = 0; i < Answers.Count; i++)
            {
                clone.Answers.Add((Answer)Answers[i].Clone());
            }
            return clone;
        }

        public int CompareTo(Question other)
        {
            if (other == null) return 1;
            return Mark.CompareTo(other.Mark);
        }

        public override string ToString()
        {
            return $"{Header}: {Body} (Mark: {Mark})";
        }
    }
}
