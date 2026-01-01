namespace SCD_QUIZ_2.Models
{
    public class Question
    {
        public int Id { get; set; }
        public string QuizTitle { get; set; }
        public string QuestionText { get; set; }
        public string Option1 { get; set; }
        public string Option2 { get; set; }
        public string Option3 { get; set; }
        public string Option4 { get; set; }
        public string CorrectOption { get; set; }
    }
}
