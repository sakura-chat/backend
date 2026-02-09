using System.Text.Json;
using System.Text.Json.Nodes;

namespace SakuraServices.Tenor;

public class TenorApi(string apiKey)
{
	private static HttpClient client = new();
	
	public async Task<TenorGif?> GetGif(string id, string[]? mediaFormats = null)
	{
		mediaFormats ??= [];
		HttpResponseMessage resp = await client.GetAsync(
			$"https://tenor.googleapis.com/v2/posts?ids={id}&key={apiKey}&media_filter={string.Join(",", mediaFormats)}");
		resp.EnsureSuccessStatusCode();
		JsonObject response = JsonSerializer.Deserialize<JsonObject>(await resp.Content.ReadAsStringAsync())!;
		JsonArray results = response["results"]?.AsArray() ?? [];

		return results.Count == 0 ? null : results[0].Deserialize<TenorGif>();
	}
}