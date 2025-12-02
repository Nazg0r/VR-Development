using Fusion;

public class NetworkQuizController : NetworkBehaviour
{
	[Networked] public int CurrentPage { get; set; }
	[Networked, Capacity(10)] public NetworkArray<int> SelectedOptions { get; }

	private QuizManager _quizManager;

	public override void Spawned()
	{
		_quizManager = QuizManager.Instance;
	}

	public void SyncNextPage()
	{
		if (HasStateAuthority)
		{
			if (CurrentPage >= _quizManager.GetPagesCount() - 1) return;

			CurrentPage++;
			RPC_NextPage();
		}
		else RPC_RequestNextPage();
	}

	[Rpc(RpcSources.StateAuthority, RpcTargets.All)]
	private void RPC_NextPage()=>
			_quizManager.GoToNextPage();

	[Rpc(RpcSources.All, RpcTargets.StateAuthority)]
	private void RPC_RequestNextPage() =>
		_quizManager.NextButtonPressedHandler();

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
		_quizManager.GoToPrevPage();

	[Rpc(RpcSources.All, RpcTargets.StateAuthority)]
	private void RPC_RequestPrevPage() =>
		_quizManager.PrevButtonPressedHandler();

	public void SyncResultPage()
	{
		if (HasStateAuthority) RPC_ResultPage();
		else RPC_RequestResultPage();
	}

	[Rpc(RpcSources.StateAuthority, RpcTargets.All)]
	private void RPC_ResultPage() =>
		_quizManager.GoToResultPage();

	[Rpc(RpcSources.All, RpcTargets.StateAuthority)]
	private void RPC_RequestResultPage() =>
		_quizManager.ResultButtonPressedHandler();

	public void SyncTryAgain()
	{
		if (HasStateAuthority)
		{
			CurrentPage = 0;
			RPC_TryAgain();
		}
		else RPC_RequestTryAgain();
	}

	[Rpc(RpcSources.StateAuthority, RpcTargets.All)]
	private void RPC_TryAgain() =>
		_quizManager.TryAgain();

	[Rpc(RpcSources.All, RpcTargets.StateAuthority)]
	private void RPC_RequestTryAgain() =>
		_quizManager.TryAgainButtonPressedHandler();

	public void SyncOptionSelect(int pageIndex, int optionIndex, bool isSelected)
	{
		SelectedOptions.Set(pageIndex, isSelected ? optionIndex : -1);
		RPC_SelectOption(pageIndex, optionIndex, isSelected);
	}

	[Rpc(RpcSources.All, RpcTargets.All)]
	private void RPC_SelectOption(int pageIndex, int optionIndex, bool isSelected) =>
		_quizManager.UpdateOptionSelection(pageIndex, optionIndex, isSelected);
}
