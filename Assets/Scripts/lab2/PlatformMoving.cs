using UnityEngine;

public class PlatformMoving : MonoBehaviour
{

	[SerializeField] private float _speed;
    [SerializeField] private float _amplitude;
    private Vector3 _startPosition;

    private void Awake() =>
		_startPosition = transform.position;

    void Update() =>
        transform.position = _startPosition + Vector3.forward * (_speed * Mathf.Sin(Time.time * _speed) * _amplitude);
}
