namespace Quiz_Application.Models
{
    public class Question
    {
        public int Id { get; set; }
        public string? QuestionText { get; set; }
        public string? Category { get; set; }
        public List<Option>? Options { get; set; }
        public int CorrectOptionId { get; set; }
    }

    public class Option
    {
        public int Id { get; set; }
        public string? Text { get; set; }
    }

    public class QuizViewModel
    {
        public List<Question> Questions { get; set; } = new List<Question>();
        public Dictionary<int, int> UserAnswers { get; set; } = new Dictionary<int, int>();
    }

    public class QuizResult
    {
        public int Score { get; set; }
        public int TotalQuestions { get; set; }
        public string? Message { get; set; }
        public List<QuestionResult> QuestionResults { get; set; } = new List<QuestionResult>();
    }

    public class QuestionResult
    {
        public Question? Question { get; set; }
        public int UserAnswer { get; set; }
        public bool IsCorrect { get; set; }
    }

}
