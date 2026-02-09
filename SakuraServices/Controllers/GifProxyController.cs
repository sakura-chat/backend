using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using SakuraServices.Klipy;
using SakuraServices.Tenor;

namespace SakuraServices.Controllers;

public class GifProxyController(KlipyApi? klipy, TenorApi? tenor, ILogger<GifProxyController> logger) : Controller
{
	private static HttpClient client = new();

	private async Task<string?> GetGifUrl(bool isFullSize, string src, string id, int? width = null, int? height = null,
		bool animated = true)
	{
		switch (src)
		{
			case "klipy":
			{
				if (klipy == null) return null;
				KlipyGifItemsResponse resp;
				if (id.All(char.IsDigit))
				{
					resp = await klipy.GetGifItems(ids: [id]);
				}
				else
				{
					resp = await klipy.GetGifItems(slugs: [id]);
				}

				if (resp.Data.Length == 0) return null;

				Dictionary<string, Format>? fmt = null;
				if (width != null && height != null)
				{
					foreach ((string _, Dictionary<string, Format> value) in resp.Data[0].File)
					{
						if (value["gif"].Width > width && value["gif"].Height > height) continue;
						fmt = value;
						break;
					}
				}

				fmt ??= resp.Data[0].File[isFullSize ? "hd" : "sm"];

				return fmt[animated ? "gif" : "jpg"].Url.ToString();
			}
			case "tenor":
			{
				
				if (tenor == null) return null;
				TenorGif? gif = await tenor!.GetGif(id,
					!animated ? ["preview"] : ["gif", "mediumgif", "tinygif", "nanogif"]);
				TenorGifFormat[]? formats = gif?.MediaFormats.Values.OrderByDescending(x => x.Dims[0]).ToArray();
				if (gif == null || formats == null) return null;
				TenorGifFormat format = formats.First();
				if (!isFullSize)
				{
					foreach (TenorGifFormat fmt in formats)
					{
						if (fmt.Dims[0] >= width && fmt.Dims[1] >= height) continue;
						format = fmt;
						break;
					}
				}
				else
				{
					foreach ((string type, TenorGifFormat fmt) in gif.MediaFormats)
						if (type is "gif_transparent" or "gif")
							format = fmt;
				}

				return format.Url.ToString();
			}
			default:
				throw new IndexOutOfRangeException($"Unknown source {src}");
		}
	}

	[HttpGet("/_matrix/federation/v1/media/download/{mediaId}")]
	[ResponseCache(Duration = 86400, Location = ResponseCacheLocation.Any)]
	public async Task Download(string mediaId)
	{
		logger.LogInformation("Got Download request for {id}", mediaId);
		string[] parts = mediaId.Split("_", 2);
		if (parts.Length != 2)
		{
			Response.StatusCode = 500;
			await JsonSerializer.SerializeAsync(Response.Body, new
			{
				errcode = "M_NOT_YET_UPLOADED",
				error = "Content has not yet been uploaded"
			});
			return;
		}

		try
		{
			string? gifUrl = await GetGifUrl(true, parts[0], parts[1]);
			if (gifUrl == null)
			{
				Response.StatusCode = 500;
				await JsonSerializer.SerializeAsync(Response.Body, new
				{
					errcode = "M_NOT_YET_UPLOADED",
					error = "Content has not yet been uploaded"
				});
				return;
			}

			HttpResponseMessage resp = await client.GetAsync(gifUrl);
			await RespondMixed("{}", resp.Content.Headers.ContentType?.ToString() ?? "application/octet-stream",
				await resp.Content.ReadAsByteArrayAsync());
		}
		catch (Exception e)
		{
			Response.StatusCode = 504;
			logger.LogError(e, "Failed to get gif");
			await JsonSerializer.SerializeAsync(Response.Body, new
			{
				errcode = "M_UNKNOWN",
				error = e.Message
			});
		}
	}

	// We're ignoring the `method` and `timeout_ms` arguments here
	[HttpGet("/_matrix/federation/v1/media/thumbnail/{mediaId}")]
	[ResponseCache(Duration = 86400, Location = ResponseCacheLocation.Any)]
	public async Task Thumbnail(string mediaId, int width, int height, bool animated = true)
	{
		logger.LogInformation("Got Thumbnail request for {id}", mediaId);
		string[] parts = mediaId.Split("_", 2);
		if (parts.Length != 2)
		{
			Response.StatusCode = 500;
			await JsonSerializer.SerializeAsync(Response.Body, new
			{
				errcode = "M_NOT_YET_UPLOADED",
				error = "Content has not yet been uploaded"
			});
			return;
		}

		try
		{
			string? gifUrl = await GetGifUrl(true, parts[0], parts[1], width, height, animated);
			if (gifUrl == null)
			{
				Response.StatusCode = 500;
				await JsonSerializer.SerializeAsync(Response.Body, new
				{
					errcode = "M_NOT_YET_UPLOADED",
					error = "Content has not yet been uploaded"
				});
				return;
			}

			HttpResponseMessage resp = await client.GetAsync(gifUrl);
			await RespondMixed("{}", resp.Content.Headers.ContentType?.ToString() ?? "application/octet-stream",
				await resp.Content.ReadAsByteArrayAsync());
		}
		catch (Exception e)
		{
			Response.StatusCode = 504;
			logger.LogError(e, "Failed to get gif");
			await JsonSerializer.SerializeAsync(Response.Body, new
			{
				errcode = "M_UNKNOWN",
				error = e.Message
			});
		}
	}

	public async Task RespondMixed(string json, string contentType, byte[] data)
	{
		string boundary = $"----boundary{Guid.NewGuid():N}";
		MultipartContent multipartContent = new("mixed", boundary);

		StringContent jsonContent = new(json, new MediaTypeHeaderValue("application/json"));
		multipartContent.Add(jsonContent);

		ByteArrayContent binaryContent = new(data);
		binaryContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);
		binaryContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("inline")
		{
			FileName = "tenor.gif"
		};
		multipartContent.Add(binaryContent);

		Response.ContentType = $"multipart/mixed; boundary={boundary}";
		await multipartContent.CopyToAsync(Response.Body);
	}
}