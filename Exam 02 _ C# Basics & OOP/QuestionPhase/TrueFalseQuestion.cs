using Exam_02___C__Basics___OOP.AnswerPhase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_02___C__Basics___OOP.QuestionPhase
{
    internal class TrueFalseQuestion : Question
    {
        #region Constructor
        public TrueFalseQuestion() : base(2)
        {
            Header = "True/False Question";
            Answer[0] = new Answer(1, "True");
            Answer[1] = new Answer(2, "False");
        }
        #endregion


    }
}
