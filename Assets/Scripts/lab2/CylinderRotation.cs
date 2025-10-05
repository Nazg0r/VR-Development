using UnityEngine;

public class CylinderRotation : MonoBehaviour
{
	[SerializeField] private float _rotationSpeed = 1.0f;
	[SerializeField] private PlayerEnterenceDetector _detector;
	private float _degreesPerFrame = 10f;

	private void Awake()
	{
		_detector = FindFirstObjectByType<PlayerEnterenceDetector>();
	}

	private void FixedUpdate()
	{
		if (_detector.IsPlayerDetected())
		{
			Vector3 direction = Vector3.right * (_degreesPerFrame * (_rotationSpeed * Time.fixedDeltaTime));  
			transform.Rotate(direction);
		}
	}
}
