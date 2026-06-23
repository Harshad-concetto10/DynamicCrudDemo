using Data.Interface;
using Entity.DataModel;
using Entity.RequestsModel;
using Service.Interface;

namespace Service;

public class CustomerService(IAddUpdateRepository _addUpdateRepository, IGetListRepository _getListRepository,
	IGetByIdRepository _getByIdRepository, IDeleteByIdRepository _deleteByIdRepository) : ICustomerService
{
	public async Task<int> AddUpdateCustomer(string storedProcedure, CustomerModel customer)
	{
		try
		{
			return await _addUpdateRepository.AddUpdateAsync<int, CustomerModel>(storedProcedure, customer);
		}
		catch (Exception)
		{
			return 0;
		}
	}
	public async Task<IEnumerable<CustomerModel>> GetCustomers(string storedProcedure, CustomerRequestModel request)
	{
		try
		{
			return await _getListRepository.GetListAsync<CustomerModel, CustomerRequestModel>(storedProcedure, request) ?? new List<CustomerModel>();
		}
		catch (Exception)
		{
			return new List<CustomerModel>();
		}
	}
	public async Task<CustomerModel?> GetCustomerById(string storedProcedure, CustomerByIdRequestModel request)
	{
		try
		{
			return await _getByIdRepository.GetByIdAsync<CustomerModel, CustomerByIdRequestModel>(storedProcedure, request) ?? new CustomerModel();
		}
		catch (Exception)
		{
			return new CustomerModel();
		}
	}
	public async Task<int> DeleteCustomerById(string storedProcedure, CustomerRequestModel request)
	{
		try
		{
			return await _deleteByIdRepository.DeleteByIdAsync<int, CustomerRequestModel>(storedProcedure, request);
		}
		catch (Exception)
		{
			return 0;
		}
	}
}
