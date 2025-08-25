using Exam_02___C__Basics___OOP.ExamPhase;

namespace Exam_02___C__Basics___OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Exam exam = ProjectProcess.CreateExam();
            Subject subject = new Subject(1, "OOP Basics", exam);

            subject.ShowSubjectInfo();
            subject.StartExam();
        }
    }
}
