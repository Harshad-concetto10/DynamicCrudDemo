using Entity.DataModel;
using Entity.RequestsModel;

namespace Service.Interface;

public interface ICustomerService
{
	Task<int> AddUpdateCustomer(string storedProcedure, CustomerModel customer);
	Task<CustomerModel?> GetCustomerById(string storedProcedure, CustomerByIdRequestModel request);
	Task<IEnumerable<CustomerModel>> GetCustomers(string storedProcedure, CustomerRequestModel request);
	Task<int> DeleteCustomerById(string storedProcedure, CustomerRequestModel request);
}
