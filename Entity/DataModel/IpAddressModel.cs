namespace Entity.DataModel;

public class IpAddressModel
{
	public int CustomerIpAddressesId { get; set; }
	public int CustomerId { get; set; }
	public string IpAddress { get; set; } = string.Empty;
}
