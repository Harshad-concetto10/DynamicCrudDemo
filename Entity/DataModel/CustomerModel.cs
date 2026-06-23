namespace Entity.DataModel;

public class CustomerModel
{
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
	public string PhoneNumber { get; set; } = string.Empty;
	public string Address { get; set; } = string.Empty;
	public bool IsActive { get; set; }
	//public string ProfileUrl { get; set; } = string.Empty;
	//public string ProfileUrlUniqueName { get; set; } = string.Empty;
	//   public DateTime CreatedOn { get; set; }
	//public DateTime ModifiedOn { get; set; }
	public List<int> ProductIds { get; set; } = new();
	//public string CustomerAdmin { get; set; } = string.Empty;
}
