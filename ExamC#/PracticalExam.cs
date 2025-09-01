using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamC_
{
    internal class PracticalExam : Exam
    {
        public override void ShowExam()
        {
            Console.WriteLine("--- Starting Practical Exam ---");
            foreach(var question in Questions)
            {
                question.ShowQuestion();
                Console.WriteLine($"Your Answer => {question.AnswerList.FirstOrDefault(a => a.AnswerID == question.RightAnswerId)?.AnswerText}");
                Console.WriteLine("Thank You");
            }
        }
    }
}
