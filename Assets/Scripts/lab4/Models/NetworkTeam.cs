using System.Collections.Generic;
using Fusion;

public struct NetworkTeam : INetworkStruct
{
	public NetworkString<_64> Id;
	public NetworkString<_32> Name;

	public int Size;
	public int MaxScores;
	public int AlleyNum;
	public int TotalScore;

	public Team ToTeam()
	{
		return new Team()
		{
			Name = Name.Value,
			Id = Id.Value,
			Size = Size,
			MaxScores = MaxScores,
			AlleyNum = AlleyNum,
			TotalScore = TotalScore,
			Players = new List<string>()
		};
	}
}