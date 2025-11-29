namespace src.Models
{
    public class Quiz
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public List<QuizPage> Pages { get; set; } = null!;
    }
}
