using src.DTOs;
using src.Models;

namespace src.Mapping
{
    public static class MappingExtensions
    {
        extension(QuizPageCreateDto target)
        {
            public QuizPage ToModel() =>
                new QuizPage()
                {
                    Name = target.Name,
                    Options = target.Options,
                    Question = target.Question,
                    RightOptionIndex = target.RightOptionIndex,
                };
        }

        extension(QuizCreateDto target)
        {
            public Quiz ToModel() =>
                new Quiz()
                {
                    Name = target.Name,
                    Pages = target.Pages.Select(x => x.ToModel()).ToList(),
                };
        }

        extension(TeamCreateDto target)
        {
            public Team ToModel() => new Team()
            {
                Name = target.Name,
                AlleyNum = target.AlleyNum,
                Players = target.Players,
                Size = target.Size,
                TotalScore = target.TotalScore
            };
        }
    }
}
