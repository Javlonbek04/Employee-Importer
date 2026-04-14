using EmployeeImportTask.Models;
using EmployeeImportTask.Repositories;

namespace EmployeeImportTask.Services;

public class EmployeeService
{
  private readonly IEmployeeRepository _employeeRepository;

  public EmployeeService(IEmployeeRepository employeeRepository)
  {
    _employeeRepository = employeeRepository;
  }

  public Task AddEmployeesAsync(List<Employees> employees, CancellationToken cancellationToken = default)
  {
    return _employeeRepository.AddRangeAsync(employees, cancellationToken);
  }

  public Task<List<Employees>> GetEmployeesAsync(
    Guid importBatchId,
    CancellationToken cancellationToken = default
  )
  {
    return _employeeRepository.GetAllAsync(importBatchId,  cancellationToken);
  }

  public Task UpdateEmployeeAsync(Employees employee, CancellationToken cancellationToken = default)
  {
    return _employeeRepository.UpdateAsync(employee, cancellationToken);
  }
}
