using TMPro;
using UnityEngine;

public class RatingBoradManager : MonoBehaviour
{
	[SerializeField] private GameObject _namesContainer;
	[SerializeField] private GameObject _scoresContainer;

	private void Start()
	{
		BowlingManager.Instance.OnTeamsLoaded.AddListener(UpdateRatingTable);
		TeamCreationFormHandler.Instance.OnTeamDeleted.AddListener(UpdateRatingTable);
		TeamCreationFormHandler.Instance.OnTeamCreated.AddListener(UpdateRatingTable);
	}

	private GameObject CreateTextElement(Transform parent, string content, string objName)
	{
		var textObj = new GameObject(objName, typeof(RectTransform));
		textObj.transform.SetParent(parent, false);

		var rect = textObj.GetComponent<RectTransform>();
		rect.sizeDelta = new Vector2(250f, 30f);
		ResetRect(rect);

		var textComponent = textObj.AddComponent<TextMeshProUGUI>();
		textComponent.text = content;
		textComponent.fontSize = 24;
		textComponent.alignment = TextAlignmentOptions.Center;

		return textObj;
	}


	private void UpdateRatingTable()
	{
		ResetRatingTable();
		var reservations = BowlingManager.Instance.AlleyReservation;

		foreach (var (alleyNum, team) in reservations)
		{
			CreateTextElement(_namesContainer.transform, team.Name, team.Name);

			var scoreObj = CreateTextElement(
				_scoresContainer.transform,
				team.TotalScore.ToString(),
				$"{team.Name} scores"
			);

			team.OnScoreChanged.RemoveAllListeners();

			team.OnScoreChanged.AddListener(newScore =>
				scoreObj.GetComponent<TextMeshProUGUI>().text = newScore.ToString());
		}
	}

	private void ResetRatingTable()
	{
		for (var i = 0; i < _namesContainer.transform.childCount; i++)
		{
			Destroy(_namesContainer.transform.GetChild(i).gameObject);
			Destroy(_scoresContainer.transform.GetChild(i).gameObject);
		}

		CreateTextElement(_namesContainer.transform, "Team name", "title");
		CreateTextElement(_scoresContainer.transform, "Score", $"title");
	}

	private void ResetRect(RectTransform rect)
	{
		rect.anchorMin = new Vector2(0, 1);
		rect.anchorMax = new Vector2(0, 1);
		rect.pivot = new Vector2(0, 1);
		rect.anchoredPosition = Vector2.zero;

		rect.localScale = Vector3.one;
		rect.localRotation = Quaternion.identity;
	}
}
