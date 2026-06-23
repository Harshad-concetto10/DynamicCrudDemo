using Dapper;
using Data.Interface;
using Microsoft.Extensions.Logging;

namespace Data.Implementation.Repository.Implementation;

public class GetListRepository(DapperContext _context, ILogger<GetListRepository> _logger) : IGetListRepository
{
	public async Task<IEnumerable<TResult>?> GetListAsync<TResult, T>(string storedProcedure, T model)
	{
		try
		{
			using var connection = _context.CreateConnection();
			return await connection.QueryAsync<TResult>(
				storedProcedure,
				model,
				commandType: System.Data.CommandType.StoredProcedure);
		}
		catch (Exception ex)
		{
			string modelData = System.Text.Json.JsonSerializer.Serialize(model, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
			_logger?.LogError(ex, "Error in GetListRepository -> GetListAsync, StoredProcedure: {StoredProcedure}, InputModel: {Model}",
		   storedProcedure, modelData);
			return null;
		}
	}
}
