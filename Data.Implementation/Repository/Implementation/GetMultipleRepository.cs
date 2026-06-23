using Dapper;
using Data.Interface;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Text.Json;

namespace Data.Implementation.Repository.Implementation;

public class GetMultipleRepository(DapperContext _context, ILogger<GetMultipleRepository> _logger) : IGetMultipleRepository
{
	public async Task<dynamic?> GetMultipleAsync<T>(string storedProcedure, T model)
	{
		try
		{
			using var connection = _context.CreateConnection();
			return await connection.QueryMultipleAsync(
				storedProcedure,
				model,
				commandType: CommandType.StoredProcedure);
		}
		catch (Exception ex)
		{
			string modelData = JsonSerializer.Serialize(model, new JsonSerializerOptions { WriteIndented = true });

			_logger?.LogError(ex, "Error in GetMultipleRepository -> GetMultipleAsync, StoredProcedure: {StoredProcedure}, InputModel: {Model}",
		   storedProcedure, modelData);
			return default!;
		}
	}
}
