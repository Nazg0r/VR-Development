using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BowlingManager : MonoBehaviour
{
	public static BowlingManager Instance { get; private set; }

	public readonly Dictionary<int, TeamInfo> AlleyReservation = new();

	private void Awake()
	{
		if (Instance != null && Instance != this)
		{
			Destroy(gameObject);
			return;
		}

		Instance = this;
	}

	private void Start()
	{
		TeamCreationFormHandler.Instance.OnTeamCreated.AddListener(TrackNewTeam);

		foreach (var team in GameManager.Instance.Teams)
			AlleyReservation[team.AlleyNum] = team;
	}

	private void TrackNewTeam()
	{
		var newTeam = GameManager.Instance.Teams.Last();
		AlleyReservation[newTeam.AlleyNum] = newTeam;
	}
}
