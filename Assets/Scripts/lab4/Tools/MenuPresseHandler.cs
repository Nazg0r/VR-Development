using UnityEngine;

public class MenuPresseHandler : MonoBehaviour
{
	[SerializeField] private GameObject _menu;
	[SerializeField] private float _distance = 0.5f;

	public void SpawnMenuBeforeUser()
	{
		_menu.SetActive(!_menu.activeSelf);

		if (_menu.activeSelf)
		{
			Transform head = Camera.main.transform;
			Vector3 newPos = head.position + head.forward * _distance;
			newPos.y = head.position.y * 0.9f;

			_menu.transform.position = newPos;

			_menu.transform.rotation = Quaternion.LookRotation(
				newPos - head.position,
				Vector3.up
			);
		}
	}

}
