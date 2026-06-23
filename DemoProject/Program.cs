using Microsoft.Extensions.DependencyInjection;
using Blazored.Toast;
using Data.Implementation.Repository;
using Data.Interface;
using DemoProject.Components;
using DemoProject.Services;
using MudBlazor.Services;
using Radzen;
using Service;
using Service.Interface;
using Service.DependencyManager;

public partial class Program
{
	private static void Main(string[] args)
	{
		var builder = WebApplication.CreateBuilder(args);

		// Add services to the container.
		builder.Services.AddRazorComponents()
			.AddInteractiveServerComponents();

		// Add Radzen services
		builder.Services.AddRadzenComponents();
		builder.Services.AddBlazoredToast();
		builder.Services.AddMudServices();

		// Get PostgreSQL connection string
		//var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

		// Register Repository and Service with Dependency Injection
		builder.Services.AddServices();
		builder.Services.AddScoped(sp =>
		{
			return new DapperContext(builder.Configuration.GetConnectionString("DefaultConnection")!);
		});

		builder.Services.AddHttpContextAccessor();
		builder.Services.AddScoped<IPAddressService>();
		builder.Services.AddScoped<WhatsAppService>();

		var app = builder.Build();

		// Configure the HTTP request pipeline.
		if (!app.Environment.IsDevelopment())
		{
			app.UseExceptionHandler("/Error", createScopeForErrors: true);
			// The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
			app.UseHsts();
		}
		app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
		app.UseHttpsRedirection();

		app.UseAntiforgery();

		app.MapStaticAssets();
		app.MapRazorComponents<App>()
			.AddInteractiveServerRenderMode();

		app.Run();
	}
}