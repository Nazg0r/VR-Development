using System.Collections.Generic;
using UnityEngine.Events;

[System.Serializable]
public class Team
{
	public string Id;
	public string Name;
	public int Size;
	public int MaxScores;
	public int AlleyNum;
	public int TotalScore = 0;
	public List<string> Players;

	public UnityEvent<int> OnScoreChanged = new();

	public Team()
	{
		
	}
	public Team(string name, int size, int maxScores, int alleyNum, List<string> players, int totalScore = 0)
	{
		Name = name;
		Size = size;
		MaxScores = maxScores;
		AlleyNum = alleyNum;
		Players = players;
		TotalScore = totalScore;
	}

	public async void IncrementTotalScores()
	{
		TotalScore++;
		OnScoreChanged.Invoke(TotalScore);
		await UnityClient.Instance.UpdateTeamScoresAsync(Id, TotalScore);
	}

	public NetworkTeam ToNetworkTeam()
	{
		return new NetworkTeam
		{
			Name = Name,
			Id = Id,
			Size = Size,
			MaxScores = MaxScores,
			AlleyNum = AlleyNum,
			TotalScore = TotalScore
		};
	}
}