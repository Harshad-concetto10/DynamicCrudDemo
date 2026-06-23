using System.ComponentModel;

namespace Entity.DataModel;

public class ProductModel
{
	public int ProductId { get; set; }
	public string ProductName { get; set; } = string.Empty;
	public string Description { get; set; } = string.Empty;
	public decimal Price { get; set; }
	public DateTime CreatedOn { get; set; }
	public DateTime? ManufacturingDate { get; set; }
	public DateTime? ExpireingDate { get; set; }
	public List<UploadedFileModel> UploadFiles { get; set; } = new();
}
