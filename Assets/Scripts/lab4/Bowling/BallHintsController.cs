using Oculus.Interaction;
using TMPro;
using UnityEngine;
public class BallHintsController : MonoBehaviour
{
	[SerializeField] private GameObject _hintPrefab;
	[SerializeField] private float _verticalOffset = 0.2f;

	private RayInteractable _interactable;
	private Camera _camera;

	private void Awake()
	{
		_interactable = GetComponentInChildren<RayInteractable>();
		_camera = Camera.main;

		SetHintMassLabel();

		_hintPrefab.SetActive(false);
	}

	private void Update()
	{
		bool isHover = _interactable.State == InteractableState.Hover;
		_hintPrefab.SetActive(isHover);

		if (isHover)
		{
			UpdateHintPosition();
		}
	}

	private void UpdateHintPosition()
	{
		Vector3 targetPos = transform.position + Vector3.up * _verticalOffset;
		_hintPrefab.transform.position = targetPos;

		if (!_camera) return;

		_hintPrefab.transform.LookAt(_camera.transform);
		_hintPrefab.transform.Rotate(0, 180, 0);
	}

	private void SetHintMassLabel()
	{
		var rb = GetComponent<Rigidbody>();
		var mass = rb.mass;

		Transform subtitle = _hintPrefab.transform.Find("Unity Canvas/Tooltip (1)/Elements/Text/Subtitle");
		var text = subtitle.gameObject.GetComponent<TextMeshProUGUI>();
		text.text = $"{mass} kg";
	}
}
