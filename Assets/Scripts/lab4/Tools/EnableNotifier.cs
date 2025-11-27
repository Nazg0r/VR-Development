using UnityEngine;
using UnityEngine.Events;

public class EnableNotifier : MonoBehaviour
{
	public UnityEvent OnEnabled;
	public UnityEvent OnDisabled;

	private void OnEnable()
	{
		OnEnabled.Invoke();
	}

	private void OnDisable()
	{
		OnDisabled.Invoke();
	}
}