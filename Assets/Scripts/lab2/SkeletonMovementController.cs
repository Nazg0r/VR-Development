using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class SkeletonMovementController : MonoBehaviour
{
	[Header("Movement")]
	[SerializeField] private float _moveSpeed = 5.0f;
	[SerializeField] private float _jumpHeight = 1.0f;

	[Header("Camera")]
	[SerializeField] private Transform _cameraTransform;

	[Header("Check Box")]
	[SerializeField] private Vector3 _castBoxSize;
	[SerializeField] private float _maxCastDistance;

	private readonly float _gravity = -9.81f;

	private InputAction _moveAction;
	private InputAction _jumpAction;
	private CharacterController _characterController;
	private LayerMask _groundLayerMask;

	private Vector2 _inputDirection;
	private bool _isJumpPressed;
	private Vector3 _velocity;
	private bool _isGrounded;
	private float _xRotation;

	private void Awake()
	{
		_moveAction = InputSystem.actions.FindAction("Move");
		_jumpAction = InputSystem.actions.FindAction("Jump");
		_characterController = GetComponent<CharacterController>();
		_groundLayerMask = LayerMask.GetMask("Ground", "Ground");
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
	}

	void Start() =>
		_jumpAction.performed += PerformJump;

	private void FixedUpdate()
	{
		var deltaTime = Time.fixedDeltaTime;
		Move(deltaTime);
		Jump(deltaTime);
	}

	void Update() {
		_inputDirection = _moveAction.ReadValue<Vector2>();
		transform.localRotation = Quaternion.Euler(0f, _cameraTransform.rotation.eulerAngles.y, 0f);
	}

	private void PerformJump(InputAction.CallbackContext obj) =>
		_isJumpPressed = true;

	private void Move(float deltaTime)
	{
		var move = transform.right * _inputDirection.x
		           + transform.forward * _inputDirection.y;

		_characterController.Move(move * (_moveSpeed * deltaTime));
	}

	private void Jump(float deltaTime)
	{
		_isGrounded = IsGrounded();
		if (_isGrounded && _velocity.y < 0)
			_velocity.y = -2f;

		if (_isGrounded && _isJumpPressed)
		{
			_velocity.y = Mathf.Sqrt(_jumpHeight * -2f * _gravity);
			_isJumpPressed = false;
		}

		_velocity.y += _gravity * deltaTime;
		_characterController.Move(_velocity * deltaTime);
	}

	private bool IsGrounded() =>
		Physics.BoxCast(
			transform.position + Vector3.up * 0.1f,
			_castBoxSize,
			Vector3.down,
			Quaternion.identity,
			_maxCastDistance,
			_groundLayerMask
		);

	private void OnDrawGizmos() => 
		Gizmos.DrawWireCube(transform.position, _castBoxSize);

	private void OnDestroy()
	{
		if (_jumpAction != null)
			_jumpAction.performed -= PerformJump;
	}
}
