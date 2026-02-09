using System.Text.Json.Serialization;

namespace SakuraServices.Klipy;

public class KlipyGifItemsResponse
{
	[JsonPropertyName("data")]
	public GifItem[] Data { get; set; }

	[JsonPropertyName("meta")]
	public Meta Meta { get; set; }
}

public class GifItem
{
	[JsonPropertyName("id")]
	public long Id { get; set; }

	[JsonPropertyName("slug")]
	public string Slug { get; set; }

	[JsonPropertyName("title")]
	public string Title { get; set; }

	[JsonPropertyName("file")]
	public Dictionary<string, Dictionary<string, Format>> File { get; set; }

	[JsonPropertyName("tags")]
	public object[] Tags { get; set; }

	[JsonPropertyName("type")]
	public string Type { get; set; }

	[JsonPropertyName("blur_preview")]
	public string BlurPreview { get; set; }
}

public class Format
{
	[JsonPropertyName("url")]
	public Uri Url { get; set; }

	[JsonPropertyName("width")]
	public long Width { get; set; }

	[JsonPropertyName("height")]
	public long Height { get; set; }

	[JsonPropertyName("size")]
	public long Size { get; set; }
}

public class Meta
{
}