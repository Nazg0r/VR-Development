using System;
using System.Collections.Generic;
using UnityEngine.Events;

[System.Serializable]
public class TeamInfo
{
	public string TeamName;
	public int TeamSize;
	public int MaxScores;
	public int AlleyNum;
	public int TotalScores = 0;
	public List<string> Players;

	public UnityEvent<int> OnScoreChanged = new();


	public TeamInfo(string teamName, int teamSize, int maxScores, int alleyNum, List<string> players, int totalScores = 0)
	{
		TeamName = teamName;
		TeamSize = teamSize;
		MaxScores = maxScores;
		AlleyNum = alleyNum;
		Players = players;
		TotalScores = totalScores;
	}

	public void IncrementTotalScores()
	{
		TotalScores++;
		OnScoreChanged.Invoke(TotalScores);
	}
}