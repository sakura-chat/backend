using Microsoft.AspNetCore.Mvc;

namespace SakuraServices.Controllers;

[ApiController]
public class WellKnownController : Controller
{
	[HttpGet("/.well-known/matrix/server")]
	public IActionResult Server()
	{
		return Json(new Dictionary<string, object>()
		{
			["m.server"] = Request.Host + ":443",
			["m.homeserver"] = new
			{
				base_url = "https://" + Request.Host
			},
			["contacts"] = new object[]
			{
				new
				{
					matrix_id = "@kuylar:kuylar.dev",
					email_address = "kuylar@kuylar.dev",
					role = "m.role.admin"
				}
			}
		});
	}
}