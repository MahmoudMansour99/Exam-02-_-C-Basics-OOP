using Exam_02___C__Basics___OOP.ExamPhase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_02___C__Basics___OOP
{
    internal class Subject
    {
        #region properties
        public int SubjectId { get; set; }
        public string? SubjectName { get; set; }
        public Exam Exam { get; set; }
        #endregion

        #region Constructor
        public Subject(int id, string name, Exam exam)
        {
            SubjectId = id;
            SubjectName = name;
            Exam = exam;
        }
        #endregion

        #region Methods
        public void ShowSubjectInfo()
        {
            Console.WriteLine($"Subject ID: {SubjectId}");
            Console.WriteLine($"Subject Name: {SubjectName}");
            Console.WriteLine($"Exam Type: {Exam.GetType().Name}");
        }

        public void StartExam()
        {
            Console.WriteLine($"\nStarting Exam for Subject: {SubjectName}");
            Exam.ShowExam();
        }
        #endregion
    }
}
