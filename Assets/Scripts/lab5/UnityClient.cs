using System.Collections.Generic;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public class UnityClient : MonoBehaviour
{
	public static UnityClient Instance;

	[SerializeField] private string ServerUrl = "http://localhost:5050/api";
	private static readonly HttpClient client = new();

	private void Awake()
	{
		if (Instance != null && Instance != this)
		{
			Destroy(gameObject);
		}
		Instance = this;
	}

	public async Task<Quiz> GetQuizByNameAsync(string name)
	{
		var response = await client.GetAsync($"{ServerUrl}/quiz/{name}");
		if (!response.IsSuccessStatusCode)
			Debug.LogError("[GetQuizByName] Error: server doesn`t work or incorrect quiz name");

		var json = await response.Content.ReadAsStringAsync();

		var quiz = JsonConvert.DeserializeObject<Quiz>(json);

		return quiz;
	}

	public async Task<Team> CreateNewTeamAsync(Team newTeam)
	{
		var json = JsonConvert.SerializeObject(newTeam);
		var content = new StringContent(json, Encoding.UTF8, "application/json");
		var response = await client.PostAsync($"{ServerUrl}/team", content);

		if (!response.IsSuccessStatusCode)
			Debug.LogError("[CreateNewTeamAsync] Error: server doesn`t work or team creation failed");

		var resultJson = await response.Content.ReadAsStringAsync();

		return JsonConvert.DeserializeObject<Team>(resultJson);
	}

	public async Task<List<Team>> LoadAllTeamsAsync()
	{
		var response = await client.GetAsync($"{ServerUrl}/teams");

		if (!response.IsSuccessStatusCode)
			Debug.LogError("[LoadAllTeamsAsync] Error: server doesn`t work or teams loading failed");

		var resultJson = await response.Content.ReadAsStringAsync();

		return JsonConvert.DeserializeObject<List<Team>>(resultJson);
	}

	public async Task UpdateTeamScoresAsync(string teamId, int newScore)
	{
		var response = await client.PutAsync($"{ServerUrl}/team/{teamId}/{newScore}", null);

		if (!response.IsSuccessStatusCode)
			Debug.LogError("[UpdateTeamScoresAsync] Error: server doesn`t work or score updating failed");
	}

	public async Task RemoveAllTeams()
	{
		var response = await client.DeleteAsync($"{ServerUrl}/teams");

		if (!response.IsSuccessStatusCode)
			Debug.LogError("[RemoveAllTeams] Error: server doesn`t work or teams removing failed");
	}

}
