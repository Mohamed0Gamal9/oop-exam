using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPExam
{
    public abstract class Exam
    {
        private TimeSpan _timeOfExam;

        public TimeSpan TimeOfExam
        {
            get => _timeOfExam;
            set
            {
                if (value.TotalMinutes <= 0)
                    throw new ArgumentOutOfRangeException(nameof(TimeOfExam), "Exam time must be positive minutes.");
                _timeOfExam = value;
            }
        }

        public List<Question> Questions { get; private set; }
        public int NumberOfQuestions => Questions.Count;

        protected Exam()
        {
            Questions = new List<Question>();
            TimeOfExam = TimeSpan.FromMinutes(30);
        }

        protected Exam(TimeSpan time) : this()
        {
            TimeOfExam = time;
        }

        public abstract void ShowExam();

        public void AddQuestion(Question q)
        {
            if (q == null) throw new ArgumentNullException(nameof(q), "Question cannot be null.");
            Questions.Add(q);
        }
    }
}
