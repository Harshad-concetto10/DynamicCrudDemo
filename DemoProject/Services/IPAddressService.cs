using System.Net;
using System.Net.Sockets;

namespace DemoProject.Services;

public class IPAddressService(IHttpContextAccessor _httpContextAccessor)
{
	public string GetIPAddress()
	{
		var context = _httpContextAccessor.HttpContext;

		if (context == null)
			return "Unknown";

		var ipAddress = context.Request.Headers["X-Forwarded-For"]
			.FirstOrDefault();

		if (!string.IsNullOrWhiteSpace(ipAddress))
		{
			ipAddress = ipAddress.Split(',').FirstOrDefault();
		}
		else
		{
			//ipAddress = context.Connection.RemoteIpAddress?.ToString();
			ipAddress = _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString();
		}

		return ipAddress switch
		{
			"::1" => "127.0.0.1",
			null => "Unknown",
			_ => ipAddress
		};
	}
	public string GetLocalIPAddress()
	{
		try
		{
			return Dns.GetHostEntry(Dns.GetHostName()).AddressList.FirstOrDefault(ip => ip.AddressFamily == AddressFamily.InterNetwork)
		?.ToString() ?? string.Empty;
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}
}
