using System.Collections.Generic;

public class Quiz
{
	public string Id { get; set; }
	public string Name { get; set; } = null!;
	public List<QuizPage> Pages { get; set; } = null!;
}