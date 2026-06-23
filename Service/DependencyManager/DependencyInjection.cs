using Data.Implementation.Repository.Implementation;
using Data.Interface;
using Microsoft.Extensions.DependencyInjection;
using Service.Interface;

namespace Service.DependencyManager;

public static class DependencyInjection
{
	public static IServiceCollection AddServices(this IServiceCollection services)
	{
		services.AddScoped<IAddUpdateRepository, AddUpdateRepository>();
		services.AddScoped<IGetListRepository, GetListRepository>();
		services.AddScoped<IGetByIdRepository, GetByIdRepository>();
		services.AddScoped<IDeleteByIdRepository, DeleteByIdRepository>();
		services.AddScoped<IGetMultipleRepository, GetMultipleRepository>();


		services.AddScoped<ICustomerService, CustomerService>();
		return services;
	}

}
