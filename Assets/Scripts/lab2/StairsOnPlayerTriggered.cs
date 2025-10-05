using UnityEngine;

public class StairsOnPlayerTriggered : MonoBehaviour
{
	[SerializeField] private GameObject _stairs;
	[SerializeField] private Vector3 _position;
	[SerializeField] private Quaternion _rotation;

	private bool isCreated;

	private void OnTriggerEnter(Collider other)
	{
		if (isCreated || !other.CompareTag("Player")) return;

		Instantiate(_stairs, _position, _rotation);
		isCreated = true;
	}
}
