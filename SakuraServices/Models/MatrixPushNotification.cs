using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace SakuraServices.Models;

public class MatrixPushNotification
{
	public MatrixNotification Notification { get; set; }
}

public class MatrixNotification
{
	public JsonObject? Content { get; set; }
	public MatrixNotificationCounts Counts { get; set; }
	public MatrixNotificationDevice[] Devices { get; set; }
	[JsonPropertyName("event_id")] public string? EventId { get; set; }
	[JsonPropertyName("prio")] public string Priority { get; set; } = "high";
	[JsonPropertyName("room_alias")] public string? RoomAlias { get; set; }
	[JsonPropertyName("room_id")] public string? RoomId { get; set; }
	[JsonPropertyName("room_name")] public string? RoomName { get; set; }
	public string? Sender { get; set; }
	[JsonPropertyName("sender_display_name")] public string? SenderDisplayName { get; set; }
	public string? Type { get; set; }
	[JsonPropertyName("user_is_target")] public bool UserIsTarget { get; set; }
}

public class MatrixNotificationCounts
{
	[JsonPropertyName("missed_calls")] public int? MissedCalls { get; set; }
	public int? Unread { get; set; }
}

public class MatrixNotificationDevice
{
	[JsonPropertyName("app_id")] public string AppId { get; set; }
	public MatrixPusherData? Data { get; set; }
	[JsonPropertyName("pushkey")] public string PushKey { get; set; }
	[JsonPropertyName("pushkey_ts")] public int PushKeyTimestamp { get; set; }
}

public class MatrixPusherData
{
	public string? Format { get; set; }
}

public class MatrixPushNotificationResponse
{
	public string[] Rejected { get; set; }
}