using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamC_
{
    public class TrueFalseQuestion : Question
    {
        public override void ShowQuestion()
        {
            Console.WriteLine($"\n{Header} Mark {Mark}");
            Console.WriteLine(Body);
            Console.WriteLine("1-True");
            Console.WriteLine("2-False");
        }
        public override bool CheckAnswer(int AnswerID)
        {
            return AnswerID == RightAnswerId;
        }
    }
}
