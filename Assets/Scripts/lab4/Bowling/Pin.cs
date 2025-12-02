using UnityEngine;

public class Pin : MonoBehaviour
{
	[SerializeField, Range(1, 3)] private int AlleyNum;
	[SerializeField] private NetworkTeamCreationFormController _networkController;

	void Update()
	{
		float tilt = Vector3.Dot(transform.up, Vector3.up);

		if (!IsDown && tilt < 0.95f && _networkController.HasStateAuthority)
		{
			IsDown = true;

			if (BowlingManager.Instance.AlleyReservation.TryGetValue(AlleyNum, out var team))
			{
				_networkController.RPC_UpdateTotalTeamScore(team.ToNetworkTeam());
			}
		}
	}

	public bool IsDown { get; set; }
}