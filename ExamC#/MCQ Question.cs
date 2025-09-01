using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamC_
{
    public class MCQ_Question : Question
    {
        public override void ShowQuestion()
        {
            Console.WriteLine($"\n{Header} Mark {Mark}");
            Console.WriteLine(Body);
            foreach (var answer in AnswerList)
            {
                Console.WriteLine($"{answer.AnswerID}-{answer.AnswerText}");
            }
        }
        public override bool CheckAnswer(int AnswerID)
        {
            return AnswerID == RightAnswerId;
        }
        
    }
}
