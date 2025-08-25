using Exam_02___C__Basics___OOP.AnswerPhase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_02___C__Basics___OOP.QuestionPhase
{
    internal class MCQQuestion : Question
    {
        #region Constructor
        public MCQQuestion() : base(3)
        {
            Header = "MCQ Question";
        }
        #endregion
    }
}
