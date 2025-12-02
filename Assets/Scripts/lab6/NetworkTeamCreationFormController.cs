using System.Linq;
using Fusion;
using UnityEngine;

public class NetworkTeamCreationFormController : NetworkBehaviour
{
	[Networked] public int CurrentPage { get; set; }

	[OnChangedRender(nameof(OnTeamSelectionChanged))]
	[Networked] public string SelectedTeamName { get; private set; }


	[OnChangedRender(nameof(OnMaxScoreSelectionChanged))]
	[Networked] public int SelectedMaxScore { get; private set; }

	[OnChangedRender(nameof(OnTeamSizeChanged))]
	[Networked] public int TeamSize { get; private set; }

	[OnChangedRender(nameof(OnBowlingAlleySelectionChanged))]
	[Networked] public string SelectedBowlingAlley { get; private set; }

	[Networked, Capacity(8), OnChangedRender(nameof(OnTeamCountChanged))]
	public NetworkLinkedList<NetworkTeam> RegisteredTeams => default;


	private TeamCreationFormHandler _teamCreation;
	public override void Spawned()
	{
		_teamCreation = TeamCreationFormHandler.Instance;

		if (HasStateAuthority)
		{
			TeamSize = 2;
			SelectedMaxScore = 200;
			SelectedTeamName = "Pink Rabbits";
			SelectedBowlingAlley = "Bowling alley 1";

			foreach (var team in GameManager.Instance.Teams)
				RegisteredTeams.Add(team.ToNetworkTeam());
		}
		else
		{
			OnTeamCountChanged();
			_teamCreation.RefreshTeamNameDropDownContent();
			_teamCreation.RefreshMaxScoreDownContent();
			_teamCreation.RefreshTeamSizeSlider();
			_teamCreation.RefreshBowlingAlleyDropDownContent();

		}
	}

	public void OnTeamSelectionChanged() =>
		_teamCreation.RefreshTeamNameDropDownContent();

	[Rpc(RpcSources.All, RpcTargets.StateAuthority)]
	public void Rpc_SelectTeamNameOption(string teamName)
	{
		SelectedTeamName = teamName;
	}

	public void OnMaxScoreSelectionChanged() =>
		_teamCreation.RefreshMaxScoreDownContent();

	[Rpc(RpcSources.All, RpcTargets.StateAuthority)]
	public void Rpc_SelectMaxScoreOption(int maxScore) =>
		SelectedMaxScore = maxScore;

	public void OnTeamSizeChanged() =>
		_teamCreation.RefreshTeamSizeSlider();

	[Rpc(RpcSources.All, RpcTargets.StateAuthority)]
	public void Rpc_ChangeTeamSize(int teamSize) =>
		TeamSize = teamSize;

	public void OnBowlingAlleySelectionChanged() =>
		_teamCreation.RefreshBowlingAlleyDropDownContent();

	[Rpc(RpcSources.All, RpcTargets.StateAuthority)]
	public void Rpc_SelectBowlingAlleyOption(string bowlingAlley) =>
		SelectedBowlingAlley = bowlingAlley;

	public void SyncNextPage()
	{
		if (HasStateAuthority)
		{
			if (CurrentPage >= _teamCreation.GetPagesCount() - 1) return;

			CurrentPage++;
			RPC_NextPage();
		}
		else RPC_RequestNextPage();
	}

	[Rpc(RpcSources.StateAuthority, RpcTargets.All)]
	private void RPC_NextPage() =>
		_teamCreation.GoToNextPage();

	[Rpc(RpcSources.All, RpcTargets.StateAuthority)]
	private void RPC_RequestNextPage() =>
		_teamCreation.NextButtonPressedHandler();

	public void SyncPrevPage()
	{
		if (HasStateAuthority)
		{
			if (CurrentPage <= 0) return;

			CurrentPage--;
			RPC_PrevPage();
		}
		else RPC_RequestPrevPage();
	}

	[Rpc(RpcSources.StateAuthority, RpcTargets.All)]
	private void RPC_PrevPage() =>
		_teamCreation.GoToPrevPage();

	[Rpc(RpcSources.All, RpcTargets.StateAuthority)]
	private void RPC_RequestPrevPage() =>
		_teamCreation.PrevButtonPressedHandler();

	public void OnTeamCountChanged()
	{
		BowlingManager.Instance.TrackNewTeam(RegisteredTeams.Select(rt => rt.ToTeam()));
		RatingBoradManager.Instance.UpdateRatingTable();
	}

	[Rpc(RpcSources.All, RpcTargets.StateAuthority)]
	public async void RPC_RequestCreateTeam()
	{
		CurrentPage = 0;
		await _teamCreation.CreateNewTeam();
		RPC_TeamCreated();
	}

	[Rpc(RpcSources.StateAuthority, RpcTargets.All)]
	public void RPC_TeamCreated() =>
		_teamCreation.ResetRegisterForm();

	[Rpc(RpcSources.All, RpcTargets.StateAuthority)]
	public async void RPC_UpdateTotalTeamScore(NetworkTeam team)
	{
		var networkTeam = RegisteredTeams.First(t => t.Id == team.Id);
		var index = RegisteredTeams.IndexOf(networkTeam);
		networkTeam.TotalScore++;
		RegisteredTeams.Set(index, networkTeam);
		await UnityClient.Instance.UpdateTeamScoresAsync(team.Id.Value, networkTeam.TotalScore);
	}
}