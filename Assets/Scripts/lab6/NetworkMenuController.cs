using Fusion;
using UnityEngine;

public class NetworkMenuController : NetworkBehaviour
{
	[SerializeField] private NetworkTeamCreationFormController _networkController;
	private MenuManager _menu;

	public override void Spawned()
	{
		_menu = MenuManager.Instance;
	}

	[Rpc(RpcSources.All, RpcTargets.StateAuthority)]
	public void RPC_RequestRemoveAllTeams()
	{
		_networkController.RegisteredTeams.Clear();
		UnityClient.Instance.RemoveAllTeams();
	}

	[Rpc(RpcSources.All, RpcTargets.StateAuthority)]
	public void RPC_ResetFirstBowlingAlley() =>
		_menu.ResetFirstBowlingAlley();

	[Rpc(RpcSources.All, RpcTargets.StateAuthority)]
	public void RPC_ResetSecondBowlingAlley() =>
		_menu.ResetSecondBowlingAlley();

	[Rpc(RpcSources.All, RpcTargets.StateAuthority)]
	public void RPC_ResetThirdBowlingAlley() =>
		_menu.ResetThirdBowlingAlley();

	[Rpc(RpcSources.All, RpcTargets.StateAuthority)]
	public void RPC_ResetAllBowlingAlley() =>
		_menu.ResetAllBowlingAlley();
}