using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_02___C__Basics___OOP.AnswerPhase
{
    internal class Answer
    {
        #region properties
        public int AnswerId { get; set; }
        public string? AnswerText { get; set; }
        #endregion

        #region Constructors
        public Answer(int id, string text)
        {
            AnswerId = id;
            AnswerText = text ?? string.Empty;
        }
        #endregion

        #region Methods
        public override string ToString()
        {
            return $"{AnswerId}. {AnswerText}";
        }
        #endregion
    }
}
