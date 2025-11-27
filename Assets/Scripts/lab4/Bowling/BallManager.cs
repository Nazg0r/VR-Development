using System.Linq;
using UnityEngine;
using UnityEngine.Events;

namespace Assets.Scripts.lab4.Bowling
{

	public class BallManager : MonoBehaviour
	{
		public static BallManager Instance { get; private set; }

		public UnityEvent OnBallExitLane;

		[SerializeField] private GameObject ball;
		[SerializeField] private GameObject Alley;

		private bool _hasExited = false;

		private void Awake()
		{
			Instance = this;
		}
		private void OnTriggerExit(Collider other)
		{
			if (other.CompareTag("Bowling Alley"))
			{
				var teams = GameManager.Instance.Teams;
			}
		}

		public void ResetBallExitFlag()
		{
			_hasExited = false;
		}
	}
}
