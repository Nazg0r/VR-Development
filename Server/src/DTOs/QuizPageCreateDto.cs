namespace src.DTOs
{
    public class QuizPageCreateDto
    {
        public string Name { get; set; } = null!;
        public string Question { get; set; } = null!;
        public List<string> Options { get; set; } = null!;
        public int RightOptionIndex { get; set; }
    }
}
