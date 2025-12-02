using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuizManager : MonoBehaviour
{
	public static QuizManager Instance;

	[SerializeField] private Canvas _canvas;
	[SerializeField] private GameObject _checkButton;

	[SerializeField] private GameObject _nextButton;
	[SerializeField] private GameObject _previousButton;
	[SerializeField] private GameObject _resultButton;
	[SerializeField] private GameObject _resultPage;

	[SerializeField] private NetworkQuizController _networkController;

	private int _currentPage;
	private bool _isUpdatingFromNetwork = false;

	private readonly List<GameObject> _pages = new();

	private Quiz _quiz;

	private async void Awake()
	{
		if (Instance != null && Instance != this)
		{
			Destroy(gameObject);
			return;
		}

		Instance = this;

		_quiz = await UnityClient.Instance.GetQuizByNameAsync("BowlingQuiz");

		for (int i = 0; i < _quiz.Pages.Count; i++)
		{
			var page = _quiz.Pages[i];
			var pageObj = CreateQuizPage(_canvas.transform, page, i);
			_pages.Add(pageObj);
		}

		_pages[_currentPage].SetActive(true);
	}

	private GameObject CreateQuizPage(Transform parent, QuizPage page, int pageIndex)
	{
		var pageObj = new GameObject(page.Name, typeof(RectTransform));
		pageObj.transform.SetParent(parent, false);

		var rect = pageObj.GetComponent<RectTransform>();
		ResetRect(rect);
		rect.sizeDelta = new Vector2(420f, 200f);

		var layout = pageObj.AddComponent<VerticalLayoutGroup>();
		layout.padding = new RectOffset(20, 20, 90, 20);
		layout.spacing = 60;
		layout.childAlignment = TextAnchor.UpperCenter;
		layout.childControlHeight = true;
		layout.childControlWidth = true;
		layout.childForceExpandHeight = false;
		layout.childForceExpandWidth = true;

		var questionObj = new GameObject("Question", typeof(RectTransform));
		questionObj.transform.SetParent(pageObj.transform, false);
		var textRect = questionObj.GetComponent<RectTransform>();
		ResetRect(textRect);
		textRect.sizeDelta = new Vector2(260f, 30f);

		var text = questionObj.AddComponent<TextMeshProUGUI>();
		text.enableWordWrapping = true;
		text.fontSize = 22;
		text.text = page.Question;

		var optionsObj = new GameObject("Options", typeof(RectTransform));
		optionsObj.transform.SetParent(pageObj.transform, false);

		var optionsLayout = optionsObj.AddComponent<VerticalLayoutGroup>();
		optionsLayout.spacing = 20;
		optionsLayout.childAlignment = TextAnchor.UpperCenter;
		optionsLayout.childControlHeight = true;
		optionsLayout.childControlWidth = true;
		optionsLayout.childForceExpandHeight = false;
		optionsLayout.childForceExpandWidth = true;

		for (int i = 0; i < 3; i++)
		{
			CreateOptionField(optionsObj.transform, page.Options[i], $"option-{i}", pageIndex, i);
		}

		pageObj.SetActive(false);
		return pageObj;
	}

	private void CreateOptionField(Transform parent, string options, string fieldName, int pageIndex, int optionIndex)
	{
		var fieldObj = new GameObject(fieldName, typeof(RectTransform));
		fieldObj.transform.SetParent(parent, false);

		var rect = fieldObj.GetComponent<RectTransform>();
		ResetRect(rect);
		rect.sizeDelta = new Vector2(360f, 60f);

		var layout = fieldObj.AddComponent<HorizontalLayoutGroup>();
		layout.spacing = 20;
		layout.childControlHeight = false;
		layout.childControlWidth = false;
		layout.childForceExpandHeight = false;
		layout.childForceExpandWidth = false;

		var wrapper = new GameObject("CheckWrapper", typeof(RectTransform));
		wrapper.transform.SetParent(fieldObj.transform, false);
		var wrapperRect = wrapper.GetComponent<RectTransform>();
		wrapperRect.sizeDelta = new Vector2(30, 30);

		var checkmark = Instantiate(_checkButton, wrapper.transform, false);
		checkmark.transform.localPosition = Vector3.zero;

		var toggle = checkmark.GetComponent<Toggle>();
		if (toggle != null)
		{
			toggle.onValueChanged.AddListener(isOn =>
			{
				if (_isUpdatingFromNetwork) return;

				if (_networkController != null)
					_networkController.SyncOptionSelect(pageIndex, optionIndex, isOn);
			});
		}

		var questionObj = new GameObject("Option", typeof(RectTransform));
		questionObj.transform.SetParent(fieldObj.transform, false);
		var textRect = questionObj.GetComponent<RectTransform>();
		ResetRect(textRect);
		textRect.sizeDelta = new Vector2(260f, 30f);

		var text = questionObj.AddComponent<TextMeshProUGUI>();
		text.enableWordWrapping = true;
		text.fontSize = 22;
		text.text = options;
	}

	public int GetPagesCount()  =>
		_pages.Count;

	public void NextButtonPressedHandler()
	{
		if (_networkController != null)
			_networkController.SyncNextPage();
	}

	public void GoToNextPage()
	{
		_pages[_currentPage].SetActive(false);
		_currentPage++;
		_pages[_currentPage].SetActive(true);
		UpdateNavigationButtons();
	}

	public void PrevButtonPressedHandler()
	{
		if (_networkController != null)
			_networkController.SyncPrevPage();
	}

	public void GoToPrevPage()
	{
		_pages[_currentPage].SetActive(false);
		_currentPage--;
		_pages[_currentPage].SetActive(true);
		UpdateNavigationButtons();
	}

	public void ResultButtonPressedHandler()
	{
		if (_networkController != null)
			_networkController.SyncResultPage();
	}

	public void GoToResultPage()
	{
		_pages[_currentPage].SetActive(false);
		_previousButton.SetActive(false);
		_resultButton.SetActive(false);
		_resultPage.SetActive(true);

		var correctAnswers = CalculateResult();

		var textResult = _resultPage.gameObject.GetComponentInChildren<TextMeshProUGUI>();
		textResult.text = $"{correctAnswers} / {_quiz.Pages.Count}";
	}

	public void TryAgainButtonPressedHandler()
	{
		if (_networkController != null)
			_networkController.SyncTryAgain();
	}

	public void TryAgain()
	{
		ResetSelections();
		_resultPage.SetActive(false);
		_nextButton.SetActive(true);
		_currentPage = 0;
		_pages[_currentPage].SetActive(true);
	}

	private void UpdateNavigationButtons()
	{
		bool isFirst = _currentPage == 0;
		bool isLast = _currentPage == _pages.Count - 1;

		_previousButton.SetActive(!isFirst);
		_nextButton.SetActive(!isLast);
		_resultButton.SetActive(isLast);
	}

	public void UpdateOptionSelection(int pageIndex, int optionIndex, bool isSelected)
	{
		if (pageIndex < 0 || pageIndex >= _pages.Count) return;

		Transform optionsRoot = _pages[pageIndex].transform.Find("Options");
		if (optionsRoot == null) return;

		_isUpdatingFromNetwork = true;

		int i = 0;
		foreach (Transform option in optionsRoot)
		{
			var toggle = option.GetComponentInChildren<Toggle>();
			if (toggle != null)
			{
				if (i == optionIndex)
					toggle.isOn = isSelected;

				else if (isSelected)
					toggle.isOn = false;
			}
			i++;
		}

		_isUpdatingFromNetwork = false;
	}

	public void ResetSelections()
	{
		foreach (var page in _pages)
		{
			Transform optionsRoot = page.transform.Find("Options");
			if (optionsRoot == null)
				continue;

			foreach (Transform option in optionsRoot)
			{
				var toggle = option.GetComponentInChildren<Toggle>();
				toggle.isOn = false;

			}
		}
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

	private List<int> GetSelectedOptionsIndexes()
	{
		List<int> indexes = new();

		foreach (var page in _pages)
		{
			Transform optionsRoot = page.transform.Find("Options");
			if (optionsRoot == null)
			{
				indexes.Add(-1);
				continue;
			}

			int selectedIndex = -1;
			int i = 0;

			foreach (Transform option in optionsRoot)
			{
				var toggle = option.GetComponentInChildren<Toggle>();

				if (toggle != null && toggle.isOn)
					selectedIndex = i;

				i++;
			}

			indexes.Add(selectedIndex);
		}

		return indexes;
	}

	private int CalculateResult()
	{
		var selected = GetSelectedOptionsIndexes();

		if (selected.Count != _quiz.Pages.Count)
		{
			Debug.LogError("Pages count mismatch!");
			return -1;
		}

		int correct = 0;

		for (int i = 0; i < _quiz.Pages.Count; i++)
		{
			if (selected[i] == _quiz.Pages[i].RightOptionIndex)
				correct++;
		}

		return correct;
	}
}
