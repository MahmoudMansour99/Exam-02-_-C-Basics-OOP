// Enhanced ProjectProcess.cs with final fixes
using Exam_02___C__Basics___OOP.AnswerPhase;
using Exam_02___C__Basics___OOP.ExamPhase;
using Exam_02___C__Basics___OOP.QuestionPhase;
using System;

namespace Exam_02___C__Basics___OOP
{
    internal class ProjectProcess
    {
        #region Methods
        public static Exam CreateExam()
        {
            string? choice;
            do
            {
                Console.WriteLine("Choose Exam Type: 1) Final  2) Practical ... ");
                choice = Console.ReadLine()?.Trim();
                if (choice != "1" && choice != "2")
                {
                    Console.WriteLine("Invalid choice! Please enter 1 or 2.");
                }
            } while (choice != "1" && choice != "2");

            Exam exam = choice == "2" ? new PracticalExam() : new FinalExam();

            exam.SetTime();
            exam.SetNumberOfQuestions();

            Console.Clear();
            for (int i = 0; i < exam.NumberOfQuestions; i++)
            {
                Question q;

                if (exam is FinalExam)
                {
                    string? qType;
                    do
                    {
                        Console.WriteLine($"Choose Question Type for Q{i + 1}: 1) MCQ  2) True/False");
                        qType = Console.ReadLine()?.Trim();
                        if (qType != "1" && qType != "2")
                        {
                            Console.WriteLine("Invalid choice! Please enter 1 for MCQ or 2 for True/False.");
                        }
                    } while (qType != "1" && qType != "2");

                    q = qType == "2" ? new TrueFalseQuestion() : new MCQQuestion();
                }
                else
                {
                    Console.WriteLine($"\nCreating MCQ Question {i + 1}:");
                    q = new MCQQuestion();
                }

                q.SetBody();
                q.SetMark();

                if (q is MCQQuestion)
                {
                    for (int j = 0; j < q.Answer.Length; j++)
                    {
                        string? text;
                        do
                        {
                            Console.Write($"Enter option {j + 1}: ");
                            text = Console.ReadLine()?.Trim();
                            if (string.IsNullOrWhiteSpace(text))
                            {
                                Console.WriteLine("Option text cannot be empty. Please try again.");
                            }
                        } while (string.IsNullOrWhiteSpace(text));

                        q.Answer[j] = new Answer(j + 1, text);
                    }
                }

                q.SetRightAnswer();
                exam.Questions[i] = q;
            }

            return exam;
        }

        #endregion
    }
}