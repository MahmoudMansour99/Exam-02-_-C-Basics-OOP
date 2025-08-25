using Exam_02___C__Basics___OOP.AnswerPhase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_02___C__Basics___OOP.QuestionPhase
{
    internal class Question
    {
        #region Properties
        public string? Header { get; set; }
        public string? Body { get; set; }
        public int Mark { get; set; }
        public Answer[] Answer { get; set; }
        public int RightAnswerId { get; set; }
        public int StudentAnswerId { get; set; }


        public Answer? RightAnswer
        {
            get
            {
                foreach (Answer answer in Answer)
                {
                    if (answer != null && answer.AnswerId == RightAnswerId)
                        return answer;
                }
                return null;
            }
        }
        #endregion

        #region Constructor
        public Question(int answerCount)
        {
            Answer = new Answer[answerCount];
        }
        #endregion

        #region Methods

        public void SetBody()
        {
            while (true)
            {
                Console.Write("Enter Question Body: ");
                string? input = Console.ReadLine()?.Trim();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    Body = input;
                    break;
                }

                Console.WriteLine("Body cannot be empty. Please try again.");
            }
        }

        public void SetMark()
        {
            while (true)
            {
                Console.Write("Enter Question Mark (Must be > 0): ");
                string? input = Console.ReadLine()?.Trim();

                if (int.TryParse(input, out int value) && value > 0)
                {
                    Mark = value;
                    break;
                }

                Console.WriteLine("Invalid Mark! Please enter a positive number.");
            }
        }

        public void SetRightAnswer()
        {
            while (true)
            {
                Console.Write("Enter the Right Answer Id: ");
                string? input = Console.ReadLine()?.Trim();

                if (int.TryParse(input, out int id))
                {
                    foreach (Answer answer in Answer)
                    {
                        if (answer != null && answer.AnswerId == id)
                        {
                            RightAnswerId = id;
                            return;
                        }
                    }
                }

                Console.WriteLine("Invalid choice! Please enter a valid Answer Id from the available options.");
            }
        }
       
        #endregion
    }
}
