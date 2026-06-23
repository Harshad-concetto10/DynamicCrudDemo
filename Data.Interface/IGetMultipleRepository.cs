namespace Data.Interface;

public interface IGetMultipleRepository
{
	Task<dynamic?> GetMultipleAsync<T>(string storedProcedure, T model);
}
