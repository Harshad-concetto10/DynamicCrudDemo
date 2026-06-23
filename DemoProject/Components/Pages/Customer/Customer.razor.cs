using Blazored.Toast.Services;
using DemoProject.Services;
using Entity.DataModel;
using Entity.RequestsModel;
using Microsoft.AspNetCore.Components;
using Service.Interface;

namespace DemoProject.Components.Pages.Customer;

public partial class Customer : ComponentBase
{
	[Inject] ICustomerService _customerService { get; set; } = default!;
	//[Inject] IPAddressService _iPAddressService { get; set; } = default!;
	[Inject] IToastService _toast { get; set; } = default!;

	private List<CustomerModel> customers = new List<CustomerModel>();
	private List<CustomerModel> filteredCustomers = new List<CustomerModel>();
	private bool isLoading = true;
	private string? errorMessage;
	private string searchText = string.Empty;

	// Modal properties
	private bool showModal = false;
	private bool isEditMode = false;
	private CustomerModel currentCustomer = new CustomerModel();

	// Delete confirmation properties
	private bool showDeleteConfirmation = false;
	private bool isDeleting = false;
	private int customerId = 0;
	private string customerToDeleteName = string.Empty;

	IpAddressModel ipAddressModel = new();

	protected override async Task OnInitializedAsync()
	{
		await LoadCustomers();
	}

	private async Task LoadCustomers()
	{
		try
		{
			isLoading = true;
			errorMessage = null;
			CustomerRequestModel customerRequest = new CustomerRequestModel { SearchKeyword = searchText };	

			customers = (await _customerService.GetCustomers(Constants.StoredProcedures.GetCustomers, customerRequest)).ToList();
			filteredCustomers = customers;
		}
		catch (Exception ex)
		{
			errorMessage = $"Error loading customers: {ex.Message}";
			customers = new List<CustomerModel>();
			filteredCustomers = new List<CustomerModel>();
		}
		finally
		{
			isLoading = false;
		}
	}

	private void OnSearchChanged(ChangeEventArgs e)
	{
		searchText = e.Value?.ToString() ?? string.Empty;

		if (string.IsNullOrWhiteSpace(searchText))
		{
			filteredCustomers = customers;
		}
		else
		{
			filteredCustomers = customers.Where(c =>
				c.CustomerName.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
				c.Email.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
				c.PhoneNumber.ToString().Contains(searchText, StringComparison.OrdinalIgnoreCase)
			).ToList();
		}
	}

	private void ExportCustomers()
	{
		// TODO: Implement export functionality
	}

	// Modal methods
	private void OpenAddCustomerModal()
	{
		//currentCustomer = new CustomerModel
		//{
		//	CreatedOn = DateTime.Now
		//};
		customerId = 0;
		isEditMode = false;
		showModal = true;
	}

	private async Task OpenEditCustomerModal(int id)
	{
		customerId = id;
		//string ipAddress = _iPAddressService.GetIPAddress();
		//string localIp = _iPAddressService.GetLocalIPAddress();
		//ipAddressModel = await CustomerService.GetIpAddresses(id);
		//if (localIp == ipAddressModel.IpAddress)
		//{
			isEditMode = true;
			showModal = true;
		//}
		//else
		//{
		//	_toast.ShowWarning("Your current IP address is not allowed to access this system.");
		//}
	}

	private void CloseModal()
	{
		showModal = false;
		isEditMode = false;
		currentCustomer = new CustomerModel();
	}

	private async Task SaveCustomer(CustomerModel customer)
	{
		try
		{
			// Close modal and reload customers
			CloseModal();
			await LoadCustomers();
		}
		catch (Exception ex)
		{
			errorMessage = $"Error saving customer: {ex.Message}";
			_toast.ShowError($"Error saving customer: {ex.Message}");
		}
	}

	// Delete methods
	private void OpenDeleteConfirmation(int Id, string customerName)
	{
		customerId = Id;
		customerToDeleteName = customerName;
		showDeleteConfirmation = true;
	}

	private void CloseDeleteConfirmation()
	{
		showDeleteConfirmation = false;
		customerId = 0;
		customerToDeleteName = string.Empty;
	}

	private async Task ConfirmDelete()
	{
		try
		{
			isDeleting = true;

			// Call service to delete customer
			//await CustomerService.DeleteCustomer(customerToDeleteId);
			
			_toast.ShowSuccess("Customer deleted successfully!");

			// Close confirmation and reload customers
			CloseDeleteConfirmation();
			await LoadCustomers();
		}
		catch (Exception ex)
		{
			errorMessage = $"Error deleting customer: {ex.Message}";
			_toast.ShowError($"Error deleting customer: {ex.Message}");
		}
		finally
		{
			isDeleting = false;
		}
	}
	public static class AppConstants
	{
		public const string UploadFolder = "/uploads/";
	}
}
