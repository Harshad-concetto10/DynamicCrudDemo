using Dapper;
using Data.Interface;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Text.Json;

namespace Data.Implementation.Repository.Implementation;

public class AddUpdateRepository(DapperContext _context, ILogger<AddUpdateRepository> _logger) : IAddUpdateRepository
{
	public async Task<TResult?> AddUpdateAsync<TResult, T>(string storedProcedure, T model)
	{
		try
		{
			using var connection = _context.CreateConnection();
			return await connection.ExecuteScalarAsync<TResult>(
				storedProcedure,
				model,
				commandType: CommandType.StoredProcedure);
		}
		catch (Exception ex)
		{
			string modelData = JsonSerializer.Serialize(model, new JsonSerializerOptions { WriteIndented = true });

			_logger?.LogError(ex, "Error in AddUpdateRepository -> AddUpdateAsync, StoredProcedure: {StoredProcedure}, InputModel: {Model}",
		   storedProcedure, modelData);
			return default!;
		}
	}
}
