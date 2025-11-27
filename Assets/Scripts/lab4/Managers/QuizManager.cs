using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuizManager : MonoBehaviour
{
	[SerializeField] private Canvas _canvas;
	[SerializeField] private GameObject _checkButton;

	[SerializeField] private GameObject _nextButton;
	[SerializeField] private GameObject _previousButton;
	[SerializeField] private GameObject _resultButton;
	[SerializeField] private GameObject _resultPage;

	private int _totalPages;
	private int _currentPage;

	private List<PageConfig> _pagesConfig;
	private readonly List<GameObject> _pages = new();

	private void Awake()
	{
		_pagesConfig = new()
		{
			new()
			{
				Name = "Page1",
				Question = "How many pins are used in a standard bowling game?",
				Options = new List<string> { "12", "8", "10" },
				RightOptionIndex = 2
			},
			new()
			{
				Name = "Page2",
				Question = "What is it called when you knock down all pins with the first ball?",
				Options = new List<string> { "Strike", "Spare", "Split" },
				RightOptionIndex = 0
			},
			new()
			{
				Name = "Page3",
				Question = "What do you call the lane surface oil pattern?",
				Options = new List<string> { "Oil pattern", "Lane wave", "Track line" },
				RightOptionIndex = 0
			},
			new()
			{
				Name = "Page4",
				Question = "What is the maximum score you can get in a bowling game?",
				Options = new List<string> { "200", "250", "300" },
				RightOptionIndex = 2
			},
			new()
			{
				Name = "Page5",
				Question = "What is the term for knocking down all remaining pins on the second throw?",
				Options = new List<string> { "Spare", "Strike", "Hook" },
				RightOptionIndex = 0
			}
		};
	}

	private void Start()
	{
		foreach (var config in _pagesConfig)
		{
			var page = CreateQuizPage(_canvas.transform, config);
			_pages.Add(page);
		}

		_pages[_currentPage].SetActive(true);
	}

	private GameObject CreateQuizPage(Transform parent, PageConfig conf)
	{
		var pageObj = new GameObject(conf.Name, typeof(RectTransform));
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
		text.text = conf.Question;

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
			CreateOptionField(optionsObj.transform, conf.Options[i], $"option-{i}");
		}

		pageObj.SetActive(false);
		return pageObj;
	}

	private void CreateOptionField(Transform parent, string options, string fieldName)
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

	public void NextButtonPressedHandler()
	{
		_pages[_currentPage].SetActive(false);
		_currentPage++;
		_pages[_currentPage].SetActive(true);
		UpdateNavigationButtons();
	}

	public void PrevButtonPressedHandler()
	{
		_pages[_currentPage].SetActive(false);
		_currentPage--;
		_pages[_currentPage].SetActive(true);
		UpdateNavigationButtons();
	}

	public void ResultButtonPressedHandler()
	{
		_pages[_currentPage].SetActive(false);
		_previousButton.SetActive(false);
		_resultButton.SetActive(false);
		_resultPage.SetActive(true);

		var correctAnswers = CalculateResult();

		var textResult = _resultPage.gameObject.GetComponentInChildren<TextMeshProUGUI>();
		textResult.text = $"{correctAnswers} / {_pagesConfig.Count}";
	}

	public void TryAgainButtonPressedHandler()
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

	private void ResetRect(RectTransform rect)
	{
		rect.anchorMin = new Vector2(0, 1);
		rect.anchorMax = new Vector2(0, 1);
		rect.pivot = new Vector2(0, 1);
		rect.anchoredPosition = Vector2.zero;

		rect.localScale = Vector3.one;
		rect.localRotation = Quaternion.identity;
	}

	struct PageConfig
	{
		public string Name;
		public string Question;
		public List<string> Options;
		public int RightOptionIndex;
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

		if (selected.Count != _pagesConfig.Count)
		{
			Debug.LogError("Pages count mismatch!");
			return -1;
		}

		int correct = 0;

		for (int i = 0; i < _pagesConfig.Count; i++)
		{
			if (selected[i] == _pagesConfig[i].RightOptionIndex)
				correct++;
		}

		return correct;
	}

	private void ResetSelections()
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
}
