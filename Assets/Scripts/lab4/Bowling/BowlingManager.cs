using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;

public class BowlingManager : MonoBehaviour
{
	public static BowlingManager Instance { get; private set; }

	public readonly Dictionary<int, Team> AlleyReservation = new();

	public UnityEvent OnTeamsLoaded;

	private void Awake()
	{
		if (Instance != null && Instance != this)
		{
			Destroy(gameObject);
			return;
		}

		Instance = this;
	}

	private async void Start()
	{
		TeamCreationFormHandler.Instance.OnTeamCreated.AddListener(TrackNewTeam);

		await Task.Delay(2000);

		foreach (var team in GameManager.Instance.Teams)
			AlleyReservation[team.AlleyNum] = team;

		OnTeamsLoaded.Invoke();
	}

	private void TrackNewTeam()
	{
		var newTeam = GameManager.Instance.Teams.Last();
		AlleyReservation[newTeam.AlleyNum] = newTeam;
	}
}
