namespace src.DTOs
{
    public class TeamCreateDto
    {
        public string Name { get; set; }
        public int Size { get; set; }
        public int AlleyNum { get; set; }
        public int TotalScore { get; set; }
        public List<string> Players { get; set; }
    }
}
