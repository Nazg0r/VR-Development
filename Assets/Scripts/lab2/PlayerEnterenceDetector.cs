using UnityEngine;

public class PlayerEnterenceDetector : MonoBehaviour
{
	private bool _isActive;

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player")) _isActive = true;
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player")) _isActive = false;
	}

	public bool IsPlayerDetected() => _isActive;
}
