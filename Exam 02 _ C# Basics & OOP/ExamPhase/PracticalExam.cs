using Exam_02___C__Basics___OOP.AnswerPhase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_02___C__Basics___OOP.ExamPhase
{
    internal class PracticalExam : Exam
    {
        #region Constructor
        public PracticalExam() : base() { }
        #endregion

        #region Methods
        public override void ShowExam()
        {
            Console.Clear();
            Console.WriteLine("===== Practical Exam =====");
            int score = 0;

            DateTime startTime = DateTime.Now;

            for (int i = 0; i < Questions?.Length; i++)
            {
                Console.WriteLine($"\nQuestion {i + 1}:");
                int studentAnswer = AskQuestion(Questions[i]);

                Questions[i].StudentAnswerId = studentAnswer;

                if (studentAnswer == Questions[i].RightAnswerId)
                {
                    score += Questions[i].Mark;
                }
            }

            DateTime endTime = DateTime.Now;
            TimeSpan actualDuration = endTime - startTime;

            Console.Clear();
            Console.WriteLine("===== Practical Exam Results =====");

            for (int i = 0; i < Questions.Length; i++)
            {
                Answer? studentAnswer = null;
                foreach (Answer ans in Questions[i].Answer)
                {
                    if (ans != null && ans.AnswerId == Questions[i].StudentAnswerId)
                    {
                        studentAnswer = ans;
                        break;
                    }
                }

                Console.WriteLine($"\nQuestion {i + 1}: {Questions[i].Body}");
                Console.WriteLine($"Your Answer: {studentAnswer?.ToString() ?? "No Answer"}");
                Console.WriteLine($"Correct Answer: {Questions[i].RightAnswer?.ToString() ?? "No Answer"}");
            }

            Console.WriteLine($"\nYour Grade: {score} / {TotalMarks()}");
            Console.WriteLine($"Time Taken: {actualDuration:mm\\:ss} of {TimeOfExam} minutes");
            Console.WriteLine("=========================");
        }

        private int TotalMarks()
        {
            int total = 0;
            if (Questions != null)
            {
                for (int i = 0; i < Questions.Length; i++)
                    total += Questions[i].Mark;
            }
            return total;
        }
        #endregion
    }
}
