using System.Collections.Generic;

[System.Serializable]
public class TeamSaveDate
{
	public List<Team> Teams;

	public TeamSaveDate(List<Team> teams)
	{
		Teams = teams;
	}
}
