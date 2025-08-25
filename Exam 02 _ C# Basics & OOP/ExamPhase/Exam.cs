using Exam_02___C__Basics___OOP.QuestionPhase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_02___C__Basics___OOP.ExamPhase
{
    internal class Exam
    {
        #region Properties
        public int TimeOfExam { get; set; }
        public int NumberOfQuestions { get; set; }
        public Question[]? Questions { get; set; }
        #endregion

        #region Constructor
        public Exam() { }
        #endregion

        #region Methods
        public void SetTime()
        {
            int time;
            do
            {
                Console.Write("Enter the Time for Exam (30 - 180 Minutes): ");
            } while (!int.TryParse(Console.ReadLine(), out time) || time < 30 || time > 180);

            TimeOfExam = time;
        }

        public void SetNumberOfQuestions()
        {
            int count;
            do
            {
                Console.Write("Enter Number of Questions (should be 1 or more): ");
            } while (!int.TryParse(Console.ReadLine(), out count) || count < 1);

            NumberOfQuestions = count;
            Questions = new Question[NumberOfQuestions];
        }

        protected int AskQuestion(Question q)
        {
            Console.WriteLine(q.Body);
            for (int i = 0; i < q.Answer.Length; i++)
            {
                if (q.Answer[i] != null)
                    Console.WriteLine(q.Answer[i]);
            }

            return ReadAnswerId(q);
        }

        protected int ReadAnswerId(Question q)
        {
            while (true)
            {
                Console.Write("Your Answer (enter the choice number or text): ");
                string input = Console.ReadLine()?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Please enter a valid answer.");
                    continue;
                }

                if (int.TryParse(input, out int id))
                {
                    for (int i = 0; i < q.Answer.Length; i++)
                    {
                        if (q.Answer[i] != null && q.Answer[i].AnswerId == id)
                            return id;
                    }
                }

                for (int i = 0; i < q.Answer.Length; i++)
                {
                    if (q.Answer[i] != null &&
                        string.Equals(q.Answer[i].AnswerText, input, StringComparison.OrdinalIgnoreCase))
                        return q.Answer[i].AnswerId;
                }

                Console.WriteLine("Invalid input, please try again...");
            }
        }

        public virtual void ShowExam()
        {
            Console.WriteLine("Exam Details: ");
            Console.WriteLine($"Time: {TimeOfExam} Minutes");
            Console.WriteLine($"Number of Questions: {NumberOfQuestions}");
        }
        #endregion
    }
}
