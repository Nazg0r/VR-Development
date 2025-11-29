using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class TeamCreationFormHandler : MonoBehaviour
{
	public static TeamCreationFormHandler Instance { get; private set; }

	[SerializeField] private GameObject _form;

	private readonly int _maxPlayerNum = 5;

	private string _teamName;
	private int _teamSize = 5;
	private int _maxScores;
	private readonly List<string> _playerNames = new();

	private int _currentPage = 0;

	private Transform _firstPageTransform;
	private Transform _secondPageTransform;
	private Transform _thirdPageTransform;

	private List<GameObject> _pageToGameObject;

	public UnityEvent OnTeamCreated;
	public UnityEvent OnTeamDeleted;

	private void Awake()
	{
		if (Instance != null && Instance != this)
		{
			Destroy(gameObject);
			return;
		}
		Instance = this;

		_firstPageTransform = _form.transform.Find("Unity Canvas/FirstPage");
		_secondPageTransform = _form.transform.Find("Unity Canvas/SecondPage");
		_thirdPageTransform = _form.transform.Find("Unity Canvas/ThirdPage");

		_pageToGameObject = new()
		{
			_firstPageTransform.gameObject,
			_secondPageTransform.gameObject,
			_thirdPageTransform.gameObject,
		};
	}

	void Start()
    {
		TouchScreenKeyboard.hideInput = false;
	}

	public void NextButtonPressedHandler()
	{
		_pageToGameObject[_currentPage].SetActive(false);
		_currentPage++;
		_pageToGameObject[_currentPage].SetActive(true);
		UpdateNavigationButtons();
	}

	public void PrevButtonPressedHandler()
	{
		_pageToGameObject[_currentPage].SetActive(false);
		_currentPage--;
		_pageToGameObject[_currentPage].SetActive(true);
		UpdateNavigationButtons();
	}

	public void FirstPageDisabledHandler()
    {
	    var teamNameTransform = _firstPageTransform.Find("TeamName");
	    var teamSizeTransform = _firstPageTransform.Find("TeamSize");
	    var maxScoreTransform = _firstPageTransform.Find("MaxScore");


		var teamNameComponent = teamNameTransform.gameObject.GetComponentInChildren<TextMeshProUGUI>();
		var teamSizeComponent = teamSizeTransform.gameObject.GetComponentInChildren<Slider>();
		var maxScoreComponent = maxScoreTransform.gameObject.GetComponentInChildren<TextMeshProUGUI>();

		_teamName = teamNameComponent.text;
		_teamSize = (int)teamSizeComponent.value;
		int.TryParse(maxScoreComponent.text, out _maxScores);
	}

	public void SecondPageEnabledHandler()
	{

		var playersLabelTransform = _secondPageTransform.Find("Players");
		var inputTransform = _secondPageTransform.Find("Inputs");

		ResetPlayerFields(playersLabelTransform, inputTransform);
		for (var i = _teamSize; i < _maxPlayerNum; i++)
		{
			playersLabelTransform.GetChild(i).gameObject.SetActive(false);
			inputTransform.GetChild(i).gameObject.SetActive(false);
		}
	}

	public void SecondPageDisabledHandler()
	{
		_playerNames.Clear();

		var inputTransform = _secondPageTransform.Find("Inputs");

		for (int i = 0; i < _teamSize; i++)
		{
			var inputField = inputTransform.GetChild(i);
			var inputContent = inputField.GetComponentInChildren<TMP_InputField>();
			_playerNames.Add(inputContent.text);
		}
	}

	public async void CreateTeamHandler()
	{
		var bowlingAlleyTransform = _thirdPageTransform.Find("ChooseAlley");
		var bowlingAlleyComponent = bowlingAlleyTransform.gameObject.GetComponentInChildren<TextMeshProUGUI>();
		int.TryParse(bowlingAlleyComponent.text.Last().ToString(), out var alleyNum);

		Team newTeam = new(_teamName,_teamSize,_maxScores,alleyNum, _playerNames);
		var savedTeam = await UnityClient.Instance.CreateNewTeamAsync(newTeam);
		GameManager.Instance.Teams.Add(savedTeam);

		_currentPage = 0;
		UpdateNavigationButtons();
		_thirdPageTransform.gameObject.SetActive(false);
		_firstPageTransform.gameObject.SetActive(true);

		OnTeamCreated.Invoke();
	}

	private void UpdateNavigationButtons()
	{
		var nextButton = _form.transform.Find("Unity Canvas/Next").gameObject;
		var prevButton = _form.transform.Find("Unity Canvas/Prev").gameObject;

		bool isFirst = _currentPage == 0;
		bool isLast = _currentPage == _pageToGameObject.Count - 1;

		prevButton.SetActive(!isFirst);
		nextButton.SetActive(!isLast);
	}


	private void ResetPlayerFields(Transform playersLabelTransform, Transform inputTransform)
	{
		for (var i = 0; i < _maxPlayerNum; i++)
		{
			playersLabelTransform.GetChild(i).gameObject.SetActive(true);
			inputTransform.GetChild(i).gameObject.SetActive(true);
		}
	}
}
