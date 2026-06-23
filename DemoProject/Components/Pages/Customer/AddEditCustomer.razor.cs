using Blazored.Toast.Services;
using DemoProject.Services;
using Entity.DataModel;
using Entity.RequestsModel;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Service.Interface;
using System.Data;

namespace DemoProject.Components.Pages.Customer;

public partial class AddEditCustomer : ComponentBase
{

	[Parameter]
	public bool IsEditMode { get; set; }

	[Parameter] public int CustomerId { get; set; }
	public CustomerModel customerModel { get; set; } = new CustomerModel();

	[Parameter]
	public EventCallback OnClose { get; set; }

	[Parameter]
	public EventCallback<CustomerModel> OnSave { get; set; }

	private bool IsSaving { get; set; }
	private string? ErrorMessage { get; set; }
	private string? SuccessMessage { get; set; }
	List<DropDownModel> products = new List<DropDownModel>();
	//[Inject] IProductService _productService { get; set; } = default!;
	[Inject] ICustomerService _customerService { get; set; } = default!;
	[Inject] WhatsAppService _whatsAppService { get; set; } = default!;
	[Inject] IToastService _toastService { get; set; } = default!;
	[Inject]
	private IWebHostEnvironment Environment { get; set; } = default!;

	//[Inject] IAddUpdateService _addUpdateService { get; set; } = default!;

	protected override async Task OnInitializedAsync()
	{
		//await LoadProductDropdown();
		if (CustomerId > 0)
		{
			await BindCustomer();
		}
	}
	private async Task HandleSave()
	{
		try
		{
			// Validation
			if (string.IsNullOrWhiteSpace(customerModel.CustomerName))
			{
				ErrorMessage = "Customer name is required.";
				_toastService.ShowError("Customer name is required.");
				return;
			}

			if (string.IsNullOrWhiteSpace(customerModel.Email))
			{
				ErrorMessage = "Email is required.";
				_toastService.ShowError("Email is required.");
				return;
			}

			//if (string.IsNullOrWhiteSpace(CustomerModel.PhoneNumber))
			//{
			//    ErrorMessage = "Phone number is required.";
			//    return;
			//}

			// Basic email validation
			if (!customerModel.Email.Contains("@"))
			{
				ErrorMessage = "Please enter a valid email address.";
				_toastService.ShowError("Please enter a valid email address.");
				return;
			}

			IsSaving = true;
			ErrorMessage = null;
			//await _whatsAppService.SendMessage();

			// Call service to add/update customer
			//await _customerService.AddUpdateCustomer(customerModel);
			//DataTable dtCustomers = customerModel.ProductIds.ToIdDataTable();
			//customerModel.ProductIds = dtCustomers.AsTableValuedParameter("IdType");

			var customerId = await _customerService.AddUpdateCustomer(Constants.StoredProcedures.AddUpdateCustomer, customerModel);

			// Call parent save method
			await OnSave.InvokeAsync(customerModel);

			SuccessMessage = "Customer saved successfully!";
			_toastService.ShowSuccess(IsEditMode ? "Customer updated successfully!" : "Customer added successfully!");


			// Close modal
			await OnClose.InvokeAsync();
		}
		catch (Exception ex)
		{
			ErrorMessage = $"Error saving customer: {ex.Message}";
			_toastService.ShowError($"Error saving customer: {ex.Message}");
		}
		finally
		{
			IsSaving = false;
		}
	}
	public async Task LoadProductDropdown()
	{
		//products = await _productService.GetProductDropDown();
	}
	public async Task BindCustomer()
	{
		customerModel = await _customerService.GetCustomerById(Constants.StoredProcedures.GetCustomerById, new CustomerByIdRequestModel { CustomerId = CustomerId }) ?? new CustomerModel();
	}
	private async Task HandleImageUpload(InputFileChangeEventArgs e)
	{
		var file = e.File;

		string fileName = file.Name;
		string uniqueFileName = $"{Guid.NewGuid()}{Path.GetExtension(file.Name)}";

		var uploadsFolder = Path.Combine(
			Environment.WebRootPath,
			"uploads");

		Directory.CreateDirectory(uploadsFolder);

		var filePath = Path.Combine(uploadsFolder, uniqueFileName);

		await using var stream = new FileStream(filePath, FileMode.Create);
		await file.OpenReadStream().CopyToAsync(stream);

		//customerModel.ProfileUrl = fileName;
		//customerModel.ProfileUrlUniqueName = uniqueFileName;
	}
	//public static class AppConstants
	//{
	//	public const string UploadFolder = "/uploads/";
	//}
}
