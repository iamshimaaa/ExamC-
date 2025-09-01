using ExamC_;

namespace ExamC_
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Subject subject = new Subject();

            Console.Write("Please Enter Subject Id\n");
            int.TryParse(Console.ReadLine(), out int subjectId);
            subject.SubjectId = subjectId;

            Console.Write("Please Enter Subject Name\n");
            subject.SubjectName = Console.ReadLine();

            Console.Write("Please Enter the type of Exam (1 for Practical | 2 for Final)\n");
            int.TryParse(Console.ReadLine(), out int examTypeChoice);

            Console.Write("Please Enter The Time For Exam (From 30 min to 180 min)\n");
            int.TryParse(Console.ReadLine(), out int examTime);

            Console.Write("Please Enter the Number of questions\n");
            int.TryParse(Console.ReadLine(), out int numQuestions);

            Console.Clear();

            Exam exam;
            if (examTypeChoice == 1)
            {
                exam = new PracticalExam();
            }
            else
            {
                exam = new FinalExam();
            }

            exam.Time = examTime;
            exam.NumberOfQuestions = numQuestions;
            subject.Exam = exam;

            for (int i = 0; i < subject.Exam.NumberOfQuestions; i++)
            {
                Console.Write($"\nPlease Enter the Type of Question (1 for MCQ | 2 For True | False)\n");
                int.TryParse(Console.ReadLine(), out int questionTypeChoice);

                if (questionTypeChoice == 1)
                {
                    var mcqQuestion = new MCQ_Question();
                    mcqQuestion.Header = $"MCQ Question";
                    Console.WriteLine(mcqQuestion.Header);
                    mcqQuestion.AddQestionDetails();

                    Console.WriteLine("Choices Of Question");
                    for (int j = 0; j < 3; j++)
                    {
                        Console.Write($"Please Enter Choice number {j + 1}\n");
                        mcqQuestion.AnswerList.Add(new Answer { AnswerID = j + 1, AnswerText = Console.ReadLine() });
                    }

                    Console.Write("Please Enter the right answer id\n");
                    int.TryParse(Console.ReadLine(), out int rightAnswerId);
                    mcqQuestion.RightAnswerId = rightAnswerId;

                    subject.Exam.AddQuestion(mcqQuestion);
                }
                else if (questionTypeChoice == 2)
                {
                    var tfQuestion = new TrueFalseQuestion();
                    tfQuestion.Header = $"True | False Question";
                    Console.WriteLine(tfQuestion.Header);
                    tfQuestion.AddQestionDetails();

                    tfQuestion.AnswerList.Add(new Answer { AnswerID = 1, AnswerText = "True" });
                    tfQuestion.AnswerList.Add(new Answer { AnswerID = 2, AnswerText = "False" });

                    Console.Write("Please Enter the right answer id (1 for true | 2 for false)\n");
                    int.TryParse(Console.ReadLine(), out int rightAnswerId);
                    tfQuestion.RightAnswerId = rightAnswerId;

                    subject.Exam.AddQuestion(tfQuestion);
                }
                else
                {
                    Console.WriteLine("Invalid question type. Skipping this question.");
                    i--;
                }
            }

            Console.Clear();

            Console.Write("\nDo you want to Start Exam (Y|N)\n");
            string startChoice = Console.ReadLine();

            if (startChoice.ToLower() == "y")
            {
                subject.Exam.ShowExam();
            }
            else
            {
                Console.WriteLine("Exam setup complete. You can run it later.");
            }
        }
    }
}