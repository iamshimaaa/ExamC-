using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamC_
{
    public abstract class Question
    {
        public string Header {  get; set; }
        public string Body { get; set; }
        public int Mark { get; set; }
        public List<Answer> AnswerList { get; set; } = new List<Answer>();
        public int RightAnswerId { get; set; }


        public abstract void ShowQuestion();
        public abstract bool CheckAnswer(int AnswerID);
        public void AddQestionDetails()
        {
            Console.Write("Please Enter Question Body\n");
            Body = Console.ReadLine();

            Console.Write("Please Enter Question Mark\n");
            int.TryParse(Console.ReadLine(), out int mark);
            Mark = mark;
        }

        public int CompareTo(Question other)
        {
            if(other == null) return 1;
            return this.Mark.CompareTo(other.Mark);
        }
        public object Clone()
        {
            return this.MemberwiseClone();
        }
    }
}
