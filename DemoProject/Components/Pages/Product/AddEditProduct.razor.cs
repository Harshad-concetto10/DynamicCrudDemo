using Entity.DataModel;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Service.Interface;
using static Infrastructure.CommonHelper;

namespace DemoProject.Components.Pages.Product;

public partial class AddEditProduct : ComponentBase
{
	[Parameter]
	public bool ShowModal { get; set; }

	[Parameter]
	public bool IsEditMode { get; set; }

	ProductModel productModel = new();

	[Parameter]
	public EventCallback OnClose { get; set; }

	[Parameter]
	public EventCallback OnSave { get; set; }

	//[Inject] private IProductService ProductService { get; set; } = default!;
	[Parameter] public int ProductId { get; set; }

	private bool IsSaving { get; set; }
	private string? ErrorMessage { get; set; }
	private string? SuccessMessage { get; set; }
	[Inject] private IWebHostEnvironment _webHostEnvironment { get; set; } = default!;

	protected override async Task OnInitializedAsync()
	{
		if (ProductId > 0)
		{
			//productModel = await ProductService.GetProductByIdAsync(ProductId);
		}
	}

	private async Task HandleSave()
	{
		try
		{
			// Validation
			if (string.IsNullOrWhiteSpace(productModel.ProductName))
			{
				ErrorMessage = "Product name is required.";
				return;
			}

			if (productModel.Price <= 0)
			{
				ErrorMessage = "Price must be greater than 0.";
				return;
			}

			IsSaving = true;
			ErrorMessage = null;

			// Call parent save method
			//var productId = await ProductService.AddUpdateProductAsync(productModel);
			await OnSave.InvokeAsync();

			SuccessMessage = "Product saved successfully!";

			// Wait a moment to show success message
			//await Task.Delay(1500);

			// Close modal
			await OnClose.InvokeAsync();
		}
		catch (Exception ex)
		{
			ErrorMessage = $"Error saving product: {ex.Message}";
		}
		finally
		{
			IsSaving = false;
		}
	}
	private async Task HandleImageUpload(InputFileChangeEventArgs e)
	{
		var uploadsFolder = Path.Combine(
			_webHostEnvironment.WebRootPath,
			"uploads");

		Directory.CreateDirectory(uploadsFolder);

		await Task.WhenAll(
			e.GetMultipleFiles().Select(async file =>
			{
				var uniqueFileName =
					$"{Guid.NewGuid()}{Path.GetExtension(file.Name)}";

				var filePath = Path.Combine(
					uploadsFolder,
					uniqueFileName);

				await using var stream = new FileStream(
					filePath,
					FileMode.Create,
					FileAccess.Write);

				await file.OpenReadStream(long.MaxValue)
						  .CopyToAsync(stream);

				lock (productModel.UploadFiles)
				{
					productModel.UploadFiles.Add(new UploadedFileModel
					{
						FileUrl = file.Name,
						FileUrlUniqueName = uniqueFileName
					});
				}
			}));
	}
	private void RemoveImage(UploadedFileModel image)
	{
		productModel.UploadFiles.Remove(image);
	}
}
