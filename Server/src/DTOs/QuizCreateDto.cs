namespace src.DTOs
{
    public class QuizCreateDto
    {
        public string Name { get; set; } = null!;
        public List<QuizPageCreateDto> Pages { get; set; } = null!;
    }
}
