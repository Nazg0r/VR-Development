using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TeleportBallHandler : MonoBehaviour
{
	[SerializeField] private List<GameObject> _balls;
    [SerializeField] private List<Vector3> _initialCoords;

    [Obsolete("Obsolete")]
    private void Awake()
    {
	    var button = GetComponent<Button>();

		button.onClick.AddListener(ResetBallsPosition);
    }

    [Obsolete("Obsolete")]
    private void ResetBallsPosition()
    {
	    for (var i = 0; i < _balls.Count; i++)
	    {
		    var ball = _balls[i];
		    var pos = _initialCoords[i];

		    var rb = ball.GetComponent<Rigidbody>();
		    rb.velocity = Vector3.zero;
		    rb.angularVelocity = Vector3.zero;

			ball.transform.localPosition = pos;
			ball.transform.localRotation = Quaternion.identity;
		}
	}

}
