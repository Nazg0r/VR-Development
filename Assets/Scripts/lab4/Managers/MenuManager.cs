using System.Collections.Generic;
using UnityEngine;

public class MenuManager : MonoBehaviour
{
	[SerializeField] private GameObject _firstAlleySkittles;
	[SerializeField] private GameObject _secondAlleySkittles;
	[SerializeField] private GameObject _thirdAlleySkittles;

	private readonly List<Vector3> _firstAlleyPinsPositions = new();
	private readonly List<Vector3> _secondAlleyPinsPositions = new();
	private readonly List<Vector3> _thirdAlleyPinsPositions = new();


	private void Awake()
	{
		foreach (Transform pin in _firstAlleySkittles.transform)
			_firstAlleyPinsPositions.Add(pin.localPosition);
		foreach (Transform pin in _secondAlleySkittles.transform)
			_secondAlleyPinsPositions.Add(pin.localPosition);
		foreach (Transform pin in _thirdAlleySkittles.transform)
			_thirdAlleyPinsPositions.Add(pin.localPosition);
	}

	public void ResetFirstBowlingAlley() =>
		ResetBowlingAlley(_firstAlleySkittles, _firstAlleyPinsPositions);

	public void ResetSecondBowlingAlley() =>
		ResetBowlingAlley(_secondAlleySkittles, _secondAlleyPinsPositions);

	public void ResetThirdBowlingAlley() =>
		ResetBowlingAlley(_thirdAlleySkittles, _thirdAlleyPinsPositions);

	public void ResetAllBowlingAlley()
	{
		ResetBowlingAlley(_firstAlleySkittles, _firstAlleyPinsPositions);
		ResetBowlingAlley(_secondAlleySkittles, _secondAlleyPinsPositions);
		ResetBowlingAlley(_thirdAlleySkittles, _thirdAlleyPinsPositions);
	}

	public void RemoveAllTeams()
	{
		GameManager.Instance.Teams.Clear();
		BowlingManager.Instance.AlleyReservation.Clear();
		TeamCreationFormHandler.Instance.OnTeamDeleted.Invoke();
	}

	private void ResetBowlingAlley(GameObject skittles, List<Vector3> pinInitPositions)
	{
		var i = 0;
		foreach (Transform pin in skittles.transform)
		{
			pin.localPosition = pinInitPositions[i];
			pin.localRotation = Quaternion.identity;
			var rb = pin.GetComponent<Rigidbody>();
			rb.linearVelocity = Vector3.zero;
			rb.angularVelocity = Vector3.zero;
			pin.gameObject.GetComponent<Pin>().IsDown = false;
			i++;
		}
	}
}
