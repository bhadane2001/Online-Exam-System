namespace OnlineExamSystem.Models
{
    public class StudentAnswer
    {
        public int AnswerId { get; set; }
        public int UserId { get; set; }
        public int ExamId { get; set; }
        public int QuestionId { get; set; }
        public string SelectedOption { get; set; }
    }
}