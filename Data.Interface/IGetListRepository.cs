namespace Data.Interface;

public interface IGetListRepository
{
	Task<IEnumerable<TResult>?> GetListAsync<TResult, T>(string storedProcedure, T model);
}
