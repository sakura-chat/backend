using System.Text;
using System.Web;

namespace SakuraServices.Klipy;

public class KlipyApi(string apiKey)
{
	private HttpClient httpClient = new HttpClient();

	private async Task<T> Get<T>(string url, Dictionary<string, string?>? query = null)
	{
		HttpRequestMessage hrm = new(HttpMethod.Get,
			$"https://api.klipy.com/api/v1/{apiKey}/{url.TrimStart('/')}?" +
			string.Join("&", query?
				.Where(x => x.Value != null)
				.Select(x =>
					HttpUtility.UrlEncode(x.Key) + "=" + HttpUtility.UrlEncode(x.Value)) ?? [])
		);
		HttpResponseMessage resp = await httpClient.SendAsync(hrm);
		KlipyResponse<T>? json = await resp.Content.ReadFromJsonAsync<KlipyResponse<T>>();
		if (json == null)
			throw new Exception("Klipy API returned null response.");
		if (json.Result) return json.Data!;

		if (json.Errors == null) throw new Exception("Klipy API returned result=false");

		StringBuilder sb = new();
		foreach ((string key, string[] values) in json.Errors)
		foreach (string value in values)
			sb.AppendLine($"- [{key}] {value}");
		throw new Exception("Klipy API returned errors:\n" + json.Errors);
	}

	public async Task<KlipyGifItemsResponse> GetGifItems(string[]? ids = null, string[]? slugs = null) => await Get<KlipyGifItemsResponse>(
		"/gifs/items", new Dictionary<string, string?>
		{
			["ids"] = ids != null ? string.Join(",", ids) : null,
			["slugs"] = slugs != null ? string.Join(",", slugs) : null
		});
}

class KlipyResponse<T>
{
	public bool Result { get; set; }
	public T? Data { get; set; }
	public Dictionary<string, string[]>? Errors { get; set; }
}