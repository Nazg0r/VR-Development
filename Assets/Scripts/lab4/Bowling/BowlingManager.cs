using System.Collections.Generic;
using UnityEngine;

public class BowlingManager : MonoBehaviour
{
	public static BowlingManager Instance { get; private set; }

	public readonly Dictionary<int, Team> AlleyReservation = new();


	private void Awake()
	{
		if (Instance != null && Instance != this)
		{
			Destroy(gameObject);
			return;
		}

		Instance = this;
	}

	public void TrackNewTeam(IEnumerable<Team> teams)
	{
		AlleyReservation.Clear();

		foreach (var team in teams)
		{
			AlleyReservation[team.AlleyNum] = team;
		}
	}
}
