namespace Entity.RequestsModel;

public class CustomerRequestModel
{
	public string SearchKeyword { get; set; } = string.Empty;
}

public class CustomerByIdRequestModel
{
	public int CustomerId { get; set; }
}
