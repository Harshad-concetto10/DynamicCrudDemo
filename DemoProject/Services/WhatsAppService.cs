using Microsoft.Playwright;
namespace DemoProject.Services;

public class WhatsAppService
{
	public async Task SendMessage()
	{
		try
		{
			using var playwright = await Playwright.CreateAsync();

			await using var browser =
				await playwright.Chromium.LaunchAsync(
					new BrowserTypeLaunchOptions
					{
						Headless = false
					});

			var context =
				await browser.NewContextAsync(
					new BrowserNewContextOptions
					{
						StorageStatePath = "whatsapp.json"
					});

			var page = await context.NewPageAsync();

			await page.GotoAsync("https://web.whatsapp.com");

			// First time only
			Console.WriteLine("Scan QR Code");
			Console.ReadLine();

			// Save login session
			await context.StorageStateAsync(
				new BrowserContextStorageStateOptions
				{
					Path = "whatsapp.json"
				});

			string phone = "919876543210";
			string message = "Hello Customer";

			string url =
				$"https://web.whatsapp.com/send?phone={phone}&text={Uri.EscapeDataString(message)}";

			await page.GotoAsync(url);

			await page.WaitForTimeoutAsync(5000);

			// Send message automatically
			await page.Keyboard.PressAsync("Enter");

			Console.WriteLine("Message Sent");

			await page.WaitForTimeoutAsync(3000);
		}
		catch (Exception)
		{

		}
		
	}
}
