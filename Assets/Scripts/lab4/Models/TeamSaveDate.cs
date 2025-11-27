using System.Collections.Generic;

[System.Serializable]
public class TeamSaveDate
{
	public List<TeamInfo> Teams;

	public TeamSaveDate(List<TeamInfo> teams)
	{
		Teams = teams;
	}
}
