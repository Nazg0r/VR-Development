using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TeamCreationFormHandler : MonoBehaviour
{
	public static TeamCreationFormHandler Instance { get; private set; }

	[SerializeField] private GameObject _form;
	[SerializeField] private NetworkTeamCreationFormController _networkController;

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

	private Transform _teamNameDropdown;
	private Transform _teamSizeSlider;
	private Transform _maxScoreDropdown;
	private Transform _bowlingAlleyDropdown;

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

		_teamNameDropdown = _firstPageTransform.Find("TeamName");
		_teamSizeSlider = _firstPageTransform.Find("TeamSize");
		_maxScoreDropdown = _firstPageTransform.Find("MaxScore");
		_bowlingAlleyDropdown = _thirdPageTransform.Find("ChooseAlley");
	}

	void Start()
    {
		TouchScreenKeyboard.hideInput = false;
	}

	public int GetPagesCount() => _pageToGameObject.Count;
	public void NextButtonPressedHandler()
	{
		if (_networkController != null)
			_networkController.SyncNextPage();
	}

	public void GoToNextPage()
	{
		var currentPage = _networkController.CurrentPage;
		_pageToGameObject[currentPage - 1].SetActive(false);
		_pageToGameObject[currentPage].SetActive(true);
		UpdateNavigationButtons();
	}

	public void PrevButtonPressedHandler()
	{
		if (_networkController != null)
			_networkController.SyncPrevPage();
	}

	public void GoToPrevPage()
	{
		var currentPage = _networkController.CurrentPage;
		_pageToGameObject[currentPage + 1].SetActive(false);
		_pageToGameObject[currentPage].SetActive(true);
		UpdateNavigationButtons();
	}

	public void SecondPageEnabledHandler()
	{
		var playersLabelTransform = _secondPageTransform.Find("Players");
		var inputTransform = _secondPageTransform.Find("Inputs");

		ResetPlayerFields(playersLabelTransform, inputTransform);
		for (var i = _networkController.TeamSize; i < _maxPlayerNum; i++)
		{
			playersLabelTransform.GetChild(i).gameObject.SetActive(false);
			inputTransform.GetChild(i).gameObject.SetActive(false);
		}
	}

	public void SecondPageDisabledHandler()
	{
		_playerNames.Clear();

		var inputTransform = _secondPageTransform.Find("Inputs");

		for (int i = 0; i < _networkController.TeamSize; i++)
		{
			var inputField = inputTransform.GetChild(i);
			var inputContent = inputField.GetComponentInChildren<TMP_InputField>();
			_playerNames.Add(inputContent.text);
		}
	}

	public void CreateTeamHandler() =>
		_networkController.RPC_RequestCreateTeam();

	public void ResetRegisterForm()
	{
		UpdateNavigationButtons();
		_thirdPageTransform.gameObject.SetActive(false);
		_firstPageTransform.gameObject.SetActive(true);
	}

	public async Task CreateNewTeam()
	{
		var teamName = _networkController.SelectedTeamName;
		var teamSize = _networkController.TeamSize;
		var maxScore = _networkController.SelectedMaxScore;
		int.TryParse(_networkController.SelectedBowlingAlley.Last().ToString(), out var alleyNum);

		Team newTeam = new(teamName, teamSize, maxScore, alleyNum, _playerNames);
		var savedTeam = await UnityClient.Instance.CreateNewTeamAsync(newTeam);
		_networkController.RegisteredTeams.Add(savedTeam.ToNetworkTeam());
	}

	public void TeamNameSelectedHandler()
	{
		var teamNameComponent = _teamNameDropdown.gameObject.GetComponentInChildren<TextMeshProUGUI>();
		var teamName = teamNameComponent.text;

		_networkController.Rpc_SelectTeamNameOption(teamName);
	}

	public void MaxScoreSelectedHandler()
	{
		var maxScoreComponent = _maxScoreDropdown.gameObject.GetComponentInChildren<TextMeshProUGUI>();
		int.TryParse(maxScoreComponent.text, out var maxScore);

		_networkController.Rpc_SelectMaxScoreOption(maxScore);
	}

	public void TeamSizeChangedHandler()
	{
		var teamSizeComponent = _teamSizeSlider.gameObject.GetComponentInChildren<Slider>();
		var teamSize = (int)teamSizeComponent.value;

		_networkController.Rpc_ChangeTeamSize(teamSize);
	}

	public void BowlingAlleySelectedHandler()
	{
		var bowlingAlleyComponent = _bowlingAlleyDropdown.gameObject.GetComponentInChildren<TextMeshProUGUI>();
		var bowlingAlley = bowlingAlleyComponent.text;

		_networkController.Rpc_SelectBowlingAlleyOption(bowlingAlley);
	}

	private void UpdateNavigationButtons()
	{
		var nextButton = _form.transform.Find("Unity Canvas/Next").gameObject;
		var prevButton = _form.transform.Find("Unity Canvas/Prev").gameObject;

		bool isFirst = _networkController.CurrentPage == 0;
		bool isLast = _networkController.CurrentPage == _pageToGameObject.Count - 1;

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

	public void RefreshTeamNameDropDownContent() =>
		SelectDropdownToggle(_teamNameDropdown, _networkController.SelectedTeamName);

	public void RefreshMaxScoreDownContent() =>
		SelectDropdownToggle(_maxScoreDropdown, _networkController.SelectedMaxScore.ToString());

	public void RefreshTeamSizeSlider()
	{
		var maxScore = _networkController.TeamSize;
		var teamSizeComponent = _teamSizeSlider.gameObject.GetComponentInChildren<Slider>();
		teamSizeComponent.value = maxScore;
	}

	public void RefreshBowlingAlleyDropDownContent() =>
		SelectDropdownToggle(_bowlingAlleyDropdown, _networkController.SelectedBowlingAlley);

	private void SelectDropdownToggle(Transform dropdownRoot, string targetValue)
	{
		var optionsList = dropdownRoot.Find("DropDownList");
		if (optionsList == null) return;

		foreach (var toggle in optionsList.GetComponentsInChildren<Toggle>(true))
		{
			var label = toggle.GetComponentInChildren<TextMeshProUGUI>();

			if (label == null || label.text != targetValue) continue;

			toggle.isOn = true;
			return;
		}
	}
}
