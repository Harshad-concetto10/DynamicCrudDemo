namespace Data.Interface;

public interface IDeleteByIdRepository
{
	Task<TResult?> DeleteByIdAsync<TResult, T>(string storedProcedure, T model);
}
