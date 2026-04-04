using System.Text.Json;
using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Microsoft.AspNetCore.Mvc;
using SakuraServices.Models;

namespace SakuraServices.Controllers;

[ApiController]
public class FcmPushController(ILogger<FcmPushController> logger, FirebaseApp firebase) : ControllerBase
{
	[HttpPost("/_matrix/push/v1/notify")]
	public async Task<MatrixPushNotificationResponse> PushNotify([FromBody] MatrixPushNotification notification)
	{
		logger.LogInformation(JsonSerializer.Serialize(notification));
		List<string> rejectedPushKeys = [];
		foreach (MatrixNotificationDevice device in notification.Notification.Devices)
		{
			try
			{
				await FirebaseMessaging.GetMessaging(firebase).SendAsync(new Message
				{
					Token = device.PushKey,
					Data = new Dictionary<string, string>
					{
						["eventId"] = notification.Notification.EventId ?? "null",
						["roomId"] = notification.Notification.RoomId ?? "null",
						["missedCalls"] = (notification.Notification.Counts.MissedCalls ?? 0).ToString(),
						["unread"] = (notification.Notification.Counts.Unread ?? 0).ToString(),
					},
					Android = new AndroidConfig
					{
						Priority = Priority.High
					}
				});
			}
			catch (Exception e)
			{
				// we explode
				logger.LogError(e, "Failed to push notification to app {appId} with PushKey {pushKey}", device.AppId,
					device.PushKey);
				rejectedPushKeys.Add(device.AppId);
			}
		}

		return new MatrixPushNotificationResponse
		{
			Rejected = rejectedPushKeys.ToArray()
		};
	}
}