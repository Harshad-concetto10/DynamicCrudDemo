using Microsoft.AspNetCore.Components;
using Service.Interface;

namespace DemoProject.Components.Pages.Shared;

public partial class DeleteConfirmation : ComponentBase
{
	[Parameter] public EventCallback<int> CloseDelete { get; set; }
	[Parameter] public string ProductName { get; set; } = string.Empty;
	[Parameter] public int ProductId { get; set; }
	//[Inject] IProductService ProductService { get; set; } = default!;
	bool isDeleting = false;
	private async Task ConfirmDelete()
	{
		isDeleting = true;

		// Call service to delete product
		//var success = await ProductService.DeleteProductAsync(ProductId);

		//if (success)
		//{
		//	// Close confirmation and reload products
		//   await CloseDelete.InvokeAsync(ProductId);
		//}
		//else
		//{
		//	//errorMessage = "Failed to delete product.";
		//}
		isDeleting = true;
	}
}
