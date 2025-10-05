using UnityEngine;

public class SkeletonAnimationController : MonoBehaviour
{
	private readonly int _isWalking = Animator.StringToHash("isWalking");
	private readonly int _isRunning = Animator.StringToHash("isRunning");
	private readonly int _isJumping = Animator.StringToHash("isJumping");

	private Animator _animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
	    var isWalking = _animator.GetBool(_isWalking);
	    var isRunning = _animator.GetBool(_isWalking);
	    var isJumping = _animator.GetBool(_isWalking);

	    var forwardPressed = Input.GetKey("w");
	    var runPressed = Input.GetKey("left shift");
	    var jumpPressed = Input.GetKey("space");

		if (forwardPressed && !isWalking)
            _animator.SetBool(_isWalking, true);

		if (runPressed && !isRunning)
			_animator.SetBool(_isRunning, true);

	    if (jumpPressed && !isJumping)
		    _animator.SetBool(_isJumping, true);

	    if (!forwardPressed && isWalking)
		    _animator.SetBool(_isWalking, false);

	    if (!runPressed && isRunning)
		    _animator.SetBool(_isRunning, false);

	    if (!jumpPressed && isJumping)
		    _animator.SetBool(_isJumping, false);
	}
}
