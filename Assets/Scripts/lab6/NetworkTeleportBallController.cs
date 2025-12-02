using Fusion;
using Fusion.Addons.Physics;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NetworkTeleportBallController : NetworkBehaviour
{
	[SerializeField] private GameObject _balls;

	private readonly List<Vector3> _initialCoords = new();

	public override void Spawned()
	{
		var button = GetComponent<Button>();
		button.onClick.AddListener(RPC_RequestTeleport);

		foreach (Transform ball in _balls.transform)
			_initialCoords.Add(ball.position);

	}


	[Rpc(RpcSources.All, RpcTargets.All)]
	private void RPC_RequestTeleport()
	{
		ResetBallsPosition();
	}

	[Obsolete("Obsolete")]
	private void ResetBallsPosition()
	{
		for (var i = 0; i < _balls.transform.childCount; i++)
		{
			var ball = _balls.transform.GetChild(i);
			var pos = _initialCoords[i];

			var rb = ball.GetComponent<Rigidbody>();
			rb.velocity = Vector3.zero;
			rb.angularVelocity = Vector3.zero;

			ball.transform.position = pos;
			ball.transform.rotation = Quaternion.identity;
		}
	}

	// private void ResetBallsPosition()
	// {
	// 	if (!HasStateAuthority) return;
	//
	// 	for (var i = 0; i < _balls.transform.childCount; i++)
	// 	{
	// 		var ball = _balls.transform.GetChild(i);
	//
	// 		if (ball == null) continue;
	//
	// 		var pos = _initialCoords[i];
	//
	// 		var networkRb = ball.GetComponent<NetworkRigidbody3D>();
	//
	// 		if (networkRb != null)
	// 		{
	// 			networkRb.Rigidbody.linearVelocity = Vector3.zero;
	// 			networkRb.Rigidbody.angularVelocity = Vector3.zero;
	//
	// 			networkRb.transform.position = pos;
	// 			networkRb.transform.rotation = Quaternion.identity;
	//
	// 		}
	// 		else
	// 		{
	// 			var rb = ball.GetComponent<Rigidbody>();
	// 			if (rb != null)
	// 			{
	// 				rb.linearVelocity = Vector3.zero;
	// 				rb.angularVelocity = Vector3.zero;
	// 				rb.position = pos;
	// 				rb.rotation = Quaternion.identity;
	// 			}
	//
	// 			ball.transform.SetPositionAndRotation(pos, Quaternion.identity);
	// 		}
	// 	}
	// }
}

