using UnityEngine;

public class Pin : MonoBehaviour
{
	[SerializeField, Range(1, 3)] private int AlleyNum;

	void Update()
	{
		float tilt = Vector3.Dot(transform.up, Vector3.up);

		if (!IsDown && tilt < 0.95f)
		{
			IsDown = true;

			if (BowlingManager.Instance.AlleyReservation.TryGetValue(AlleyNum, out var team))
				team.IncrementTotalScores();
		}
	}

	public bool IsDown { get; set; }
}