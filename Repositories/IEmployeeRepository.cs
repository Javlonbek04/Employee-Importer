using EmployeeImportTask.Models;

namespace EmployeeImportTask.Repositories;

public interface IEmployeeRepository
{
  Task AddRangeAsync(List<Employees> employees, CancellationToken cancellationToken = default);
  Task<List<Employees>> GetAllAsync(
    Guid importBatchId,
    CancellationToken cancellationToken = default
  );
  Task UpdateAsync(Employees employee, CancellationToken cancellationToken = default);
}
