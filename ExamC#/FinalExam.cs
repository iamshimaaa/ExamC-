using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamC_
{
    public class FinalExam : Exam
    {
        public override void ShowExam()
        {
            Console.WriteLine("--- Starting Final Exam ---");
            int totalMark = Questions.Sum(q => q.Mark);
            int userScore = 0;

            var startTime = DateTime.Now;

            foreach (var question in Questions)
            {
                question.ShowQuestion();
                Console.Write("Your Answer => ");
                int.TryParse(Console.ReadLine(), out int userAnswerId);
                if (question.CheckAnswer(userAnswerId))
                {
                    userScore += question.Mark;
                    Console.WriteLine("Correct answer!");
                }
                else
                {
                    string correctAnswerText = question.AnswerList.FirstOrDefault(a => a.AnswerID == question.RightAnswerId)?.AnswerText;
                    string userAnswerText = question.AnswerList.FirstOrDefault(a => a.AnswerID == userAnswerId)?.AnswerText;
                    Console.WriteLine($"Incorrect. The right answer was: {correctAnswerText}. You chose: {userAnswerText}.");
                }
            }
            var endTime = DateTime.Now;
            var timeTaken = endTime - startTime;

            Console.WriteLine($"\nYour Grade is {userScore} from {totalMark}");
            Console.WriteLine($"Time = {timeTaken.TotalSeconds:F6}");
            Console.WriteLine("Thank You");
        }
    }

}

