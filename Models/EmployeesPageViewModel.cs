namespace EmployeeImportTask.Models;

public class EmployeesPageViewModel
{
  public List<Employees> Employees { get; set; } = new List<Employees>();
  public string Message { get; set; } = string.Empty;
}
