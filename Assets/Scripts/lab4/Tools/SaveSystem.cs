using System.IO;
using UnityEngine;

public static class SaveSystem
{
	private static string Path => Application.persistentDataPath + "/save.json";

	public static void Save(TeamSaveDate data)
	{
		string json = JsonUtility.ToJson(data, true);
		File.WriteAllText(Path, json);
	}

	public static TeamSaveDate Load()
	{
		if (!File.Exists(Path))
			return null;

		string json = File.ReadAllText(Path);
		return JsonUtility.FromJson<TeamSaveDate>(json);
	}
}
