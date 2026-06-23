namespace Entity.DataModel;

public class EmployeeModel
{
	public int EmployeeId { get; set; }

	public string EmployeeName { get; set; } = string.Empty;

	public string Email { get; set; } = string.Empty;

	public int Salary { get; set; }

	public DateTime CreatedByDate { get; set; }
}
