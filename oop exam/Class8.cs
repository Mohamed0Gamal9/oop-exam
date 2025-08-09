using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPExam
{
    public class Subject
    {
        private string _subjectName;

        public int SubjectId { get; set; }
        public string SubjectName
        {
            get => _subjectName;
            set => _subjectName = string.IsNullOrWhiteSpace(value) ? "Untitled Subject" : value.Trim();
        }
        public Exam ExamOfSubject { get; private set; }

        public Subject() : this(1, "Untitled Subject") { }

        public Subject(int id, string name)
        {
            SubjectId = id > 0 ? id : 1;
            SubjectName = name;
        }

        public void CreateExam(int examTypeChoice, TimeSpan time)
        {
            if (time.TotalMinutes <= 0) time = TimeSpan.FromMinutes(30);

            if (examTypeChoice == 1)
                ExamOfSubject = new PracticalExam(time);
            else if (examTypeChoice == 2)
                ExamOfSubject = new FinalExam(time);
            else
                throw new ArgumentException("Invalid exam type", nameof(examTypeChoice));
        }
    }
}
