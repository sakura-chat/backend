using System.Text.Json.Serialization;

namespace SakuraServices.Tenor;

public class TenorGif
{
	[JsonPropertyName("id")] public string Id { get; set; }
	[JsonPropertyName("title")] public string Title { get; set; }
	[JsonPropertyName("media_formats")] public Dictionary<string, TenorGifFormat> MediaFormats { get; set; }
	[JsonPropertyName("created")] public double Created { get; set; }
	[JsonPropertyName("itemurl")] public Uri Itemurl { get; set; }
	[JsonPropertyName("url")] public Uri Url { get; set; }
	[JsonPropertyName("tags")] public string[] Tags { get; set; }
	[JsonPropertyName("flags")] public string[] Flags { get; set; }
	[JsonPropertyName("hasaudio")] public bool Hasaudio { get; set; }

	[JsonPropertyName("content_description")]
	public string ContentDescription { get; set; }

	[JsonPropertyName("content_description_source")]
	public string ContentDescriptionSource { get; set; }
}

public class TenorGifFormat
{
	[JsonPropertyName("url")] public Uri Url { get; set; }
	[JsonPropertyName("duration")] public double Duration { get; set; }
	[JsonPropertyName("preview")] public string Preview { get; set; }
	[JsonPropertyName("dims")] public long[] Dims { get; set; }
	[JsonPropertyName("size")] public long Size { get; set; }
}