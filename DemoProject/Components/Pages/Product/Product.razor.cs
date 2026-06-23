using Entity.DataModel;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using Service.Interface;

namespace DemoProject.Components.Pages.Product;

public partial class Product : ComponentBase
{
	//[Inject] private IProductService ProductService { get; set; } = default!;
	 int productId = 0;

	private List<ProductModel> products = new List<ProductModel>();
	private bool isLoading = true;
	private string? errorMessage;
	private int? searchProductId;

	// Modal properties
	private bool showModal = false;
	private bool isEditMode = false;

	// Delete confirmation properties
	private bool showDeleteConfirmation = false;
	private int productToDeleteId = 0;
	private string productToDeleteName = string.Empty;
	ProductRequestModel productRequest = new();

	private DateRange _dateRange { get; set; } = new();

	protected override async Task OnInitializedAsync()
	{
		await LoadProducts();
	}

	//protected override async Task OnParametersSetAsync()
	//{
	//	if (ProductId.HasValue)
	//	{
	//		searchProductId = ProductId.Value;
	//		await SearchProduct();
	//	}
	//}

	private async Task LoadProducts()
	{
		try
		{
			isLoading = true;
			errorMessage = null;
			productRequest.StartDate = _dateRange?.Start;
			productRequest.EndDate = _dateRange?.End;
			//products = await ProductService.GetAllProductsAsync(productRequest);
			//if (ProductId.HasValue)
			//{
				
			//}
			//else
			//{
				
			//}
		}
		catch (Exception ex)
		{
			errorMessage = $"Error loading products: {ex.Message}";
			products = new List<ProductModel>();
		}
		finally
		{
			isLoading = false;
		}
	}

	private async Task SearchProduct()
	{
		if (searchProductId.HasValue && searchProductId.Value > 0)
		{
			try
			{
				isLoading = true;
				errorMessage = null;
				//products = await ProductService.GetProductByIdAsync(searchProductId.Value);

				if (!products.Any())
				{
					errorMessage = $"No product found with ID: {searchProductId.Value}";
				}
			}
			catch (Exception ex)
			{
				errorMessage = $"Error searching product: {ex.Message}";
				products = new List<ProductModel>();
			}
			finally
			{
				isLoading = false;
			}
		}
	}

	private async Task LoadAllProducts()
	{
		searchProductId = null;
		productId = 0;
		await LoadProducts();
	}

	// Modal methods
	private void OpenAddProductModal()
	{
		productId = 0;
		isEditMode = false;
		showModal = true;
	}

	private void OpenEditProductModal(int prodId)
	{
		productId = prodId;
		isEditMode = true;
		showModal = true;
	}

	private void CloseModal()
	{
		showModal = false;
		isEditMode = false;
	}

	private async Task SaveProduct()
	{
		try
		{
			// Call service to add/update product
			//var productId = await ProductService.AddUpdateProductAsync(product);

			// Close modal and reload products
			CloseModal();
			await LoadAllProducts();
		}
		catch (Exception)
		{
			// Error is handled in AddEditProduct component
		}
	}

	// Delete methods
	private void OpenDeleteConfirmation(int productId, string productName)
	{
		productToDeleteId = productId;
		productToDeleteName = productName;
		showDeleteConfirmation = true;
	}

	private async Task CloseDeleteConfirmation(int deleteId)
	{
		showDeleteConfirmation = false;
		productToDeleteId = 0;
		productToDeleteName = string.Empty;
		if (deleteId > 0)
		{
			await LoadProducts();
		}
	}
	private async Task OnDateRangeChanged(DateRange range)
	{
		_dateRange = range;
		await LoadProducts();
	}
	private async Task ClearDateRange()
	{
		_dateRange = null;

		await LoadProducts(); // reload all products
	}
}
