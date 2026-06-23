namespace Data.Interface;

public interface IAddUpdateRepository
{
	Task<TResult?> AddUpdateAsync<TResult, T>(string storedProcedure, T model);
}
