namespace Data.Interface;

public interface IGetByIdRepository
{
	Task<TResult?> GetByIdAsync<TResult, T>(string storedProcedure, T model);
}
