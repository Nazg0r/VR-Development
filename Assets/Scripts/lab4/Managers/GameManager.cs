using System;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
	public static GameManager Instance { get; private set; }

	public List<TeamInfo> Teams;
	private void Awake()
	{
		if (Instance != null && Instance != this)
		{
			Destroy(gameObject);
			return;
		}
		Instance = this;

		Teams = SaveSystem.Load().Teams;
	}

	private void OnApplicationQuit()
	{
		SaveSystem.Save(new TeamSaveDate(Teams));
	}
}
